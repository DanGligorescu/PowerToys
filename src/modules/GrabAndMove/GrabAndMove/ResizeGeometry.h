#pragma once

#include <algorithm>
#include <cmath>

namespace GrabAndMoveInput
{
    inline RECT ResizeAroundAnchor(const RECT& initial, double x, double y, double deltaX, double deltaY, SIZE minimum, SIZE maximum)
    {
        const double width = static_cast<double>(initial.right) - initial.left;
        const double height = static_cast<double>(initial.bottom) - initial.top;
        if (width <= 0 || height <= 0)
        {
            return initial;
        }

        const auto w = std::clamp<double>(width + deltaX, minimum.cx, maximum.cx);
        const auto h = std::clamp<double>(height + deltaY, minimum.cy, maximum.cy);
        const auto left = std::lround(x + (initial.left - x) * w / width);
        const auto top = std::lround(y + (initial.top - y) * h / height);
        return { left, top, left + std::lround(w), top + std::lround(h) };
    }
}
