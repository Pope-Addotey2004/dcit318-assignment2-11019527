using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InterfacesToLearn
{
    internal class Rectangle : Shape
    {

        public double Width { get; set; } = 10.25;
        public double Height { get; set; } = 45.45;

        public override double GetArea()
        {
            return Width * Height;
        }

    }
}
