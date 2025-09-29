using System;
using System.Numerics;

namespace ConsoleApp4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //// By Value → الدالة بتاخد نسخة من المتغير الأصلي، أي تعديل يحصل جواها ما يأثرش على المتغير الأصلي
            // By Reference → الدالة بتاخد المتغير نفسه، وأي تعديل يحصل جواها يغير المتغير الأصلي
            #region Q1

            //int x = 5;


            //AddByValue(x);
            //Console.WriteLine(x);


            //AddByReference(ref x);
            //Console.WriteLine(x);

            #endregion
            //}
            #region Q1
            //static void AddByValue(int num)
            //{
            //    num = num + 10;
            //    Console.WriteLine(num);
            //}

            //static void AddByReference(ref int num)
            //{
            //    num = num + 10;
            //    Console.WriteLine(num);
            //}
            #endregion

            // Q2 i didnt understand it well

            #region Q3 
            //    static void Main()
            //    {
            //        Console.Write("Enter first number: ");
            //        int num1 = int.Parse(Console.ReadLine());

            //        Console.Write("Enter second number: ");
            //        int num2 = int.Parse(Console.ReadLine());

            //        Console.Write("Enter third number: ");
            //        int num3 = int.Parse(Console.ReadLine());

            //        Console.Write("Enter fourth number: ");
            //        int num4 = int.Parse(Console.ReadLine());

            //        string result = Calculate(num1, num2, num3, num4);
            //        Console.WriteLine(result);
            //    }

            //    static string Calculate(int a, int b, int c, int d)
            //    {
            //        int sum = a + b;
            //        int sub = c - d;
            //        return "Summ = " + sum + ", Subtraction = " + sub;
            //    }
            //}
            #endregion
            #region Q4
            //static void Main()
            //{
            //    Console.Write("Enter number: ");
            //    int number = int.Parse(Console.ReadLine());

            //    int sum = SumOfDigits(number);

            //    Console.WriteLine("The sum of the digits of the number is:");
            //}

            //static int SumOfDigits(int num)
            //{
            //    int sum = 0;

            //    while (num > 0)
            //    {
            //        sum += num % 10; 
            //        num /= 10;       
            //    }

            //    return sum;
            //}
            #endregion
            #region Q5
            //static void Main()
            //{
            //    Console.Write("Enter a number: ");
            //    int inputNumber = int.Parse(Console.ReadLine());

            //    bool isPrimeNumber = IsPrime(inputNumber);

            //    if (isPrimeNumber)
            //        Console.WriteLine(inputNumber + " is a prime number.");
            //    else
            //        Console.WriteLine(inputNumber + " is not a prime number.");
            //}

            //static bool IsPrime(int value)
            //{
            //    if (value <= 1)
            //        return false; 

            //    for (int i = 2; i <= value / 2; i++)
            //    {
            //        if (value % i == 0)
            //            return false; 
            //    }

            //    return true; 
            //}

            #endregion
            #region Q6
            //static void Main()
            //{
            //    int[] myNumbers = { 12, 7, 30, 4, 21 };

            //    int smallest = 0;
            //    int largest = 0;

            //    FindMinMax(myNumbers, ref smallest, ref largest);

            //    Console.WriteLine(smallest);
            //    Console.WriteLine( largest);
            //}

            //static void FindMinMax(int[] array, ref int minValue, ref int maxValue)
            //{
            //    if (array.Length == 0)
            //        return;

            //    minValue = array[0];
            //    maxValue = array[0];

            //    for (int i = 1; i < array.Length; i++)
            //    {
            //        if (array[i] < minValue)
            //            minValue = array[i];
            //        if (array[i] > maxValue)
            //            maxValue = array[i];
            //    }
            //}
            #endregion
            #region Q7
            //static void Main()
            //{
            //    Console.Write("Enter a number: ");
            //    int num = int.Parse(Console.ReadLine());

            //    long factResult = GetFactorial(num);

            //    Console.WriteLine(factResult);
            //}

            //static long GetFactorial(int n)
            //{
            //    long result = 1;

            //    for (int i = 1; i <= n; i++)
            //    {
            //        result *= i;
            //    }

            //    return result;
            //}
            #endregion
            #region Q8
            //static void Main()
            //{
            //    Console.Write("Enter text: ");
            //    string input = Console.ReadLine();

            //    Console.Write("Enter position (0 based): ");
            //    int pos = int.Parse(Console.ReadLine());

            //    Console.Write("Enter  letter: ");
            //    char letter = Console.ReadLine()[0];

            //    string updatedText = ReplaceLetter(input, pos, letter);

            //    Console.WriteLine(updatedText);
            //}

            //static string ReplaceLetter(string text, int index, char newLetter)
            //{
            //    char[] letters = text.ToCharArray();

            //    if (index >= 0 && index < letters.Length)
            //    {
            //        letters[index] = newLetter;
            //    }

            //    return new string(letters);
            //}
            #endregion
            #region Q9


            //Console.Write("Enter how many numbers you want: ");
            //int n = Convert.ToInt32(Console.ReadLine());

            //int sum = 0; 

            //for (int i = 1; i <= n; i++)
            //{
            //    Console.Write("Enter number " + i + ": ");
            //    int num = Convert.ToInt32(Console.ReadLine());
            //    sum = sum + num; 
            //}

            //Console.WriteLine("The sum of all numbers = " + sum);

            #endregion

            #region Q10
            //int sizeArr1 = int.Parse(Console.ReadLine());
            //int[] arrayOne = new int[sizeArr1];
            //int[] arrayTwo = new int[sizeArr1];
            //for (int i = 0; i < sizeArr1; i++) arrayOne[i] = int.Parse(Console.ReadLine());
            //for (int i = 0; i < sizeArr1; i++) arrayTwo[i] = int.Parse(Console.ReadLine());
            //int[] mergedArr = new int[sizeArr1 * 2];
            //for (int i = 0; i < sizeArr1; i++) mergedArr[i] = arrayOne[i];
            //for (int i = 0; i < sizeArr1; i++) mergedArr[sizeArr1 + i] = arrayTwo[i];
            //Array.Sort(mergedArr);
            //foreach (var x in mergedArr) Console.Write(x + " ");
            //Console.WriteLine();
            #endregion
            #region Q11
            //int sizeFreq = int.Parse(Console.ReadLine());
            //int[] freqArray = new int[sizeFreq];
            //for (int i = 0; i < sizeFreq; i++) freqArray[i] = int.Parse(Console.ReadLine());
            //bool[] visitedArr = new bool[sizeFreq];
            //for (int i = 0; i < sizeFreq; i++)
            //{
            //    if (visitedArr[i]) continue;
            //    int cnt = 1;
            //    for (int j = i + 1; j < sizeFreq; j++)
            //    {
            //        if (freqArray[i] == freqArray[j])
            //        {
            //            visitedArr[j] = true;
            //            cnt++;
            //        }
            //    }
            //    Console.WriteLine(freqArray[i] + " occurs " + cnt + " times");
            //}
            #endregion
            #region Q12
            //int lenArr = int.Parse(Console.ReadLine());
            //int[] arrMaxMin = new int[lenArr];
            //for (int i = 0; i < lenArr; i++) arrMaxMin[i] = int.Parse(Console.ReadLine());
            //int maxElement = arrMaxMin[0];
            //int minElement = arrMaxMin[0];
            //for (int i = 1; i < lenArr; i++)
            //{
            //    if (arrMaxMin[i] > maxElement) maxElement = arrMaxMin[i];
            //    if (arrMaxMin[i] < minElement) minElement = arrMaxMin[i];
            //}
            //Console.WriteLine("Max = " + maxElement);
            //Console.WriteLine("Min = " + minElement)
            #endregion
            #region Q13
            //int lenArr24 = int.Parse(Console.ReadLine());
            //int[] arr24 = new int[lenArr24];
            //for (int i = 0; i < lenArr24; i++) arr24[i] = int.Parse(Console.ReadLine());
            //int maxVal = int.MinValue;
            //int secondMaxVal = int.MinValue;
            //for (int i = 0; i < lenArr24; i++)
            //{
            //    if (arr24[i] > maxVal) maxVal = arr24[i];
            //}
            //for (int i = 0; i < lenArr24; i++)
            //{
            //    if (arr24[i] > secondMaxVal && arr24[i] != maxVal) secondMaxVal = arr24[i];
            //}
            //Console.WriteLine("Max = " + maxVal + ", Second Max = " + secondMaxVal);
            #endregion
            #region Q14
            //int lenArr25 = int.Parse(Console.ReadLine());
            //int[] arr25 = new int[lenArr25];
            //for (int i = 0; i < lenArr25; i++) arr25[i] = int.Parse(Console.ReadLine());
            //int longestDist = -1;
            //for (int i = 0; i < lenArr25; i++)
            //{
            //    for (int j = i + 1; j < lenArr25; j++)
            //    {
            //        if (arr25[i] == arr25[j] && (j - i - 1) > longestDist)
            //            longestDist = j - i - 1;
            //    }
            //}
            //Console.WriteLine("Longest distance = " + longestDist);
            #endregion
            #region Q15
            //string sentenceInput = Console.ReadLine();
            //string[] wordsArr = sentenceInput.Split(' ');
            //Array.Reverse(wordsArr);
            //Console.WriteLine(string.Join(" ", wordsArr));
            #endregion
            #region Q16 // i didnt understand it well   

            #endregion
            #region Q17
            //int lenArr27 = int.Parse(Console.ReadLine());
            //int[] arr27 = new int[lenArr27];
            //for (int i = 0; i < lenArr27; i++) arr27[i] = int.Parse(Console.ReadLine());
            //for (int i = lenArr27 - 1; i >= 0; i--) Console.Write(arr27[i] + " ");
            //Console.WriteLine();
            #endregion




        }
    }
}
