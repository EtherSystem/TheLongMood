namespace TheLongMood
{
    internal class ModSettings : JsonModSettings
    {
        [Section("Mod Status")]

        [Name("Enable The Long Mood")]
        [Description("If disabled, all the effects of the mod are turned off. Boredom and Depression are frozen, and come back as they were when you enable it again.")]
        public bool IsModEnabled = true;

        [Section("General Settings")]

        [Name("Rate")]
        [Description("Default: 10 - Overall speed of Boredom & Depression changes.")]
        [Slider(0f, 15f, 4, NumberFormat = "{0} / hour")]
        public int DropRate = 10;

        [Name("Recovery")]
        [Description("Default: 10 - How fast Boredom decreases while you're active.")]
        [Slider(0f, 15f, 4, NumberFormat = "{0} / hour")]
        public int RegenRate = 10;

        [Name("Boredom Delay")]
        [Description("Default: 10 - Time before Boredom starts increasing while inactive.")]
        [Slider(1, 60, 60, NumberFormat = "{0}min")]
        public int TimeForBoredomIncrease = 10;

        [Name("Affliction depression rate")]
        [Description("Default: 20 - Depression increase per hour while an affliction or risk generates depression. Set to 0 to disable this source.")]
        [Slider(0, 60, 61, NumberFormat = "{0} / hour")]
        public int AfflictionDepressionRate = 20;

        [Section("Fishing Settings")]

        [Name("Breaking ice")]
        [Description("Do you want breaking ice generate boredom ?")]
        public bool IsBreakingIceGenBoredom = false;

        [Name("Fishing")]
        [Description("Do you want fishing generate boredom ?")]
        public bool IsFishingGenBoredom = false;

        [Section("Food Settings")]

        [Name("Repetitive diet")]
        [Description("If enabled, eating the same food over and over generates depression. Drinks don't count - enable by default.")]
        public bool IsFoodRepetition = true;

        [Name("Tolerance")]
        [Description("Default: 5 - Portions (500 kcal each) of the same food before it generates depression. Each portion of another food removes one.")]
        [Slider(1, 15, 15)]
        public int FoodTolerance = 5;

        [Name("Repetitive diet penalty")]
        [Description("Default: 2 - Depression penalty per portion past the tolerance. It gets up to 5 times heavier if you keep eating the same food.")]
        [Slider(1, 10, 10)]
        public int FoodPenalty = 2;

        [Section("Visual Settings")]

        [Name("Gray filter")]
        [Description("If enabled, the world loses its colors as Depression increases - enable by default.")]
        public bool IsGrayFilter = true;

        [Name("Maximum intensity")]
        [Description("Default: 80% - Intensity of the gray filter when Depression reaches 100%.")]
        [Slider(50, 100, 51, NumberFormat = "{0}%")]
        public int GrayFilterMax = 80;

        [Section("Struggle Settings")]

        [Name("Attack aftershock")]
        [Description("If disabled, all struggle-related features are disabled - enable by default.")]
        public bool IsAttackAftershock = true;

        [Name("Wolves")]
        [Description("Depression penalty - default : 10")]
        [Slider(1, 100, 100)]
        public int WolfPenalty = 10;

        [Name("Moose")]
        [Description("Depression penalty - default : 30")]
        [Slider(1, 100, 100)]
        public int MoosePenalty = 30;

        [Name("Bears")]
        [Description("Depression penalty - default : 60")]
        [Slider(1, 100, 100)]
        public int BearPenalty = 60;

        [Name("Cougars")]
        [Description("Depression penalty - default : 40")]
        [Slider(1, 100, 100)]
        public int CougarPenalty = 40;

        [Name("Instant penalty")]
        [Description("If enabled, the depression penalty is applied instantly. If disabled, it is applied over time.")]
        public bool InstantStrugglePenalty = true;

        [Name("Time needed to apply the penalty.")]
        [Description("Default : 6")]
        [Slider(1, 12, 12, NumberFormat = "{0}h")]
        public int HoursToApply = 6;

        //------------------------------ Misery afflictions support ------------------------------
        [Section("Misery afflictions")]

        [Name("Diminished Form")]
        [Description("Default: Nothing - Choose whether Diminished Form affects Boredom, Depression, Both, or neither.")]
        [Choice("Boredom", "Depression", "Both", "Nothing")]
        public int DiminishedFormMode = 3;

        [Name("Sour Stomach")]
        [Description("Default: Nothing - Choose whether Sour Stomach affects Boredom, Depression, Both, or neither.")]
        [Choice("Boredom", "Depression", "Both", "Nothing")]
        public int SourStomachMode = 3;

        [Name("Frigid Bones")]
        [Description("Default: Nothing - Choose whether Frigid Bones affects Boredom, Depression, Both, or neither.")]
        [Choice("Boredom", "Depression", "Both", "Nothing")]
        public int FrigidBonesMode = 3;

        [Name("Rheumatic Joints")]
        [Description("Default: Nothing - Choose whether Rheumatic Joints affects Boredom, Depression, Both, or neither.")]
        [Choice("Boredom", "Depression", "Both", "Nothing")]
        public int RheumaticJointsMode = 3;

        [Name("Haunted Mind")]
        [Description("Default: Nothing - Choose whether Haunted Mind affects Boredom, Depression, Both, or neither.")]
        [Choice("Boredom", "Depression", "Both", "Nothing")]
        public int HauntedMindMode = 3;

        [Name("Broken Body")]
        [Description("Default: Nothing - Choose whether Broken Body affects Boredom, Depression, Both, or neither.")]
        [Choice("Boredom", "Depression", "Both", "Nothing")]
        public int BrokenBodyMode = 3;

        // -------------------------MajorMiseries Requiem stages support----------------------------
        [Section("Requiem stages")]

        [Name("Omen")]
        [Description("Default: Nothing - Choose whether Omen affects Boredom, Depression, both, or neither.")]
        [Choice("Boredom", "Depression", "Both", "Nothing")]
        public int OmenMode = 3;

        [Name("Dirge")]
        [Description("Default: Nothing - Choose whether Dirge affects Boredom, Depression, both, or neither.")]
        [Choice("Boredom", "Depression", "Both", "Nothing")]
        public int DirgeMode = 3;

        [Name("Knell")]
        [Description("Default: Nothing - Choose whether Knell affects Boredom, Depression, both, or neither.")]
        [Choice("Boredom", "Depression", "Both", "Nothing")]
        public int KnellMode = 3;

        [Name("Requiem")]
        [Description("Default: Nothing - Choose whether Requiem affects Boredom, Depression, both, or neither.")]
        [Choice("Boredom", "Depression", "Both", "Nothing")]
        public int RequiemMode = 3;
        // -----------------------------------------------------------------------------------------

        [Section("Advanced")]

        [Name("Show advanced options")]
        [Description("Reveals developer / debug settings.")]
        public bool ShowAdvanced = false;

        [Name("Debug overlay")]
        [Description("Shows live Boredom/Depression values on the HUD.")]
        public bool Debug = false;

        [Name("ML Logging")]
        [Description("Add logs for ModData/Boredom/Depression behavior in the ML console.")]
        public bool IsLogging = false;

        protected override void OnChange(FieldInfo field, object? oldValue, object? newValue)
        {
            base.OnChange(field, oldValue, newValue);

            if (field.Name == nameof(ShowAdvanced))
            {
                SetFieldVisible(nameof(Debug), ShowAdvanced);
                SetFieldVisible(nameof(IsLogging), ShowAdvanced);

                if (!ShowAdvanced)
                {
                    Debug = false;
                    IsLogging = false;
                }
                return;
            }

            if (field.Name == nameof(IsFoodRepetition))
            {
                SetFieldVisible(nameof(FoodTolerance), IsFoodRepetition);
                SetFieldVisible(nameof(FoodPenalty), IsFoodRepetition);
                return;
            }

            if (field.Name == nameof(IsGrayFilter))
            {
                SetFieldVisible(nameof(GrayFilterMax), IsGrayFilter);
                return;
            }

            if (field.Name == nameof(IsAttackAftershock))
            {
                bool show = IsAttackAftershock;

                SetFieldVisible(nameof(WolfPenalty), show);
                SetFieldVisible(nameof(MoosePenalty), show);
                SetFieldVisible(nameof(BearPenalty), show);
                SetFieldVisible(nameof(CougarPenalty), show);
                SetFieldVisible(nameof(InstantStrugglePenalty), show);
                SetFieldVisible(nameof(HoursToApply), show && !InstantStrugglePenalty);
                return;
            }

            if (field.Name == nameof(InstantStrugglePenalty))
            {
                SetFieldVisible(nameof(HoursToApply), IsAttackAftershock && !InstantStrugglePenalty);
                return;
            }
        }

        protected override void OnConfirm()
        {
            if (!ShowAdvanced)
            {
                Debug = false;
                IsLogging = false;
            }

            SetFieldVisible(nameof(Debug), ShowAdvanced);
            SetFieldVisible(nameof(IsLogging), ShowAdvanced);

            SetFieldVisible(nameof(FoodTolerance), IsFoodRepetition);
            SetFieldVisible(nameof(FoodPenalty), IsFoodRepetition);
            SetFieldVisible(nameof(GrayFilterMax), IsGrayFilter);

            bool show = IsAttackAftershock;
            SetFieldVisible(nameof(WolfPenalty), show);
            SetFieldVisible(nameof(MoosePenalty), show);
            SetFieldVisible(nameof(BearPenalty), show);
            SetFieldVisible(nameof(CougarPenalty), show);
            SetFieldVisible(nameof(InstantStrugglePenalty), show);
            SetFieldVisible(nameof(HoursToApply), show && !InstantStrugglePenalty);

            base.OnConfirm();
        }
    }

    internal static class Settings
    {
        public static ModSettings options;

        public static void OnLoad()
        {
            options = new ModSettings();
            options.AddToModSettings("TheLongMood");

            options.SetFieldVisible(nameof(ModSettings.Debug), options.ShowAdvanced);
            options.SetFieldVisible(nameof(ModSettings.IsLogging), options.ShowAdvanced);

            if (!options.ShowAdvanced)
            {
                options.Debug = false;
                options.IsLogging = false;
            }

            options.SetFieldVisible(nameof(ModSettings.FoodTolerance), options.IsFoodRepetition);
            options.SetFieldVisible(nameof(ModSettings.FoodPenalty), options.IsFoodRepetition);
            options.SetFieldVisible(nameof(ModSettings.GrayFilterMax), options.IsGrayFilter);

            bool show = options.IsAttackAftershock;
            options.SetFieldVisible(nameof(ModSettings.WolfPenalty), show);
            options.SetFieldVisible(nameof(ModSettings.MoosePenalty), show);
            options.SetFieldVisible(nameof(ModSettings.BearPenalty), show);
            options.SetFieldVisible(nameof(ModSettings.CougarPenalty), show);
            options.SetFieldVisible(nameof(ModSettings.InstantStrugglePenalty), show);
            options.SetFieldVisible(nameof(ModSettings.HoursToApply), show && !options.InstantStrugglePenalty);
        }
    }
}