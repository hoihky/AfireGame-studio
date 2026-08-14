#include "SparkStudioHost.h"

#include <string>

struct SparkStudioHostHandle {
    std::string title;
    SparkStudioViewportRect viewport {0, 0, 1280, 720};
    SparkStudioWorkspaceMode workspaceMode = SparkStudioWorkspaceMode_3D;
    std::string lastError;
    bool running = false;
};

extern "C" {

SPARKSTUDIO_HOST_API SparkStudioHostHandle* sparkstudio_host_create(const char* window_title) {
    auto* host = new SparkStudioHostHandle();
    host->title = window_title != nullptr ? window_title : "Spark Studio Host";
    host->lastError =
        "Stub host: link SparkEngine and implement EditorHostGame (see docs/GAP_ANALYSIS.md).";
    return host;
}

SPARKSTUDIO_HOST_API void sparkstudio_host_destroy(SparkStudioHostHandle* host) {
    delete host;
}

SPARKSTUDIO_HOST_API int sparkstudio_host_run_frame(SparkStudioHostHandle* host) {
    if (host == nullptr) {
        return 0;
    }
    host->running = true;
    return 1;
}

SPARKSTUDIO_HOST_API void sparkstudio_host_set_viewport_scissor(
    SparkStudioHostHandle* host,
    SparkStudioViewportRect rect) {
    if (host != nullptr) {
        host->viewport = rect;
    }
}

SPARKSTUDIO_HOST_API void sparkstudio_host_set_workspace_mode(
    SparkStudioHostHandle* host,
    SparkStudioWorkspaceMode mode) {
    if (host != nullptr) {
        host->workspaceMode = mode;
    }
}

SPARKSTUDIO_HOST_API const char* sparkstudio_host_last_error(SparkStudioHostHandle* host) {
    if (host == nullptr) {
        return "null host";
    }
    return host->lastError.c_str();
}

}  // extern "C"
