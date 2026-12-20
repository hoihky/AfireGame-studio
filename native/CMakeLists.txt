cmake_minimum_required(VERSION 3.28)
project(AfireStudio.NativeHost LANGUAGES CXX)

set(CMAKE_CXX_STANDARD 23)
set(CMAKE_CXX_STANDARD_REQUIRED ON)

option(AFIRE_ENGINE_ROOT "Path to the Afire engine repository" "")

add_library(AfireStudio.NativeHost SHARED
    AfireStudio.NativeHost/AfireStudioHost.cpp
)

target_include_directories(AfireStudio.NativeHost
    PUBLIC
        ${CMAKE_CURRENT_SOURCE_DIR}/include
)

target_compile_definitions(AfireStudio.NativeHost PRIVATE AFIRESTUDIO_HOST_EXPORTS)

set_target_properties(AfireStudio.NativeHost PROPERTIES
    OUTPUT_NAME AfireStudio.NativeHost
    PREFIX ""
)

if(AFIRE_ENGINE_ROOT)
    message(STATUS "AFIRE_ENGINE_ROOT=${AFIRE_ENGINE_ROOT} — wire AfireEngine link in a follow-up change.")
    # Example once Afire is built shared:
    # find_library(AFIRE_ENGINE AfireEngine PATHS ${AFIRE_ENGINE_ROOT}/build-shared NO_DEFAULT_PATH)
    # target_link_libraries(AfireStudio.NativeHost PRIVATE ${AFIRE_ENGINE})
endif()

if(APPLE)
    set_target_properties(AfireStudio.NativeHost PROPERTIES MACOSX_RPATH ON)
endif()
