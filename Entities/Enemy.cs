namespace Project.Entities
{
    public class Enemy
    {
        public string Name;
        public int Level;
        public int Attack;
        public int Defense;
        public int Health;
        public int MaxHealth;
        public int RewardGold;
        public int RewardXP;
        public string SpecialAbility;

        public Enemy(string name, int level, int attack, int defense, int health, int maxHealth, int rewardGold, int rewardXP, string specialAbility)
        {
            this.Name = name;
            this.Level = level;
            this.Attack = attack;
            this.Defense = defense;
            this.Health = health;
            this.MaxHealth = maxHealth;
            this.RewardGold = rewardGold;
            this.RewardXP = rewardXP;
            this.SpecialAbility = specialAbility;
        }
    }
}
