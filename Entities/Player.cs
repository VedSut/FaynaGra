namespace Project.Entities
{
    public class Player
    {
        public string Name;
        public int Level;
        public int LevelCup;
        public int Experience;
        public int Strength;
        public int Endurance;
        public int Agility;
        public int Intelligence;
        public int Health;
        public int MaxHealth;
        public int Mana;
        public int MaxMana;
        public int Gold;
        public Weapon Weapon;
        public Armor Armor;
        public double CriticalChance;

        public Player(string name, int level)
        {
            this.Name = name;
            this.Level = level;
            this.LevelCup = 100;
            this.Experience = 0;
            this.Strength = 0;
            this.Endurance = 0;
            this.Agility = 0;
            this.Intelligence = 0;
            this.Health = 100;
            this.MaxHealth = 100;
            this.Mana = 100;
            this.MaxMana = 100;
            this.Gold = 100;
            this.Weapon = null;
            this.Armor = null;
            this.CriticalChance = 0;
        }
    }
}
