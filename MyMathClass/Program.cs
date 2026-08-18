namespace MyMathClass
{
    internal class Program
    {
        static void Main(string[] args)
        {




            Console.WriteLine("Schreibe kgV um das kgV zu berechnen");
            Console.WriteLine("Schreibe ggT umd das ggT zu berechnen");
            Console.WriteLine("Schreibe Escape um das Programm zu beenden");

            while (true)
            {
                Console.WriteLine("kgV oder ggT oder Escape ? : ");

                string userInput = Console.ReadLine();

                if (userInput == "kgV" || userInput == "ggT")
                {
                    MyMath.ShowResult(userInput);  
                }

                if (userInput == "Escape")
                {
                    break;
                }
            }
        }

        internal class MyMath
        {





            static public void ShowResult(string userInput)
            {
                int a = ReadInt();
                int b = ReadInt();
                if (userInput == "ggT")
                {
                    Console.WriteLine($"ggT von {a} und {b} ist {Calc_ggT(a, b)}");
                }
                else
                {
                    Console.WriteLine($"kgV von {a} und {b} ist {Calc_kgV(a, b)}");
                }
            }



            static public int ReadInt()
            {

                Console.WriteLine("Enter a number : ");
                while (true)
                {
                    int a = Convert.ToInt32(Console.ReadLine());
                    if (a > 0)
                    {
                        return a;
                    }
                    Console.WriteLine("Your number must be grather then 0, please enter again : ");

                }

            }






            static public int Calc_ggT(int a, int b)
            {
                int z;
                while (b != 0)
                {
                    z = a % b;
                    a = b;
                    b = z;
                }
                return a;
            }

            static public int Calc_kgV(int a, int b)
            {
                int z = a;
                while (a % b != 0)
                {
                    a += z;
                }
                return a;
            }
        
        
            static public int Calc_Lowest(int[] numbers)
            {
                int lowestNumber = numbers[0];
                for (int i = 0; i < numbers.Length; i++)
                {
                    if (lowestNumber > numbers[i])
                    {
                        lowestNumber = numbers[i];
                    }
                }
                return lowestNumber;
            }

            static public int Calc_Highest(int[] numbers)
            {
                int highestNumber = numbers[0];
                for (int i = 0; i < numbers.Length; i++)
                {
                    if (highestNumber < numbers[i])
                    {
                        highestNumber = numbers[i];
                    }
                }
                return highestNumber;
            }

            static public double Calc_Mean(int[] numbers)
            {
                double mean = 0;
                for (int i = 0; i < numbers.Length; i++)
                {
                    mean += numbers[1];
                }
                int amountNumbers = numbers.Length; amountNumbers += 1;
                mean /= amountNumbers;
                return mean;



            }



        }
    }
}

