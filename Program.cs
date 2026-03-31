using System;
using System.Collections.Generic;

class HexNumber
{
    private List<char> digits;

    public HexNumber()
    {
        digits = new List<char> { '0' };
    }

    public HexNumber(string hex)
    {
        if (!IsValidHex(hex))
            throw new ArgumentException("Некоректне шістнадцяткове число.");

        digits = new List<char>(Normalize(hex).ToUpper());
    }

    public HexNumber(HexNumber other)
    {
        digits = new List<char>(other.digits);
    }

    ~HexNumber() { }

    public void SetValue(string hex)
    {
        if (!IsValidHex(hex))
            throw new ArgumentException("Некоректне шістнадцяткове число.");

        digits = new List<char>(Normalize(hex).ToUpper());
    }

    public string GetValue()
    {
        return new string(digits.ToArray());
    }

    public void Print()
    {
        Console.WriteLine("HEX: " + GetValue() + " | DEC: " + ToDecimal());
    }

    public static bool IsValidHex(string hex)
    {
        if (string.IsNullOrWhiteSpace(hex))
            return false;

        hex = hex.ToUpper();

        foreach (char c in hex)
        {
            if (!((c >= '0' && c <= '9') || (c >= 'A' && c <= 'F')))
                return false;
        }

        return true;
    }

    public static string BinaryToHex(string binary)
    {
        if (string.IsNullOrWhiteSpace(binary))
            throw new ArgumentException("Порожній двійковий рядок.");

        foreach (char c in binary)
        {
            if (c != '0' && c != '1')
                throw new ArgumentException("Некоректне двійкове число.");
        }

        long value = Convert.ToInt64(binary, 2);
        return Convert.ToString(value, 16).ToUpper();
    }

    public long ToDecimal()
    {
        long result = 0;

        foreach (char c in digits)
        {
            result = result * 16 + HexCharToInt(c);
        }

        return result;
    }

    public static HexNumber FromDecimal(long value)
    {
        if (value < 0)
            throw new ArgumentException("Число повинно бути натуральним.");

        return new HexNumber(Convert.ToString(value, 16).ToUpper());
    }

    public static HexNumber operator +(HexNumber a, HexNumber b)
    {
        return FromDecimal(a.ToDecimal() + b.ToDecimal());
    }

    public static HexNumber operator -(HexNumber a, HexNumber b)
    {
        long result = a.ToDecimal() - b.ToDecimal();

        if (result < 0)
            throw new ArgumentException("Результат віднімання від'ємний.");

        return FromDecimal(result);
    }

    public static HexNumber operator *(HexNumber a, HexNumber b)
    {
        return FromDecimal(a.ToDecimal() * b.ToDecimal());
    }

    public static HexNumber operator /(HexNumber a, HexNumber b)
    {
        if (b.ToDecimal() == 0)
            throw new DivideByZeroException("Ділення на нуль.");

        return FromDecimal(a.ToDecimal() / b.ToDecimal());
    }

    public static bool operator ==(HexNumber a, HexNumber b)
    {
        return a.ToDecimal() == b.ToDecimal();
    }

    public static bool operator !=(HexNumber a, HexNumber b)
    {
        return a.ToDecimal() != b.ToDecimal();
    }

    public static bool operator >(HexNumber a, HexNumber b)
    {
        return a.ToDecimal() > b.ToDecimal();
    }

    public static bool operator <(HexNumber a, HexNumber b)
    {
        return a.ToDecimal() < b.ToDecimal();
    }

    public static bool operator >=(HexNumber a, HexNumber b)
    {
        return a.ToDecimal() >= b.ToDecimal();
    }

    public static bool operator <=(HexNumber a, HexNumber b)
    {
        return a.ToDecimal() <= b.ToDecimal();
    }

    public override bool Equals(object obj)
    {
        if (obj is HexNumber)
            return this == (HexNumber)obj;
        return false;
    }

    public override int GetHashCode()
    {
        return ToDecimal().GetHashCode();
    }

    private static int HexCharToInt(char c)
    {
        if (c >= '0' && c <= '9')
            return c - '0';

        return c - 'A' + 10;
    }

    private static string Normalize(string hex)
    {
        hex = hex.TrimStart('0');
        if (hex == "")
            return "0";
        return hex;
    }
}

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Console.Write("Введіть кількість елементів масиву: ");
        int n = int.Parse(Console.ReadLine());

        HexNumber[] arr = new HexNumber[n];

        for (int i = 0; i < n; i++)
        {
            while (true)
            {
                Console.Write("Введіть " + (i + 1) + "-е число у шістнадцятковій системі: ");
                string input = Console.ReadLine();

                if (HexNumber.IsValidHex(input))
                {
                    arr[i] = new HexNumber(input);
                    break;
                }
                else
                {
                    Console.WriteLine("Помилка! Некоректне шістнадцяткове число.");
                }
            }
        }

        Array.Sort(arr, delegate (HexNumber a, HexNumber b)
        {
            return b.ToDecimal().CompareTo(a.ToDecimal());
        });

        Console.WriteLine();
        Console.WriteLine("Відсортований масив за спаданням:");
        for (int i = 0; i < arr.Length; i++)
        {
            Console.WriteLine("HEX: " + arr[i].GetValue() + " | DEC: " + arr[i].ToDecimal());
        }

        Console.WriteLine();
        Console.WriteLine("Демонстрація операцій:");

        HexNumber x = new HexNumber("A");
        HexNumber y = new HexNumber("5");

        Console.WriteLine("x = " + x.GetValue() + " (" + x.ToDecimal() + ")");
        Console.WriteLine("y = " + y.GetValue() + " (" + y.ToDecimal() + ")");
        Console.WriteLine("x + y = " + (x + y).GetValue() + " (" + (x + y).ToDecimal() + ")");
        Console.WriteLine("x - y = " + (x - y).GetValue() + " (" + (x - y).ToDecimal() + ")");
        Console.WriteLine("x * y = " + (x * y).GetValue() + " (" + (x * y).ToDecimal() + ")");
        Console.WriteLine("x / y = " + (x / y).GetValue() + " (" + (x / y).ToDecimal() + ")");

        Console.WriteLine();
        Console.WriteLine("Переведення з двійкової у шістнадцяткову:");
        string binary = "10101111";
        string hexFromBinary = HexNumber.BinaryToHex(binary);
        Console.WriteLine(binary + " -> " + hexFromBinary);

        Console.WriteLine();
        Console.WriteLine("Операції порівняння:");
        Console.WriteLine("x == y : " + (x == y));
        Console.WriteLine("x != y : " + (x != y));
        Console.WriteLine("x > y  : " + (x > y));
        Console.WriteLine("x < y  : " + (x < y));
        Console.WriteLine("x >= y : " + (x >= y));
        Console.WriteLine("x <= y : " + (x <= y));
    }
}
