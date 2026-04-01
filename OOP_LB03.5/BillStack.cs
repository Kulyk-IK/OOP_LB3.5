using System;

namespace OOP_LB03._5
{
    public enum Nominal { ONE = 1, TWO = 2, FIVE = 5, TEN = 10, TWENTY = 20, FIFTY = 50, ONE_HUNDRED = 100, TWO_HUNDRED = 200, FIVE_HUNDRED = 500, ONE_THOUSAND = 1000};

    public struct BillStack
    {
        public BillStack(Nominal n, int c)
        {
            nominal = n;
            count = c;
        }

        public Nominal nominal { get; set; }
        public int count { get; set; }

        public override string ToString()
        {
            return $"{nominal} ({(int)nominal} грн) x {count} шт.";
        }
    }
}