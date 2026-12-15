#pragma once

namespace GrabAndMoveInput
{
    struct LegacyGestureDefaults
    {
        bool move;
        bool resize;
        bool drag;
        bool pinch;
    };

    // Settings reads these same legacy selections before V2 keys have been saved.
    constexpr LegacyGestureDefaults MigrateLegacyGestures(bool pad, bool screen, bool padDrag, bool padPinch, bool screenDrag, bool screenPinch)
    {
        const bool move = pad || screen;
        const bool drag = (pad && padDrag) || (screen && screenDrag);
        const bool pinch = (pad && padPinch) || (screen && screenPinch);
        return { move, drag || pinch, !move || drag, pinch };
    }
}
