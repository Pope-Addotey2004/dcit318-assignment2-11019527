using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InterfacesToLearn
{
    internal class Circle : Shape
    {
        public double Radius { get; set; } = 84.0;
        
        public override double GetArea()
        {
            return Math.PI * Radius * Radius;
        }

    }
}
