using System;

class Program
{
    static void Main()
    {
        int start;
        int day;
        int[] days = new int[31];

        Console.WriteLine("Выберите с какого дня недели начинается месяц:\n Пн - 1\n Вт - 2\n Ср - 3\n Чт - 4\n Пт - 5\n Сб - 6\n Вс - 7");
        start = Convert.ToInt32(Console.ReadLine());

        int current = start;
        for (int i = 0; i < 31; i++)
        {
            days[i] = current;
            current++;
            if (current > 7)
                current = 1;
        }

        Console.WriteLine("Календарь заполнен\nВведите день месяца(1-31): ");
        day = Convert.ToInt32(Console.ReadLine());

        if (days[day - 1] == 6 || days[day - 1] == 7)
        {
            Console.WriteLine("Выбранный день - выходной");
        }
        else
        {
            Console.WriteLine("Выбранный день - рабочий");
        }
    }
}