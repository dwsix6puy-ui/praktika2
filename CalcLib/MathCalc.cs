using System;

namespace CalcLib
{
    public class MathCalc
    {
        public dynamic Sum(dynamic a, dynamic b)
        {
            return a + b;
        }
        public dynamic Minus(dynamic a, dynamic b)
        {
            return a - b;
        }
        public dynamic Umn(dynamic a, dynamic b)
        {
            return a * b;
        }
        public dynamic Del(dynamic a, dynamic b)
        {
            return a / b;
        }
        public dynamic Step(dynamic a, dynamic b)
        {
            dynamic res = 1;
            for (dynamic i = 0; i < b; i++)
            {
                res = res * a;
            }
            return res;
        }
    }
}