#pragma once

#include <stdint.h>

#if defined(_WIN32)
#if defined(SPARKSTUDIO_HOST_EXPORTS)
#define SPARKSTUDIO_HOST_API __declspec(dllexport)
#else
#define SPARKSTUDIO_HOST_API __declspec(dllimport)
#endif
#else
#define SPARKSTUDIO_HOST_API __attribute__((visibility("default")))
#endif

#ifdef __cplusplus
extern "C" {
#endif

typedef struct SparkStudioHostHandle SparkStudioHostHandle;

typedef enum SparkStudioWorkspaceMode {
    SparkStudioWorkspaceMode_2D = 0,
    SparkStudioWorkspaceMode_3D = 1
} SparkStudioWorkspaceMode;

typedef struct SparkStudioViewportRect {
    int32_t x;
    int32_t y;
    int32_t width;
    int32_t height;
} SparkStudioViewportRect;

SPARKSTUDIO_HOST_API SparkStudioHostHandle* sparkstudio_host_create(const char* window_title);
SPARKSTUDIO_HOST_API void sparkstudio_host_destroy(SparkStudioHostHandle* host);
SPARKSTUDIO_HOST_API int sparkstudio_host_run_frame(SparkStudioHostHandle* host);
SPARKSTUDIO_HOST_API void sparkstudio_host_set_viewport_scissor(
    SparkStudioHostHandle* host,
    SparkStudioViewportRect rect);
SPARKSTUDIO_HOST_API void sparkstudio_host_set_workspace_mode(
    SparkStudioHostHandle* host,
    SparkStudioWorkspaceMode mode);
SPARKSTUDIO_HOST_API const char* sparkstudio_host_last_error(SparkStudioHostHandle* host);

#ifdef __cplusplus
}
#endif
