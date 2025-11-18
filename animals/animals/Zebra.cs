using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace animals
{
    class Zebra : animal1
    {

        public void Eat()
        {
            Console.WriteLine(" گورخر علف تازه می‌خورد.");
        }

        public void Walk()
        {
            Console.WriteLine(" گورخر با سرعت در دشت می‌دود.");
        }

        public void Sleep()
        {
            Console.WriteLine(" گورخر در حال ایستاده چرت می‌زند.");
        }

        public void Sound()
        {
            Console.WriteLine(" گورخر صدا می‌دهد: ....!");
        }
    }
}
