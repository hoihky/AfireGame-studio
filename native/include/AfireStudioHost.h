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

#ifdef __cplusplus
}
#endif
