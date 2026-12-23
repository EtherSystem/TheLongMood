using Il2CppInterop.Runtime;

namespace TheLongMood.Afflictions.Patches.Effects
{
    internal static class GrayFilter
    {
        private struct VanillaColors
        {
            public ColorGradingSettings Settings;
            public float Saturation;
        }

        private const float FADE_PER_SECOND = 0.25f;
        private const float NO_COLOR = -100f;

        private static readonly Dictionary<int, VanillaColors> _drainedColors = new();
        private static float _intensity = 0f;

        internal static void Update()
        {
            float target = 0f;
            if (Settings.options.IsModEnabled && Settings.options.IsGrayFilter)
                target = (Core.State.Depression / 100f) * (Settings.options.GrayFilterMax / 100f);

            _intensity = Mathf.MoveTowards(_intensity, target, FADE_PER_SECOND * Time.unscaledDeltaTime);
        }

        internal static void Apply()
        {
            if (_intensity <= 0f)
            {
                RestoreColors();
                return;
            }

            if (GameManager.m_Instance == null) return;

            var cameraEffects = GameManager.GetCameraEffects();
            if (cameraEffects == null) return;

            var colorGrading = cameraEffects.ColorGrading();
            if (colorGrading == null) return;

            DrainColors(colorGrading.settings1A.value);
            DrainColors(colorGrading.settings1B.value);
            DrainColors(colorGrading.settings2A.value);
            DrainColors(colorGrading.settings2B.value);
        }

        internal static void Reset()
        {
            _intensity = 0f;
            RestoreColors();
        }

        private static void DrainColors(ColorGradingSettings? settings)
        {
            if (settings == null) return;

            int id = settings.GetInstanceID();
            if (!_drainedColors.TryGetValue(id, out VanillaColors vanilla))
            {
                vanilla = new VanillaColors { Settings = settings, Saturation = ReadSaturation(settings) };
                _drainedColors[id] = vanilla;

                if (Settings.options.IsLogging && Core.Instance != null)
                    Core.Instance.LoggerInstance.Msg($"Gray filter → {settings.name} (vanilla saturation {vanilla.Saturation:0.##})");
            }

            if (!IsValid(vanilla.Saturation)) return;

            settings.saturation.value = Mathf.Lerp(vanilla.Saturation, NO_COLOR, _intensity);
        }

        private static bool IsValid(float saturation)
        {
            return saturation >= -100f && saturation <= 100f;
        }

        private static unsafe float ReadSaturation(ColorGradingSettings settings)
        {
            IntPtr parameter = settings.saturation.Pointer;
            IntPtr field = IL2CPP.il2cpp_class_get_field_from_name(IL2CPP.il2cpp_object_get_class(parameter), "value");
            if (field == IntPtr.Zero) return float.NaN;

            float saturation = float.NaN;
            IL2CPP.il2cpp_field_get_value(parameter, field, &saturation);
            return saturation;
        }

        private static void RestoreColors()
        {
            if (_drainedColors.Count == 0) return;

            foreach (VanillaColors vanilla in _drainedColors.Values)
            {
                if (vanilla.Settings != null && IsValid(vanilla.Saturation)) vanilla.Settings.saturation.value = vanilla.Saturation;
            }

            _drainedColors.Clear();
        }
    }
}