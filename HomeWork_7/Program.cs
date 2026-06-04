

using Microsoft.VisualBasic;
using System.Security.Cryptography.X509Certificates;

namespace HomeWork_7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region first
            Console.WriteLine("Enter radius");
            int number = Convert.ToInt32(Console.ReadLine());
            int r = number;
            int bigSquareA = 2 * r;
            int littleSquareS = (r * r) * 2;
            int bigSquareS = bigSquareA * bigSquareA;
            Console.WriteLine(bigSquareS - littleSquareS);
            #endregion

            #region second
            Console.WriteLine("Enter something");
            char[] chars = Console.ReadLine().ToCharArray();

            bool allSame = true;
            for (int i = 1; i < chars.Length; i++)
            {
                if (chars[i] != chars[0])
                {
                    allSame = false;
                    break;
                }
            }
            if (allSame)
            {
                Console.WriteLine("yes");
            }
            else
            {
                Console.WriteLine("no");
            }

            #endregion

            #region third
            Console.WriteLine("Team result");
            Console.Write("wins ");
            int n = Convert.ToInt32(Console.ReadLine());
            Console.Write("draws ");
            int n1 = Convert.ToInt32(Console.ReadLine());
            Console.Write("lose ");
            int n2 = Convert.ToInt32(Console.ReadLine());
            int wins = n * 3;
            int lose = n2 * 0;
            int draws = n1 * 1;
            int sum = wins + lose + draws;
            Console.WriteLine("result " + sum);

            #endregion
            
        }
    }
}