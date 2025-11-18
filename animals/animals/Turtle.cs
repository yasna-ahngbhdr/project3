using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace animals
{
    class Turtle : animal1
    {
        public void Eat()
        {
            Console.WriteLine(" لاک‌پشت برگ و سبزیجات می‌خورد.");
        }

        public void Walk()
        {
            Console.WriteLine(" لاک‌پشت بسیار آرام روی زمین حرکت می‌کند.");
        }

        public void Sleep()
        {
            Console.WriteLine(" لاک‌پشت داخل لاکش استراحت می‌کند.");
        }

        public void Sound()
        {
            Console.WriteLine(" لاک‌پشت معمولاً صدای خاصی تولید نمی‌کند.");
        }
    }
}
