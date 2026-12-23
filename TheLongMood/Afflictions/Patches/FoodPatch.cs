namespace TheLongMood.Afflictions.Patches
{
    internal class FoodPatch
    {
        private struct MealState
        {
            public FoodItem? Food;
            public string Name;
            public float StartingCalories;
        }

        private static string GetFoodName(GearItem gearItem)
        {
            return gearItem.name.Replace("(Clone)", "").Trim().Replace("GEAR_Raw", "GEAR_Cooked");
        }

        private static float GetCaloriesEaten(MealState meal, bool success, float progress)
        {
            if (meal.Food != null)
            {
                float eaten = meal.StartingCalories - meal.Food.m_CaloriesRemaining;
                if (eaten > 0f) return eaten;

                if (!success && meal.Food.m_MustConsumeAll) return 0f;
            }

            return success ? meal.StartingCalories : meal.StartingCalories * Mathf.Clamp01(progress);
        }

        [HarmonyPatch(typeof(PlayerManager), nameof(PlayerManager.EatingComplete_Internal))]
        internal static class EatingComplete_Patch
        {
            private static void Prefix(PlayerManager __instance, out MealState __state)
            {
                __state = default;

                var gearItem = __instance.m_FoodItemEaten;
                if (gearItem == null || gearItem.m_FoodItem == null) return;

                __state.Food = gearItem.m_FoodItem;
                __state.Name = gearItem.m_FoodItem.m_IsDrink ? string.Empty : GetFoodName(gearItem);
                __state.StartingCalories = __instance.m_FoodItemEatenStartingCalories;
            }

            private static void Postfix(bool success, float progress, MealState __state)
            {
                if (__state.Name == null) return;

                Core.Instance?.OnFoodEaten(__state.Name, GetCaloriesEaten(__state, success, progress));
            }
        }
    }
}