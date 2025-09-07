//this one is the abstract class para mahimo and IGameItem sa interface
namespace PT.Libraries
{
    public abstract class GameItem : IGameItem
    {
        //property or variable para ma store ang mga item
        public string Name { get; set;} //getter para ma read ang value setter para ma edit ang value

        //Constructor
        public GameItem(string name)
        {
            Name = name; //para ma set ang value, this.Name = name; is also okay
        }

        //method showing info sang item
        public void ShowInfo()
        {
            Console.WriteLine("Item:" + Name);
        }

        public abstract void UseItem();// abstract method 
    }

}