using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace animals
{
    class Program
    {
        static void Main(string[] args)
        {
            animal1 Fox = new Fox();
            animal1 Zebra = new Zebra();
            animal1 Koala = new Koala();
            animal1 Turtle = new Turtle();


            Fox.Eat();
            Fox.Walk();
            Fox.Sleep();
            Fox.Sound();

            Console.WriteLine();

            Zebra.Eat();
            Zebra.Walk();
            Zebra.Sleep();
            Zebra.Sound();

            Console.WriteLine();

            Koala.Eat();
            Koala.Walk();
            Koala.Sleep();
            Koala.Sound();

            Console.WriteLine();

            Turtle.Eat();
            Turtle.Walk();
            Turtle.Sleep();
            Turtle.Sound();

            Console.WriteLine();

            Console.ReadKey();

        }
    }
}
