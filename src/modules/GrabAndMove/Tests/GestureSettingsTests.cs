// Standalone round-trip checks against the Release Settings library.
using System;
using System.Text.Json;
using Microsoft.PowerToys.Settings.UI.Library;

internal static class GestureSettingsTests
{
    private static void Main(string[] args)
    {
        if (args.Length != 0)
        {
            string nativeMatrix = args[0];
            if (nativeMatrix.Length != 64)
            {
                throw new InvalidOperationException("The native matrix must contain 64 results.");
            }

            for (int mask = 0; mask < 64; ++mask)
            {
                var legacyProfile = JsonSerializer.Deserialize<GrabAndMoveProperties>(JsonSerializer.Serialize(new
                {
                    touchpadMove = new { value = (mask & 1) != 0 },
                    touchMove = new { value = (mask & 2) != 0 },
                    touchpadPinch = new { value = (mask & 4) != 0 },
                    touchpadPinchEnabled = new { value = (mask & 8) != 0 },
                    touchDragEnabled = new { value = (mask & 16) != 0 },
                    touchPinchEnabled = new { value = (mask & 32) != 0 },
                }));
                int state = (legacyProfile.OneFingerMove.Value ? 1 : 0) |
                            (legacyProfile.TwoFingerResize.Value ? 2 : 0) |
                            (legacyProfile.TwoFingerDrag.Value ? 4 : 0) |
                            (legacyProfile.PinchResize.Value ? 8 : 0);
                if (nativeMatrix[mask] != "0123456789ABCDEF"[state])
                {
                    throw new InvalidOperationException($"Native and managed migration differ for input mask {mask}.");
                }
            }

            Console.WriteLine("PASS 64 native and managed migration comparisons");
        }

        foreach (bool master in new[] { false, true })
        {
            foreach (bool selector in new[] { false, true })
            {
                string legacy = JsonSerializer.Serialize(new
                {
                    touchMove = new { value = true },
                    touchPinch = new { value = master },
                    touchResizeWithPinch = new { value = selector },
                });
                var settings = JsonSerializer.Deserialize<GrabAndMoveProperties>(legacy);
                if (!settings.OneFingerMove.Value || settings.TwoFingerResize.Value != master ||
                    settings.TwoFingerDrag.Value != (master && !selector) || settings.PinchResize.Value != (master && selector) ||
                    settings.TouchDragEnabled.Value != (master && !selector) ||
                    settings.TouchPinchEnabled.Value != (master && selector))
                {
                    throw new InvalidOperationException("Legacy settings changed");
                }

                for (int mask = 0; mask < 16; ++mask)
                {
                    settings.OneFingerMove.Value = (mask & 1) != 0;
                    settings.TwoFingerResize.Value = (mask & 2) != 0;
                    settings.TwoFingerDrag.Value = (mask & 4) != 0;
                    settings.PinchResize.Value = (mask & 8) != 0;
                    string json = JsonSerializer.Serialize(settings);
                    var copy = JsonSerializer.Deserialize<GrabAndMoveProperties>(json);
                    if (copy.OneFingerMove.Value != settings.OneFingerMove.Value ||
                        copy.TwoFingerResize.Value != settings.TwoFingerResize.Value ||
                        copy.TwoFingerDrag.Value != settings.TwoFingerDrag.Value ||
                        copy.PinchResize.Value != settings.PinchResize.Value)
                    {
                        throw new InvalidOperationException(json);
                    }
                }
            }
        }

        Console.WriteLine("PASS 4 legacy combinations and 64 settings round trips");
    }
}
