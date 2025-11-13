using System;

namespace curriculum_2_10
{
    internal static class Program
    {
        /// <summary>
        /// アプリケーションのメイン エントリ ポイントです。
        /// </summary>
        [STAThread]
        static void Main()
        {

            int num1 = 7;
            int num2 = 3;

            int sum = num1 + num2;
            int sub = num1 - num2;
            int mul = num1 * num2;
            int div = num1 / num2;
            int rem = num1 % num2;

            Console.WriteLine(num1 + " + " + num2 + " = " + sum);
            Console.WriteLine(num1 + " - " + num2 + " = " + sub);
            Console.WriteLine(num1 + " * " + num2 + " = " + mul);
            Console.WriteLine(num1 + " / " + num2 + " = " + div + "余り" + rem);

            int IntTest = 1;
            string StringTest = "01";

            // ② int → string に変換して文字列を連結
            string result1 = "String" + IntTest.ToString();
            Console.WriteLine(result1);

            // ③ string → int に変換して +1 する
            int result2 = int.Parse(StringTest);
            result2++; // インクリメント（+1）

            Console.WriteLine(result2);

            double price = 123.45;

            Console.WriteLine("価格: " + price);

            DateTime today = DateTime.Today;
            DateTime now = DateTime.Now;

            Console.WriteLine("今日の日付: " + today.ToString("yyyy/MM/dd") + " " + now.ToString("HH:mm:ss"));
        }
    }
}
