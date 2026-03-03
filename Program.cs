using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
/*Name:
 Student No:
 Project name:
 
 
 
 */
namespace Conditional_statements
{
    internal class Program
    {
        static void Main(string[] args)
        {
            const decimal Base_fee = 180m;
            const decimal L1 = 1.50m;
            const decimal L2 = 2.50m;
            const decimal L3 = 3.50m;
            const decimal L4 = 4.50m;



            Console.Write("Enter the number of transactions done for the month");
            int iTransaction = int.Parse(Console.ReadLine());

            decimal mTotalFees = Base_fee;


            if (iTransaction< 20)
            {
                mTotalFees =  +iTransaction * L1;

            }


            else if (iTransaction >= 20 && iTransaction < 40)
            {
                mTotalFees += iTransaction * L1;
            }


            else if (iTransaction >= 40 && iTransaction < 59)
            {
                mTotalFees += iTransaction * L2;
            }

            else if (iTransaction >60)
            {
                mTotalFees += iTransaction * L3;
            }


            else if (iTransaction > 60)
            {
                mTotalFees += iTransaction * L4;
            }

            else
            {
                Console.WriteLine("Invalid input");
            }







            Console.WriteLine("\nPress any key to exit");
            Console.ReadKey();

        }
    }
}
