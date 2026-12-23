namespace TheLongMood.Persistence
{
    [Serializable]
    internal class MoodState
    {
        public float Boredom;
        public float Depression;
        public float AftershockPool;
        public float AftershockRemainingHours;
        public Dictionary<string, float> FoodRepetition = new();
    }
}