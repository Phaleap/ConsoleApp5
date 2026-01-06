using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp5
{
    internal class Program
    {
        class Student
        {
            public double totalFee = 1200;
            public virtual void PayFee()
            {
                Console.WriteLine("Student need to pay: $" + totalFee);
            }
        }
        class AssociateStudent : Student
        {
            public override void PayFee()
            {
                double asPayment = totalFee * 0.75;
                Console.WriteLine("For associate student pay: $" + asPayment);
            }
        }
        class BachelorStudent : Student
        {
                public override void PayFee()
            {
                double bachPayment = totalFee * 0.85;
                Console.WriteLine("For bachelor student pay: $" + bachPayment);
            }
        }
        static void Main(string[] args)
        {
            Student studentAssociate = new AssociateStudent();
            Student studentBachelor = new BachelorStudent();
            studentAssociate.PayFee();
            studentBachelor.PayFee();
        }
    }
}
