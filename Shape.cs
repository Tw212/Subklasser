using System.Dynamic;

namespace p
{
    public class Shape
    {
        protected double height;
        protected double width;
        public Shape(double height, double width)
        {
            Height = height;
            Width = width;
        }

        public double Height
        {
            get { return height; }
            set { height = value; }
        }

        public double Width
        {
            get { return width; }
            set { width = value; }
        }

        public virtual double Area()
        {
            return 0;
        }

        public virtual double Omkrets()
        {
            return 0;
        }
        
    }
}