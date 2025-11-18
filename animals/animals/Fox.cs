using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace animals
{
    class Fox : animal1
    {
        public void Eat()
        {
            Console.WriteLine(" روباه همه‌چیزخوار.");
        }

        public void Walk()
        {
            Console.WriteLine(" روباه آرام و بی‌صدا حرکت می‌کند.");
        }

        public void Sleep()
        {
            Console.WriteLine(" روباه داخل سوراخ جنگلی می‌خوابد.");
        }

        public void Sound()
        {
            Console.WriteLine(" روباه صدا می‌دهد: !");
        }
    }
}
