using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BT_TuanMot
{
    public class PTBac1
    {
        public double a, b;
        
        public PTBac1(double a, double b)
        {
            this.a = a;
            this.b = b;
        }
        public virtual string Giai()
        {
            if(a == 0)
            {
                if(b == 0)
                {
                    return "Phuong trinh vo so nghiem";
                }
                else
                {
                    return "Phuong trinh vo nghiem";
                }
            }
            double x = -b / a;
            return "Nghiem x = " + x.ToString();
        }
    }
}
