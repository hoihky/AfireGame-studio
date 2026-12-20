#include "AfireStudioHost.h"

#include <cstring>
#include <mutex>
#include <string>
#include <unordered_map>
#include <utility>

namespace {

struct AgentJobRecord {
    AfireStudioAgentModality modality = AfireStudioAgentModality_Mesh;
    std::string prompt;
    AfireStudioAgentJobStatus status = AfireStudioAgentJobStatus_Queued;
    int pollCount = 0;
};

/// In-process Agent stub that mirrors the C ABI. When AfireAgent is available,
/// replace these maps with calls into the engine Agent queue (same function names).
class AgentJobStub {
public:
    std::string Submit(AfireStudioAgentModality modality, const char* prompt) {
        std::lock_guard lock(mutex_);
        auto id = "job-" + std::to_string(++nextId_);
        AgentJobRecord record;
        record.modality = modality;
        record.prompt = prompt != nullptr ? prompt : "";
        record.status = AfireStudioAgentJobStatus_Queued;
        jobs_[id] = std::move(record);
        return id;
    }

    bool Poll(const std::string& jobId, AfireStudioAgentJobStatus* outStatus) {
        std::lock_guard lock(mutex_);
        auto it = jobs_.find(jobId);
        if (it == jobs_.end()) {
            return false;
        }

        // Lightweight progression so Studio can exercise Accept/Reject without LLM.
        auto& job = it->second;
        if (job.status == AfireStudioAgentJobStatus_Queued) {
            job.status = AfireStudioAgentJobStatus_Running;
        } else if (job.status == AfireStudioAgentJobStatus_Running) {
            ++job.pollCount;
            if (job.pollCount >= 1) {
                job.status = AfireStudioAgentJobStatus_PreviewReady;
            }
        }

        if (outStatus != nullptr) {
            *outStatus = job.status;
        }
        return true;
    }

    bool Accept(const std::string& jobId) {
        std::lock_guard lock(mutex_);
        auto it = jobs_.find(jobId);
        if (it == jobs_.end()) {
            return false;
        }
        if (it->second.status != AfireStudioAgentJobStatus_PreviewReady) {
            return false;
        }
        it->second.status = AfireStudioAgentJobStatus_Accepted;
        return true;
    }

    bool Reject(const std::string& jobId) {
        std::lock_guard lock(mutex_);
        auto it = jobs_.find(jobId);
        if (it == jobs_.end()) {
            return false;
        }
        it->second.status = AfireStudioAgentJobStatus_Rejected;
        return true;
    }

    void Clear() {
        std::lock_guard lock(mutex_);
        jobs_.clear();
    }

private:
    std::mutex mutex_;
    std::unordered_map<std::string, AgentJobRecord> jobs_;
    uint64_t nextId_ = 0;
};

}  // namespace

struct AfireStudioHostHandle {
    std::string title;
    AfireStudioViewportRect viewport {0, 0, 1280, 720};
    AfireStudioWorkspaceMode workspaceMode = AfireStudioWorkspaceMode_3D;
    std::string lastError;
    bool running = false;
    AgentJobStub agent;
};

namespace {

int CopyJobId(const std::string& jobId, char* outJobId, int32_t capacity) {
    if (outJobId == nullptr || capacity <= 0) {
        return 2;
    }
    if (static_cast<int32_t>(jobId.size() + 1) > capacity) {
        return 3;
    }
    std::memcpy(outJobId, jobId.c_str(), jobId.size() + 1);
    return 0;
}

}  // namespace

extern "C" {

AFIRESTUDIO_HOST_API AfireStudioHostHandle* afirestudio_host_create(const char* window_title) {
    auto* host = new AfireStudioHostHandle();
    host->title = window_title != nullptr ? window_title : "Afire Studio Host";
    host->lastError =
        "Stub host: Agent jobs are in-memory until AfireAgent is linked "
        "(see docs/AI_NATIVE.md / afire AFIRE_AI_NATIVE_PLAN.md Phase E).";
    return host;
}

AFIRESTUDIO_HOST_API void afirestudio_host_destroy(AfireStudioHostHandle* host) {
    if (host != nullptr) {
        host->agent.Clear();
    }
    delete host;
}

AFIRESTUDIO_HOST_API int afirestudio_host_run_frame(AfireStudioHostHandle* host) {
    if (host == nullptr) {
        return 0;
    }
    host->running = true;
    return 1;
}

AFIRESTUDIO_HOST_API void afirestudio_host_set_viewport_scissor(
    AfireStudioHostHandle* host,
    AfireStudioViewportRect rect) {
    if (host != nullptr) {
        host->viewport = rect;
    }
}

AFIRESTUDIO_HOST_API void afirestudio_host_set_workspace_mode(
    AfireStudioHostHandle* host,
    AfireStudioWorkspaceMode mode) {
    if (host != nullptr) {
        host->workspaceMode = mode;
    }
}

AFIRESTUDIO_HOST_API const char* afirestudio_host_last_error(AfireStudioHostHandle* host) {
    if (host == nullptr) {
        return "null host";
    }
    return host->lastError.c_str();
}

AFIRESTUDIO_HOST_API int afirestudio_host_agent_submit(
    AfireStudioHostHandle* host,
    AfireStudioAgentModality modality,
    const char* prompt,
    char* out_job_id,
    int32_t out_job_id_capacity) {
    if (host == nullptr) {
        return 1;
    }
    if (prompt == nullptr || prompt[0] == '\0') {
        host->lastError = "agent_submit: prompt is required.";
        return 4;
    }

    const auto jobId = host->agent.Submit(modality, prompt);
    const int copyResult = CopyJobId(jobId, out_job_id, out_job_id_capacity);
    if (copyResult != 0) {
        host->lastError = "agent_submit: job id buffer too small or null.";
        return copyResult;
    }

    host->lastError = "agent_submit: stub queued " + jobId;
    return 0;
}

AFIRESTUDIO_HOST_API int afirestudio_host_agent_poll(
    AfireStudioHostHandle* host,
    const char* job_id,
    AfireStudioAgentJobStatus* out_status) {
    if (host == nullptr || job_id == nullptr || out_status == nullptr) {
        return 1;
    }
    if (!host->agent.Poll(job_id, out_status)) {
        host->lastError = std::string("agent_poll: unknown job ") + job_id;
        *out_status = AfireStudioAgentJobStatus_Unknown;
        return 2;
    }
    return 0;
}

AFIRESTUDIO_HOST_API int afirestudio_host_agent_accept(
    AfireStudioHostHandle* host,
    const char* job_id) {
    if (host == nullptr || job_id == nullptr) {
        return 1;
    }
    if (!host->agent.Accept(job_id)) {
        host->lastError = std::string("agent_accept: job not preview-ready or unknown: ") + job_id;
        return 2;
    }
    host->lastError = std::string("agent_accept: accepted ") + job_id;
    return 0;
}

AFIRESTUDIO_HOST_API int afirestudio_host_agent_reject(
    AfireStudioHostHandle* host,
    const char* job_id) {
    if (host == nullptr || job_id == nullptr) {
        return 1;
    }
    if (!host->agent.Reject(job_id)) {
        host->lastError = std::string("agent_reject: unknown job ") + job_id;
        return 2;
    }
    host->lastError = std::string("agent_reject: rejected ") + job_id;
    return 0;
}

}  // extern "C"
