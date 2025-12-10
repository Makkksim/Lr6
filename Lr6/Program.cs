using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lr6
{
    internal class Program
    {
        static void Main(string[] args)
        {
             
            {
                // Геометрія
                GeometricShape triangle = new Triangle(3, 4, 5);
                Console.WriteLine("Triangle perimeter: " + triangle.CalculatePerimeter());

                GeometricShape rectangle = new Rectangle(5, 10);
                Console.WriteLine("Rectangle perimeter: " + rectangle.CalculatePerimeter());

                // Банківські операції
                BankTransaction deposit = new Deposit(1500);
                deposit.ProcessTransaction();

                BankTransaction withdrawal = new Withdrawal(700);
                withdrawal.ProcessTransaction();

                // Калькулятор
                ICalculator calc = new BasicCalculator();
                Console.WriteLine("Add: " + calc.Add(10, 5));
                Console.WriteLine("Subtract: " + calc.Subtract(10, 5));

                // Смартфон / мережа
                IConnectable phone = new Smartphone();
                phone.ConnectToNetwork("Kyivstar 4G");

                Console.ReadLine();
            }

        }
    }
}
