namespace MyMath_
{
    internal class Program
    {
        static void Main(string[] args)
        {

            int[] myArray = MyMath.SortArray([1,5,3,2,4]);
            MyMath.PrintArray(myArray);


       
        }

        internal class MyMath
        {

            static public int[] CreateArray()
            {
                int lenghtOfArray = ReadInt();
                int[] numbers = new int[lenghtOfArray];
                for (int i = 0; i < lenghtOfArray; i++)
                {
                    numbers[i] = ReadInt();
                }
                return numbers;
            }

            static public int[] ReverseArray(int[]numbers)
            {
                int lenghtArray = numbers.Length;
                int indexNumber = 0;
                int[] numbersReversed = new int [lenghtArray];
                for (int i = lenghtArray - 1; i >= 0; i--)
                {
                    numbersReversed[i] = numbers[indexNumber];
                    indexNumber++;

                }
                return numbersReversed;

            }

            static public void PrintArray(int[] numbers)
            {
                for (int i = 0; i < numbers.Length; i++)
                {
                    Console.WriteLine(numbers[i]);
                }
            }

            static public int[] SortArray(int[] numbers)
            {
                int storage;
                int i = 0;

                while (i < numbers.Length - 1)
                {
                    
                    if (numbers[i] > numbers[i + 1])
                    {
                    
                        storage = numbers[i];
                        numbers[i] = numbers[i + 1];
                        numbers[i + 1] = storage;
                        i = 0;
                    }
                    else
                    {
                 
                 
                 
                        i++;
                    }
                }

                return numbers;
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

