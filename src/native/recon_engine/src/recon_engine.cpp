#include "recon_engine.h"

#include <algorithm>

namespace
{
    constexpr int kMajorVersion = 0;
    constexpr int kMinorVersion = 1;
    constexpr int kPatchVersion = 0;
}

int recon_get_version(ReconVersion* out_version)
{
    if (out_version == nullptr)
    {
        return -1;
    }

    out_version->major = kMajorVersion;
    out_version->minor = kMinorVersion;
    out_version->patch = kPatchVersion;

    return 0;
}

int recon_generate_demo_slice(
    int width,
    int height,
    std::uint8_t* destination,
    int destination_length)
{
    if (width <= 0 || height <= 0 || destination == nullptr)
    {
        return -1;
    }

    const auto required_length = width * height;

    if (destination_length < required_length)
    {
        return -2;
    }

    for (int row = 0; row < height; ++row)
    {
        for (int column = 0; column < width; ++column)
        {
            const auto index = row * width + column;
            const auto normalized_row = static_cast<float>(row) / static_cast<float>(std::max(height - 1, 1));
            const auto normalized_column = static_cast<float>(column) / static_cast<float>(std::max(width - 1, 1));
            const auto intensity = 255.0f * (0.35f * normalized_row + 0.65f * normalized_column);

            destination[index] = static_cast<std::uint8_t>(std::clamp(intensity, 0.0f, 255.0f));
        }
    }

    return 0;
}
