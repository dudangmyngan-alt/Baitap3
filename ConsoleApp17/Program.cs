using System;

class Program
{
    static void Main()
    {
        while (true)
        {
            Console.WriteLine("\n===== MENU =====");
            Console.WriteLine("1. Máy tính (+ - * /)");
            Console.WriteLine("2. Tính x = y^2 + 2y + 1 (y từ -5 đến 5)");
            Console.WriteLine("3. Tính vận tốc");
            Console.WriteLine("4. Hình cầu (diện tích & thể tích)");
            Console.WriteLine("5. Kiểm tra ký tự");
            Console.WriteLine("0. Thoát");

            Console.Write("Chọn bài: ");
            int choice = Convert.ToInt32(Console.ReadLine());

            switch (choice)
            {
                case 1: Bai1(); break;
                case 2: Bai2(); break;
                case 3: Bai3(); break;
                case 4: Bai4(); break;
                case 5: Bai5(); break;
                case 0: return;
                default: Console.WriteLine("Chọn sai!"); break;
            }
        }
    }

    // ===== Bài 1 =====
    static void Bai1()
    {
        Console.Write("Nhập số thứ nhất: ");
        double a = Convert.ToDouble(Console.ReadLine());

        Console.Write("Nhập số thứ hai: ");
        double b = Convert.ToDouble(Console.ReadLine());

        Console.Write("Phép toán (+ - * /): ");
        char op = Convert.ToChar(Console.ReadLine());

        double result = 0;

        switch (op)
        {
            case '+': result = a + b; break;
            case '-': result = a - b; break;
            case '*': result = a * b; break;
            case '/':
                if (b != 0) result = a / b;
                else
                {
                    Console.WriteLine("Không chia cho 0!");
                    return;
                }
                break;
            default:
                Console.WriteLine("Phép toán không hợp lệ!");
                return;
        }

        Console.WriteLine("Kết quả: " + result);
    }

    // ===== Bài 2 =====
    static void Bai2()
    {
        for (int y = -5; y <= 5; y++)
        {
            int x = y * y + 2 * y + 1;
            Console.WriteLine($"y = {y}, x = {x}");
        }
    }

    // ===== Bài 3 =====
    static void Bai3()
    {
        Console.Write("Nhập quãng đường (km): ");
        double distance = Convert.ToDouble(Console.ReadLine());

        Console.Write("Giờ: ");
        int h = Convert.ToInt32(Console.ReadLine());
        Console.Write("Phút: ");
        int m = Convert.ToInt32(Console.ReadLine());
        Console.Write("Giây: ");
        int s = Convert.ToInt32(Console.ReadLine());

        double totalHours = h + m / 60.0 + s / 3600.0;

        double speedKmh = distance / totalHours;
        double speedMph = speedKmh * 0.621371;

        Console.WriteLine("Tốc độ (km/h): " + speedKmh);
        Console.WriteLine("Tốc độ (miles/h): " + speedMph);
    }

    // ===== Bài 4 =====
    static void Bai4()
    {
        Console.Write("Nhập bán kính: ");
        double r = Convert.ToDouble(Console.ReadLine());

        double surface = 4 * Math.PI * r * r;
        double volume = (4.0 / 3) * Math.PI * r * r * r;

        Console.WriteLine("Diện tích: " + surface);
        Console.WriteLine("Thể tích: " + volume);
    }

    // ===== Bài 5 =====
    static void Bai5()
    {
        Console.Write("Nhập 1 ký tự: ");
        char c = Console.ReadKey().KeyChar;
        Console.WriteLine();

        if ("aeiouAEIOU".IndexOf(c) >= 0)
        {
            Console.WriteLine("Nguyên âm");
        }
        else if (char.IsDigit(c))
        {
            Console.WriteLine("Chữ số");
        }
        else
        {
            Console.WriteLine("Ký tự khác");
        }
    }
}