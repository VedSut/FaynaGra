namespace Project.Entities
{
    public class Armor
    {
        public string Name;
        public int Price;
        public int DefenseBonus;

        public Armor(string name, int price, int defenseBonus)
        {
            this.Name = name;
            this.Price = price;
            this.DefenseBonus = defenseBonus;
        }
    }
}
