using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InheritanceAndMethodOveridding
{
    internal class Animal
    {
        virtual public void  MakeSound()
        {
            Console.WriteLine("AN animal makes a sound");
        }

    }
}
