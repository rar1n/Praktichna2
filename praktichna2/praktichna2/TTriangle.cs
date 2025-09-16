using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace praktichna2
{
    public class TTriangle
    {
        public double A { get; set; }
        public double B { get; set; }
        public double C { get; set; }
        public TTriangle()
        {
            A = 1;
            B = 1;
            C = 1;
        }
        public TTriangle(double a, double b, double c)
        {
            A = a;
            B = b;
            C = c;
        }
        public TTriangle (TTriangle t)
        {
            A = t.A;
            B = t.B;
            C = t.C;
        }
        public double Perimeter()
        {
            return A + B + C;
        }
        public double Plosha()
        {
            double p = Perimeter() / 2;
            return Math.Sqrt(p * (p - A) * (p - B) * (p - C));
        }
        public bool IsEqualPlosha(TTriangle o)
        {
            return Math.Abs(this.Plosha() - o.Plosha()) < 0.0001;
        }
        public bool IsEqualPerimeter(TTriangle o)
        {
            return Math.Abs(this.Perimeter() - o.Perimeter()) < 0.0001;
        }
        public static TTriangle operator + (TTriangle t1, TTriangle t2)
        {
            return new TTriangle(t1.A + t2.A, t1.B + t2.B, t1.C + t2.C);
        }
        public static TTriangle operator - (TTriangle t1, TTriangle t2)
        {
            return new TTriangle(t1.A - t2.A, t1.B - t2.B, t1.C - t2.C);
        }
        public static TTriangle operator * (TTriangle t, double k)
        {
            return new TTriangle(t.A * k, t.B * k, t.C * k);
        }
        public static TTriangle operator * (double k, TTriangle t)
        {
            return t * k;
        }
        public override string ToString()
        {
            return $"A = {A}, B = {B}, C = {C}";
        }
    }
}
