using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vektorrechner
{
    internal class Vektor
    {
        private Double x=0;
        private Double y=0;
        private Double z=0;

        public Double X { get => x; set => x = value; }
        public Double Y { get => y; set => y = value; }
        public Double Z { get => z; set => z = value; }

        public Vektor(int x, int y, int z) 
        {
            X = x;
            Y = y; 
            Z = z;
        }

        public static Vektor operator + (Vektor a, Vektor b)
        {
            Vektor erg = new Vektor(0, 0, 0);
            erg.X = a.X + b.X;
            erg.Y = a.Y + b.Y;
            erg.Z = a.Z + b.Z;
            return erg;
        }

        public static Double GetLength(Vektor a)
        {
            double length = Math.Sqrt(a.X*a.X + a.Y*a.Y + a.Z*a.Z);
            
            return length;

        }


        public static Double GetAngle(Vektor a, Vektor b)
        {
            Double angle = (Math.Acos(
                (Vektor.GetScalarProduct(a, b)) /
                (Vektor.GetLength(a) * Vektor.GetLength(b))
                )/(2*Math.PI))*360;// *180;//Rückgabe in Grad
            return angle;
        }

        public static Double GetScalarProduct(Vektor a, Vektor b)
        {
            Double scalar = (a.X*b.X + a.Y*b.Y + a.Z*b.Z);

            return scalar;
        }
    }
}
