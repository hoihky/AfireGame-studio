cmake_minimum_required(VERSION 3.28)
project(SparkStudio.NativeHost LANGUAGES CXX)

set(CMAKE_CXX_STANDARD 23)
set(CMAKE_CXX_STANDARD_REQUIRED ON)

option(SPARK_ROOT "Path to the Spark engine repository" "")

add_library(SparkStudio.NativeHost SHARED
    SparkStudio.NativeHost/SparkStudioHost.cpp
)

target_include_directories(SparkStudio.NativeHost
    PUBLIC
        ${CMAKE_CURRENT_SOURCE_DIR}/include
)

target_compile_definitions(SparkStudio.NativeHost PRIVATE SPARKSTUDIO_HOST_EXPORTS)

set_target_properties(SparkStudio.NativeHost PROPERTIES
    OUTPUT_NAME SparkStudio.NativeHost
    PREFIX ""
)

if(SPARK_ROOT)
    message(STATUS "SPARK_ROOT=${SPARK_ROOT} — wire SparkEngine link in a follow-up change.")
    # Example once Spark is built shared:
    # find_library(SPARK_ENGINE SparkEngine PATHS ${SPARK_ROOT}/build-shared NO_DEFAULT_PATH)
    # target_link_libraries(SparkStudio.NativeHost PRIVATE ${SPARK_ENGINE})
endif()

if(APPLE)
    set_target_properties(SparkStudio.NativeHost PROPERTIES MACOSX_RPATH ON)
endif()
