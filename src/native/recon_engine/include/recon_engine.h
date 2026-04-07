#pragma once

#include <cstdint>

#if defined(_WIN32)
#if defined(RECON_ENGINE_EXPORTS)
#define RECON_API __declspec(dllexport)
#else
#define RECON_API __declspec(dllimport)
#endif
#else
#define RECON_API
#endif

extern "C"
{
    struct ReconVersion
    {
        int major;
        int minor;
        int patch;
    };

    RECON_API int recon_get_version(ReconVersion* out_version);
    RECON_API int recon_generate_demo_slice(
        int width,
        int height,
        std::uint8_t* destination,
        int destination_length);
}
