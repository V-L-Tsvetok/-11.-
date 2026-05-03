using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Задача1
{
    struct Function
    {
        double k;
        double b;

        public Function(double k, double b)
        {
            this.k = k;
            this.b = b;
        }

        public string Root()
        {
            if (k == 0 && b == 0)
                return "Бесконечное множество решений";
            else if (k == 0 && b != 0)
                return "Решений нет";
            else
            {
                double x = - b / k;
                return $"Решение уравнения x = {x:F2}";
            }
        }
    }
}
