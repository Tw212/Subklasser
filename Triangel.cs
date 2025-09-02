using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using p;

namespace Subklasser
{
    public class Triangel : Shape
    {
        public Triangel(double height, double width) : base(height, width)
        {
            this.height = height;
            this.width = width;
        }

        public override double Area()
        {
            return height * width / 2;
        }
        public override double Omkrets()
        {
            return height * width / 2;
        }
    }
}