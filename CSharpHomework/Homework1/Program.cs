namespace Homework1
{
    internal class Program
    {
        static int nullmid(int num) //обнуляет разряд десятков
        {
            if (Math.Abs(num)<100 || Math.Abs(num) >999)
            {
                throw new ArgumentException("Число не трёхзначное");
            }
            int f = num / 100;
            int l = num % 10;
            return f*100 + l;
        }
        static void Main(string[] args)
        {   
            //Задание 1
            Console.WriteLine("Введите трёхзначное число:");
            int num = int.Parse(Console.ReadLine());
            Console.WriteLine(nullmid(num));    
            
        }
    }
}
