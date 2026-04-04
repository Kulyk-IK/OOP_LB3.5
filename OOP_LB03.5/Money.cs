using OOP_LB03_5;
using System;
using System.Linq;
using System.Xml.Serialization;

namespace OOP_LB03_5
{
    public class Money : Array
    {
        public Money() : base(Enum.GetNames(typeof(Nominal)).Length)
        {
        }

        public Money(int length) : base(length)
        {
        }

        public Money(Money other) : base(other.Length)
        {
            for (int i = 0; i < other.Length; i++)
            {
                base[i] = other[i];
            }
        }

        public void SortByNominal()
        {
            var sorted = this.GetArray()
                             .OrderBy(x => (int)x.nominal)
                             .ToArray();

            this.SetArray(sorted);
        }

        public int GetSum()
        {
            var array = this.GetArray();

            int sum = 0;

            for (int i = 0; i < array.Length; i++)
            {
                sum += (int)array[i].nominal * array[i].count;
            }

            return sum;
        }

        public override string ToString()
        {
            var array = GetArray();
            if (array == null) return "[]";

            return "Гаманець: [\n  " + string.Join(",\n  ", array.Select(x => x.ToString())) + "\n]";
        }

        public static Money operator +(Money left, Money right)
        {
            Money newMoney = new Money(right.Length);

            for (int i = 0; i < right.Length; i++)
            {
                BillStack temp = right[i];
                temp.count += left[i].count;

                newMoney[i] = temp;
            }

            return newMoney;
        }

        public static Money operator -(Money left, Money right)
        {
            Money newMoney = new Money(right.Length);

            for (int i = 0; i < right.Length; i++)
            {
                BillStack temp = right[i];
                temp.count -= left[i].count;

                newMoney[i] = temp;
            }

            return newMoney;
        }

        public static bool operator ==(Money left, Money right)
        {
            return left.GetSum() == right.GetSum();
        }

        public static bool operator !=(Money left, Money right)
        {
            return right.GetSum() != left.GetSum();
        }
    }
}