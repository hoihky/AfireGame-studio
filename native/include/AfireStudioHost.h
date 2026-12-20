#pragma once

#include <stdint.h>

#if defined(_WIN32)
#if defined(AFIRESTUDIO_HOST_EXPORTS)
#define AFIRESTUDIO_HOST_API __declspec(dllexport)
#else
#define AFIRESTUDIO_HOST_API __declspec(dllimport)
#endif
#else
#define AFIRESTUDIO_HOST_API __attribute__((visibility("default")))
#endif

#ifdef __cplusplus
extern "C" {
#endif

typedef struct AfireStudioHostHandle AfireStudioHostHandle;

typedef enum AfireStudioWorkspaceMode {
    AfireStudioWorkspaceMode_2D = 0,
    AfireStudioWorkspaceMode_3D = 1
} AfireStudioWorkspaceMode;

typedef struct AfireStudioViewportRect {
    int32_t x;
    int32_t y;
    int32_t width;
    int32_t height;
} AfireStudioViewportRect;

/// Generation modality for Agent jobs (mirrors engine Agent when linked).
typedef enum AfireStudioAgentModality {
    AfireStudioAgentModality_Mesh = 0,
    AfireStudioAgentModality_Texture = 1,
    AfireStudioAgentModality_Material = 2,
    AfireStudioAgentModality_Vfx = 3,
    AfireStudioAgentModality_Scene = 4,
    AfireStudioAgentModality_Audio = 5,
    AfireStudioAgentModality_Tilemap = 6,
    AfireStudioAgentModality_Prefab = 7
} AfireStudioAgentModality;

typedef enum AfireStudioAgentJobStatus {
    AfireStudioAgentJobStatus_Unknown = 0,
    AfireStudioAgentJobStatus_Queued = 1,
    AfireStudioAgentJobStatus_Running = 2,
    AfireStudioAgentJobStatus_PreviewReady = 3,
    AfireStudioAgentJobStatus_Accepted = 4,
    AfireStudioAgentJobStatus_Rejected = 5,
    AfireStudioAgentJobStatus_Failed = 6
} AfireStudioAgentJobStatus;

AFIRESTUDIO_HOST_API AfireStudioHostHandle* afirestudio_host_create(const char* window_title);
AFIRESTUDIO_HOST_API void afirestudio_host_destroy(AfireStudioHostHandle* host);
AFIRESTUDIO_HOST_API int afirestudio_host_run_frame(AfireStudioHostHandle* host);
AFIRESTUDIO_HOST_API void afirestudio_host_set_viewport_scissor(
    AfireStudioHostHandle* host,
    AfireStudioViewportRect rect);
AFIRESTUDIO_HOST_API void afirestudio_host_set_workspace_mode(
    AfireStudioHostHandle* host,
    AfireStudioWorkspaceMode mode);
AFIRESTUDIO_HOST_API const char* afirestudio_host_last_error(AfireStudioHostHandle* host);

/// Submits an Agent generation job. Writes a null-terminated opaque job id into
/// out_job_id (capacity includes terminator). Returns 0 on success, non-zero on error.
/// Stub records jobs in-process until AfireAgent is linked (see host cpp comment).
AFIRESTUDIO_HOST_API int afirestudio_host_agent_submit(
    AfireStudioHostHandle* host,
    AfireStudioAgentModality modality,
    const char* prompt,
    char* out_job_id,
    int32_t out_job_id_capacity);

/// Polls job status. Returns 0 on success, non-zero if job is unknown / host null.
AFIRESTUDIO_HOST_API int afirestudio_host_agent_poll(
    AfireStudioHostHandle* host,
    const char* job_id,
    AfireStudioAgentJobStatus* out_status);

/// Accepts a preview-ready job. Returns 0 on success.
AFIRESTUDIO_HOST_API int afirestudio_host_agent_accept(
    AfireStudioHostHandle* host,
    const char* job_id);

/// Rejects a job and discards stub scratch. Returns 0 on success.
AFIRESTUDIO_HOST_API int afirestudio_host_agent_reject(
    AfireStudioHostHandle* host,
    const char* job_id);

#ifdef __cplusplus
}
#endif
