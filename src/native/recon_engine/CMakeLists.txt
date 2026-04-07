cmake_minimum_required(VERSION 3.24)

project(recon_engine VERSION 0.1.0 LANGUAGES CXX)

add_library(recon_engine SHARED
    src/recon_engine.cpp
)

target_compile_features(recon_engine PUBLIC cxx_std_20)

target_include_directories(recon_engine
    PUBLIC
        ${CMAKE_CURRENT_SOURCE_DIR}/include
)

target_compile_definitions(recon_engine
    PRIVATE
        RECON_ENGINE_EXPORTS
)

if(MSVC)
    target_compile_options(recon_engine PRIVATE /W4 /permissive-)
else()
    target_compile_options(recon_engine PRIVATE -Wall -Wextra -Wpedantic)
endif()

set_target_properties(recon_engine PROPERTIES OUTPUT_NAME "recon_engine")
