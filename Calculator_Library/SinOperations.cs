using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Calculator_Library
{
    public class SinOperations
    {
        public static double Sin(double a) => Math.Sin(a);

        public static double Ctg(double a) => Math.Cos(a) / Math.Sin(a);
    }
}
