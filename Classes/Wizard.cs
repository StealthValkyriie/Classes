using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Classes
{
    internal class Wizard //Keep each class focused on one thing in your game.
    {
        // PUBLIC MEMBERS ARE ACCESSIBLE IN OTHER CLASSES VIA "."
        // PRIVATE MEMBERS ARE NOT

        //1. define a wizard's stats - Properties
        public int health = 5;
        public int mana = 0;
        public float speed = 4f;
        public float range;
        public string name;
        public string currentWand;

        //2. define a wizard's actions - METHODS
        public void Move()
        {
            Console.WriteLine($"{name} moves {speed}.");
        }
        public void CastSpell()
        {
            Console.WriteLine("Casting Spell");
        }
        public void ChangeWand()
        {
            Console.WriteLine("Changing Wand");
        }


    }

}
