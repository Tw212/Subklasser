using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Subklasser
{
    public class Rectangel: IShape
    {
        private double height;
        private double width;
        public Rectangel(double height, double width)
        {
            this.height = height;
            this.width = width;
        }

        public double Area()
        {
            return height * width;
        }
        public double Omkrets()
        {
            return (height + width) * 2;
        }

    }
}