//this one is the potion class
namespace PT.Libraries
{
    public class Potion : GameItem
    {
        //property or variable for storing value
        public int HealAmount { get; set;}

        //Constructor, set name from base class or from the Abstract class
        public Potion(string name, int healAmount) : base(name)
        {
            HealAmount = HealAmount;
        }

        //Override 
        public override void UseItem()
        {
            Console.WriteLine("You drank " + Name +"." + " Restored " + HealAmount+" HP!");
        }
    }
}