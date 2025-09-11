using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Subklasser
{
    public class Cirkel: IShape
    {
         private double height;
        private double width;
        public Cirkel(double height, double width)
        {
            this.height = height;
            this.width = width;
        }

        public double Area()
        {
            return width * width * Math.PI;
        }
        public double Omkrets()
        {
            return width * 2 * Math.PI;
        }

    }
}