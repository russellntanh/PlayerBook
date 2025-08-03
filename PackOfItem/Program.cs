using System.ComponentModel;

namespace PackOfItem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== INVENTORY ITEM ===");
            Console.WriteLine("1. Add");
            Console.WriteLine("2. Show current state");
            Console.WriteLine("0. Exit");

            while (true)
            {
                int input = Int32.Parse(Console.ReadLine());

                if (input == 0) break;


            }
        }
    }

    public class Pack
    {

    }

    public enum ItemType
    {
        ARROW,
        BOW,
        SWORD,
        WATER
    };

    public class InventoryItem
    {
        public ItemType Type;
        public float Weight { get; set; }
        public float Volume { get; set; }
    }

    public class Sword : InventoryItem
    {
        public Sword(ItemType type, float w, float v)
        {

        }
    }

    public class Arrow : InventoryItem
    {
        public Arrow(ItemType type, float w, float v)
        {

        }
    }

    public class Water : InventoryItem
    {
        public Water(ItemType type, float w, float v)
        {

        }
    }

    public class Bow : InventoryItem
    {
        public Bow(ItemType type, float w, float v)
        {

        }
    }
}
