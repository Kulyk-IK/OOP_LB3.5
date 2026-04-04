using System;

namespace OOP_LB03_5
{
    public class Array
    {   
        private int MAX_LENGTH = 100;
        private int _length;

        //Property
        public int Length
        {
            get => _length;
        }

        private BillStack[] _array;

        public Array() { }
        public Array(int length)
        {
            if (length > MAX_LENGTH)  length = MAX_LENGTH;

            this._length = length;
            this._array = new BillStack[length];
        }

        public Array(Array array)
        {
            for (int i = 0; i < array.Length; i++)
            {
                this._array[i] = array[i];
            }
        }

        public bool RangeCheck(int n)
        {
            int len = GetArray().Length;

            return n >= 0 && n < len;
        }

        public void Read()
        {
            var array = this.GetArray();

            for (int i = 0; i < array.Length; i++)
            {
                Console.WriteLine(array[i].ToString());

                Console.WriteLine("Хочете змінити кількість купюр? Y/y");
                string choice = Console.ReadLine();

                if (choice.Equals("y", StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine("Введіть нову кількість купюр: ");
                    int newCount = int.Parse(Console.ReadLine());
                    array[i].count = newCount;
                }
            }
        }

        public void Display()
        {
            Console.WriteLine(ToString());
        }

        public BillStack this[int index]
        {
            get { return _array[index]; }
            set { _array[index] = value; }
        }

        public override string ToString()
        {
            return "[" + string.Join(", ", (BillStack[])_array).ToString() + "]";
        }
        public BillStack[] GetArray()
        {
            return this._array;
        }

        public void SetArray(BillStack[] array)
        {
            this._array = array;
        }
    }
}