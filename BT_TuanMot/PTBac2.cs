using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BT_TuanMot
{
    public class PTBac2 : PTBac1
    {
        public double c;
        
        public PTBac2(double a, double b, double c) : base(a,b)
        {
            this.c = c;
        }

        public override string Giai()
        {
            if(a == 0)
            {
                return "PT la bac 1: \n" + base.Giai();
            }

            double delta = b * b - 4 * a * c;

            if(delta < 0)
            {
                return "PT vo nghiem";
            }
            else if(delta == 0)
            {
                double x = -b / (2 * a);
                return "PT co nghiem kiep x = " + x;
            }
            else
            {
                double x1 = (-b + Math.Sqrt(delta)) / (2 * a);
                double x2 = (-b - Math.Sqrt(delta)) / (2 * a);

                return $"PT co 2 nghiem:\nx1 = {x1}\nx2 = {x2}";
            }
        }
    }
}
