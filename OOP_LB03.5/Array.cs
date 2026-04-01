using System;

namespace OOP_LB03_5
{
    public class Array<T>
    {   
        private int MAX_LENGTH = 100;

        private int length;
        private T[] _array;

        public Array() { }
        public Array(int length)
        {
            if (length > MAX_LENGTH)  length = MAX_LENGTH;

            this.length = length;
            this._array = new T[length];
        }

        public Array(Array<T> array)
        {
            for (int i = 0; i < array.ArrLength(); i++)
            {
                this._array[i] = array[i];
            }
        }

        public bool RangeCheck(int n)
        {
            int len = GetArray().Length;

            return n >= 0 && n < len;
        }

        public int ArrLength()
        {
            return GetArray().Length;
        }

        //Абстрактний метод
        public virtual void Read()
        {  
        }

        public void Display()
        {
            Console.WriteLine(ToString());
        }

        public T this[int index]
        {
            get { return _array[index]; }
            set { _array[index] = value; }
        }

        public override string ToString()
        {
            return "[" + string.Join(", ", (T[])_array).ToString() + "]";
        }
        public T[] GetArray()
        {
            return this._array;
        }

        public void SetArray(T[] array)
        {
            this._array = array;
        }
    }
}