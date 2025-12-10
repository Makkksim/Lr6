using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lr6
{
    class Rectangle : GeometricShape
    {
        private double width, height;

        public Rectangle(double width, double height)
        {
            this.width = width;
            this.height = height;
        }

        public override double CalculatePerimeter()
        {
            return 2 * (width + height);
        }
    }

}
