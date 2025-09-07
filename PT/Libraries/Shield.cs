// Shield class
namespace PT.Libraries
{
    public class Shield : GameItem
    {
        //property or variable for storing value
        public int Defense { get; set;}

        //Constructor, set name from base class or from the Abstract class
        public Shield(string name, int defense) : base(name)
        {
            Defense = defense;
        }

        //Override 
        public override void UseItem()
        {
            Console.WriteLine("You equipped" + Name +"." + " Defense increased by " + Defense +"!");
        }
    }
}