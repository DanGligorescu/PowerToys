#pragma once

#include <windows.h>

namespace GrabAndMoveInput
{
    enum class TouchResizeMode
    {
        Disabled,
        Drag,
        Pinch,
        Zoned,
    };

    constexpr TouchResizeMode ResizeMode(bool drag, bool pinch)
    {
        return drag ? (pinch ? TouchResizeMode::Zoned : TouchResizeMode::Drag) :
                      (pinch ? TouchResizeMode::Pinch : TouchResizeMode::Disabled);
    }

    // Decide once per pair. Coordinates and target bounds use the same screen space.
    constexpr TouchResizeMode SelectGesture(TouchResizeMode mode, POINT start, RECT bounds)
    {
        if (mode != TouchResizeMode::Zoned)
        {
            return mode;
        }
        constexpr int borderPercent = 15;
        const auto inside = [](LONG p, LONG lo, LONG hi) {
            const auto width = static_cast<long long>(hi) - lo;
            const auto offset = (static_cast<long long>(p) - lo) * 100;
            return offset >= width * borderPercent && offset < width * (100 - borderPercent);
        };
        return inside(start.x, bounds.left, bounds.right) && inside(start.y, bounds.top, bounds.bottom) ?
                   TouchResizeMode::Pinch : TouchResizeMode::Drag;
    }
}
