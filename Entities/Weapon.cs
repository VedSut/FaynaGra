namespace Project.Entities
{
    public class Weapon
    {
        public string Name;
        public int Price;
        public int AttackBonus;

        public Weapon(string name, int price, int attackBonus)
        {
            this.Name = name;
            this.Price = price;
            this.AttackBonus = attackBonus;
        }
    }
}
