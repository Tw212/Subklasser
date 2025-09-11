using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;


namespace Subklasser
{   
    public class Triangel : IShape
    {
        private double height;
        private double width;
        public Triangel(double height, double width)
        {
            this.height = height;
            this.width = width;
        }

        public double Area()
        {
            return height * width / 2;
        }
        public double Omkrets()
        {
            double hypotenusa = Math.Sqrt((width * width) + (height * height));
            return height + width + (int)hypotenusa;
        }

    }
}