using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Classes
{
    internal class Thief
    {
        //Define a Thief's stats - Properties
        public int health = 5;
        public int sneak = 3;
        public int steal = 4;
        public float speed = 4f;
        public float range;
        public string name;
        private string currentLoot;

        public void Sneak()
        {
            Console.WriteLine("Thief effectively Sneaking....");
        }

        public void Steal()
        {
            Console.WriteLine("Thief effectively Steals....");
        }

        public void ChangeLoot()
        {
            Console.WriteLine("Changing Loot");
        }

        public void Move()
        {
            Console.WriteLine($"{name} moves {speed}.");
        }

    }
}
