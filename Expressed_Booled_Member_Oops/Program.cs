using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Expressed_Booled_Member_Oops
{
    class ExpressionBodiedMembers
    {
        //Expression Bodied Method 
        public void PrintMessage() => Console.WriteLine("Hello World");
        //Expression Bodied Property
        public int Square(int x) => x * x;
        //Expression Bodied Constrators 

        public ExpressionBodiedMembers()
        {
            Console.WriteLine("Constructor called!");
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            ExpressionBodiedMembers obj = new ExpressionBodiedMembers();
            obj.PrintMessage();
            Console.WriteLine(obj.Square(6));

        }
    }
}
