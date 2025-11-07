using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Classes
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Make objects from your classes

            // TYPE NAME   NEW CLASS ()
            //WIZARD:
            //Wizard wiz1 = new Wizard();
            //Wizard wiz2 = new Wizard();
            //Wizard wiz3 = new Wizard();

            //wiz1.name = "Aaron";
            //wiz2.name = "Gandalf";
            //wiz3.name = "Merlin";

            //Console.WriteLine(wiz1.name);
            //Console.WriteLine(wiz2.name);
            //Console.WriteLine(wiz3.name);

            //Console.WriteLine(wiz1.speed);

            //wiz1.ChangeWand();
            //wiz2.Move();
            //wiz3.CastSpell();

            //THIEF:
            Thief thief1 = new Thief();
            Thief thief2 = new Thief();
            Thief thief3 = new Thief();

            thief1.name = "Aaron";
            thief2.name = "Frodo";
            thief3.name = "Gollum";

            Console.WriteLine(thief1.name);
            Console.WriteLine(thief2.name);
            Console.WriteLine(thief3.name);

            Console.WriteLine(thief1.speed);

            thief1.Steal();
            thief2.Sneak();
            thief3.Move();
        }
    }
}
