#include "AfireStudioHost.h"

#include <string>

struct AfireStudioHostHandle {
    std::string title;
    AfireStudioViewportRect viewport {0, 0, 1280, 720};
    AfireStudioWorkspaceMode workspaceMode = AfireStudioWorkspaceMode_3D;
    std::string lastError;
    bool running = false;
};

extern "C" {

AFIRESTUDIO_HOST_API AfireStudioHostHandle* afirestudio_host_create(const char* window_title) {
    auto* host = new AfireStudioHostHandle();
    host->title = window_title != nullptr ? window_title : "Afire Studio Host";
    host->lastError =
        "Stub host: link AfireEngine and implement EditorHostGame (see docs/GAP_ANALYSIS.md).";
    return host;
}

AFIRESTUDIO_HOST_API void afirestudio_host_destroy(AfireStudioHostHandle* host) {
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

}  // extern "C"
