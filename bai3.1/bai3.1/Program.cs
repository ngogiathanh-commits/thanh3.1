using System;

class Program
{
    static void Main()
    {
        Console.Write("Nhập a: ");
        double a = double.Parse(Console.ReadLine());

        Console.Write("Nhập b: ");
        double b = double.Parse(Console.ReadLine());

        Console.Write("Nhập phép toán (+, -, *, /, %): ");
        char op = char.Parse(Console.ReadLine());

        try
        {
            double ketQua = 0;

            switch (op)
            {
                case '+':
                    ketQua = a + b;
                    break;

                case '-':
                    ketQua = a - b;
                    break;

                case '*':
                    ketQua = a * b;
                    break;

                case '/':
                    if (b == 0)
                        throw new DivideByZeroException();

                    ketQua = a / b;
                    break;

                case '%':
                    if (b == 0)
                        throw new DivideByZeroException();

                    ketQua = a % b;
                    break;

                default:
                    Console.WriteLine("Phép toán không hợp lệ!");
                    return;
            }

            Console.WriteLine($"Kết quả: {ketQua:F2}");
        }
        catch (DivideByZeroException)
        {
            Console.WriteLine("Lỗi: Không thể chia cho 0!");
        }
    }
}
