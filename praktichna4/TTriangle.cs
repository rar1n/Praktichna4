using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace praktichna4
{
    public class TTriangle<T> where T : struct, IComparable, IConvertible
    {
        public T A { get; set; }
        public T B { get; set; }
        public T C { get; set; }
        public TTriangle()
        {
            A = (T)Convert.ChangeType(1, typeof(T));
            B = (T)Convert.ChangeType(1, typeof(T));
            C = (T)Convert.ChangeType(1, typeof(T));
        }
        public TTriangle(T a, T b, T c)
        {
            A = a;
            B = b;
            C = c;
        }
        public TTriangle(TTriangle<T> t)
        {
            A = t.A;
            B = t.B;
            C = t.C;
        }
        public double Perimeter()
        {
            return Convert.ToDouble(A) + Convert.ToDouble(B) + Convert.ToDouble(C);
        }
        public double Plosha()
        {
            double a = Convert.ToDouble(A);
            double b = Convert.ToDouble(B);
            double c = Convert.ToDouble(C);
            double p = Perimeter() / 2;
            return Math.Sqrt(p * (p - a) * (p - b) * (p - c));
        }
        public bool IsEqualPlosha(TTriangle<T> o)
        {
            return Math.Abs(this.Plosha() - o.Plosha()) < 0.0001;
        }
        public bool IsEqualPerimeter(TTriangle<T> o)
        {
            return Math.Abs(this.Perimeter() - o.Perimeter()) < 0.0001;
        }
        public static TTriangle<T> operator +(TTriangle<T> t1, TTriangle<T> t2)
        {
            dynamic a = t1.A;
            dynamic b = t1.B;
            dynamic c = t1.C;
            dynamic a2 = t2.A;
            dynamic b2 = t2.B;
            dynamic c2 = t2.C;
            return new TTriangle<T>((T)(a + a2), (T)(b + b2), (T)(c + c2));
        }
        public static TTriangle<T> operator -(TTriangle<T> t1, TTriangle<T> t2)
        {
            dynamic a = t1.A;
            dynamic b = t1.B;
            dynamic c = t1.C;
            dynamic a2 = t2.A;
            dynamic b2 = t2.B;
            dynamic c2 = t2.C;
            return new TTriangle<T>((T)(a - a2), (T)(b - b2), (T)(c - c2));
        }
        public static TTriangle<T> operator *(TTriangle<T> t, double k)
        {
            dynamic a = t.A;
            dynamic b = t.B;
            dynamic c = t.C;
            return new TTriangle<T>((T)(a * k), (T)(b * k), (T)(c * k));
        }
        public static TTriangle<T> operator *(double k, TTriangle<T> t)
        {
            return t * k;
        }
        public override string ToString()
        {
            return $"A = {A}, B = {B}, C = {C}";
        }
    }
}
