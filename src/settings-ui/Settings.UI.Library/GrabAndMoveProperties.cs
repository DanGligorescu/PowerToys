// Copyright (c) Microsoft Corporation
// The Microsoft Corporation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.Text.Json.Serialization;

namespace Microsoft.PowerToys.Settings.UI.Library
{
    public class GrabAndMoveProperties : IJsonOnDeserialized, IJsonOnDeserializing
    {
        public GrabAndMoveProperties()
        {
            ShouldAbsorbAlt = new BoolProperty(true);
            DoNotActivateOnGameMode = new BoolProperty(true);
            ShowGeometry = new BoolProperty(false);
            TouchpadMove = new BoolProperty(false);
            TouchpadPinch = new BoolProperty(true);
            TouchMove = new BoolProperty(false);
            TouchPinch = new BoolProperty(true);
            TouchResizeWithPinch = new BoolProperty(false);
            UseAltResize = new BoolProperty(true);
            ExcludedApps = new StringProperty();
            ExcludedAppsForModifier = new StringProperty();
            ModifierKey = new IntProperty(0); // 0 = Alt, 1 = Win
        }

        [JsonPropertyName("touchpadMove")]
        public BoolProperty TouchpadMove { get; set; }

        [JsonPropertyName("touchpadPinch")]
        public BoolProperty TouchpadPinch { get; set; }

        [JsonPropertyName("touchMove")]
        public BoolProperty TouchMove { get; set; }

        [JsonPropertyName("touchPinch")]
        public BoolProperty TouchPinch { get; set; }

        [JsonPropertyName("touchResizeWithPinch")]
        public BoolProperty TouchResizeWithPinch { get; set; }

        [JsonPropertyName("touchpadPinchEnabled")]
        public BoolProperty TouchpadPinchEnabled { get; set; } = new BoolProperty(false);

        [JsonPropertyName("touchDragEnabled")]
        public BoolProperty TouchDragEnabled { get; set; } = new BoolProperty(true);

        [JsonPropertyName("touchPinchEnabled")]
        public BoolProperty TouchPinchEnabled { get; set; } = new BoolProperty(false);

        [JsonPropertyName("oneFingerMove")]
        public BoolProperty OneFingerMove { get; set; } = new BoolProperty(false);

        [JsonPropertyName("twoFingerResize")]
        public BoolProperty TwoFingerResize { get; set; } = new BoolProperty(false);

        [JsonPropertyName("twoFingerDrag")]
        public BoolProperty TwoFingerDrag { get; set; } = new BoolProperty(true);

        [JsonPropertyName("pinchResize")]
        public BoolProperty PinchResize { get; set; } = new BoolProperty(false);

        [JsonPropertyName("touchpadResizeMode")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public IntProperty TouchpadResizeMode { get; set; }

        [JsonPropertyName("touchResizeMode")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public IntProperty TouchResizeMode { get; set; }

        [JsonPropertyName("modifierKey")]
        public IntProperty ModifierKey { get; set; }

        [JsonPropertyName("shouldAbsorbAlt")]
        public BoolProperty ShouldAbsorbAlt { get; set; }

        [JsonPropertyName("showGeometry")]
        public BoolProperty ShowGeometry { get; set; }

        [JsonPropertyName("useAltResize")]
        public BoolProperty UseAltResize { get; set; }

        [JsonPropertyName("doNotActivateOnGameMode")]
        public BoolProperty DoNotActivateOnGameMode { get; set; }

        [JsonPropertyName("excluded_apps")]
        public StringProperty ExcludedApps { get; set; }

        [JsonPropertyName("excluded_apps_for_modifier")]
        public StringProperty ExcludedAppsForModifier { get; set; }

        void IJsonOnDeserializing.OnDeserializing()
        {
            OneFingerMove = null;
            TwoFingerResize = null;
            TwoFingerDrag = null;
            PinchResize = null;
            TouchDragEnabled = null;
            TouchPinchEnabled = null;
        }

        void IJsonOnDeserialized.OnDeserialized()
        {
            // Preserve the old master switch and selector until the new keys are saved.
            TouchDragEnabled ??= new BoolProperty(TouchPinch.Value && !TouchResizeWithPinch.Value);
            TouchPinchEnabled ??= new BoolProperty(TouchPinch.Value && TouchResizeWithPinch.Value);

            // Merge only gestures that were enabled for a device in the old profile.
            bool move = TouchpadMove.Value || TouchMove.Value;
            bool drag = (TouchpadMove.Value && TouchpadPinch.Value) || (TouchMove.Value && TouchDragEnabled.Value);
            bool pinch = (TouchpadMove.Value && TouchpadPinchEnabled.Value) || (TouchMove.Value && TouchPinchEnabled.Value);
            OneFingerMove ??= new BoolProperty(move);
            TwoFingerResize ??= new BoolProperty(drag || pinch);
            TwoFingerDrag ??= new BoolProperty(!move || drag);
            PinchResize ??= new BoolProperty(pinch);
        }
    }
}
