using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace animals
{
    class Koala : animal1
    {
        public void Eat()
        {
            Console.WriteLine(" کوالا برگ‌های اکالیپتوس می‌خورد.");
        }

        public void Walk()
        {
            Console.WriteLine(" کوالا آهسته روی تنه‌ی درخت حرکت می‌کند.");
        }

        public void Sleep()
        {
            Console.WriteLine(" کوالا روزانه ۱۸ ساعت روی درخت می‌خوابد.");
        }

        public void Sound()
        {
            Console.WriteLine(" کوالا صدای آرام و کوتاه غرغر می‌کند.");
        }
    }
}
