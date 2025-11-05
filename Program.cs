using System;
using System.Collections.Generic;

class Circle
{

    public const double PI = 3.14;
}

class Program
{
    static void Main()
    {
        // ---------------- Task 1 ----------------
        string userName = "YourName";
        int luckyNumber = 7;
        Console.WriteLine($"Hello, {userName}! Your lucky number is {luckyNumber}.");
        Console.WriteLine("---------------------------------------------");

        // ---------------- Task 2 ----------------
        
        Console.WriteLine("PI is constant, so it cannot be changed.");
        double radius = 5;
        double area = Circle.PI * radius * radius;
        double perimeter = 2 * Circle.PI * radius;
        Console.WriteLine("Area of Circle: " + area);
        Console.WriteLine("Perimeter of Circle: " + perimeter);
        Console.WriteLine("---------------------------------------------");

        // ---------------- Task 3 ----------------
        byte b = 10;
        short s = 200;
        int i = 3000;
        long l = 40000L;
        float f = 2.5f;
        double d = 3.14159;
        decimal dec = 5.55m;
        char ch = 'A';
        bool isTrue = true;

        string intToString = i.ToString();
        double stringToDouble = double.Parse("3.14");

        Console.WriteLine("byte: " + b);
        Console.WriteLine("short: " + s);
        Console.WriteLine("int: " + i);
        Console.WriteLine("long: " + l);
        Console.WriteLine("float: " + f);
        Console.WriteLine("double: " + d);
        Console.WriteLine("decimal: " + dec);
        Console.WriteLine("char: " + ch);
        Console.WriteLine("bool: " + isTrue);
        Console.WriteLine("Converted int to string: " + intToString);
        Console.WriteLine("Converted string to double: " + stringToDouble);
        Console.WriteLine("---------------------------------------------");

        // ---------------- Task 4 ----------------
        int[] favNumbers = { 9, 3, 7, 1, 5 };
        Array.Sort(favNumbers); // Ascending
        Array.Reverse(favNumbers); // Descending

        Console.WriteLine("Reversed Sorted Array:");
        for (int index = 0; index < favNumbers.Length; index++)
        {
            Console.WriteLine(favNumbers[index]);
        }

        int position = Array.IndexOf(favNumbers, 7);
        Console.WriteLine("Position of 7 in array: " + position);
        Console.WriteLine("---------------------------------------------");

        // ---------------- Task 5 ----------------
        DateTime birthDate = new DateTime(2001, 08, 09);
        DateTime currentDate = DateTime.Now;

        TimeSpan ageSpan = currentDate - birthDate;
        int ageInYears = ageSpan.Days / 365;

        Console.WriteLine("Birthdate: " + birthDate.ToShortDateString());
        Console.WriteLine("Current Date: " + currentDate.ToShortDateString());
        Console.WriteLine("Your Age: " + ageInYears + " years");

        DateTime newDate = birthDate.AddDays(10);
        Console.WriteLine("Birthdate + 10 days: " + newDate.ToShortDateString());
        Console.WriteLine("---------------------------------------------");

        // ---------------- Task 6 ----------------
        List<string> fruits = new List<string> { "Apple", "Mango", "Banana" };
        fruits.Add("Orange");
        fruits.Remove("Banana");

        Console.WriteLine("Fruits List:");
        foreach (string fruit in fruits)
        {
            Console.WriteLine(fruit);
        }

        Dictionary<int, string> fruitDict = new Dictionary<int, string>();
        fruitDict.Add(1, "Apple");
        fruitDict.Add(2, "Mango");
        fruitDict.Add(3, "Orange");

        fruitDict.Add(4, "Pineapple");

        Console.WriteLine("Fruit Dictionary:");
        foreach (var item in fruitDict)
        {
            Console.WriteLine("ID: " + item.Key + " - Fruit: " + item.Value);
        }
    }
}
