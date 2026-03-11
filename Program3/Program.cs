using System;
using System.Reflection;
using System.Text;

namespace Program3
{
    public class Strings
    {
        private string data;
        public Strings()
        {
            data = "";
            Console.WriteLine("I created a def constr");
        }
        public Strings(string sth)
        {
            data = sth;
            Console.WriteLine("I created a param constr");
        }
        public Strings(Strings other)
        {
            data = other.data;
            Console.WriteLine("I created a copy constr");
        }
        public int GetLength()
        {
            return data.Length;
        }
        public string GetData()
        {
            return data;
        }
        public static Strings operator +(Strings s1, Strings s2)
        {
            return new Strings(s1.data + s2.data);
        }
        public static Strings operator *(Strings s, int n)
        {
            StringBuilder res = new StringBuilder();

            foreach (char c in s.data)
            {
                for (int j = 0; j < n; j++)
                {
                    res.Append(c);
                }
            }

            return new Strings(res.ToString());
        }
        class Program
        {
            static void Main(string[] args)
            {
                Strings CB1 = new Strings();
                Strings CB2 = new Strings("Wassup");
                Strings temp = new Strings( "Bro");
                Strings CB3 = new Strings(temp);

                CB3 = CB3 * 2;
                Console.WriteLine("CB3 res: " + CB3.GetData());
                CB1 = CB2 + CB3;
                Console.WriteLine("CB1 res: " + CB1.GetData());
                Console.WriteLine("CB1 lenght: " + CB1.GetLength());
                

                Console.ReadLine();

            }
        }
    }
}
