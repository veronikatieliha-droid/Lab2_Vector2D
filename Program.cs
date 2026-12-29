using System;
using System.Text;
using Vector2DLib;

namespace Vector2DDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            Vector2D v1 = new Vector2D(3, 4);
            Vector2D v2 = new Vector2D(1, 2);
            Vector2D vZero = new Vector2D();
            Vector2D vCopy = new Vector2D(v1);

            Console.WriteLine($"v1 = {v1}, довжина = {v1.Length:F2}");
            Console.WriteLine($"v2 = {v2}, довжина = {v2.Length:F2}");
            Console.WriteLine($"vZero = {vZero}");
            Console.WriteLine($"vCopy = {vCopy}\n");

            Console.WriteLine($"v1 + v2 = {v1 + v2}");
            Console.WriteLine($"v1 - v2 = {v1 - v2}");
            Console.WriteLine($"v1 * 2.5 = {v1 * 2.5}");
            Console.WriteLine($"2.5 * v1 = {2.5 * v1}");
            Console.WriteLine($"v1 * v2 (скалярний) = {v1 * v2:F2}\n");

            Console.WriteLine(v1 ? "v1 -> true" : "v1 -> false");
            Console.WriteLine(vZero ? "vZero -> true" : "vZero -> false\n");

            double len = v1;
            Vector2D fromDouble = (Vector2D)7.5;
            Console.WriteLine($"implicit double: {len:F2}, explicit Vector2D: {fromDouble}\n");

            Console.WriteLine($"v1 == vCopy: {v1 == vCopy}");
            Console.WriteLine($"v1 != v2: {v1 != v2}");
            Console.WriteLine($"v1 > v2: {v1 > v2}");
            Console.WriteLine($"v1 < v2: {v1 < v2}\n");

            Vector2D userVec = new Vector2D();
            userVec.Input();
            Console.WriteLine($"Введений вектор: {userVec}");
        }
    }
}