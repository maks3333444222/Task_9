using System;

class Program
{
    static void Main()
    {
        
        FitnessTracker[] trackers =
        {
            new FitnessTracker(),
            new FitnessTracker(85, 200, 8, 92),
            new FitnessTracker(95, 400, 16, 78)
        };
        string[] names = { "Анна", "Борис", "Вера" };
        int[] steps = { 300, 500, 800 };
        int[] pulse = { 100, 125, 150 };

        for (int round = 0; round < 3; round++)
        {
            Console.WriteLine($"Этап {round + 1}");
            for (int i = 0; i < trackers.Length; i++)
            {
                trackers[i].Pulse = pulse[i] + round * 5;
                trackers[i].LogSteps(steps[i]);
                Console.Write($"{names[i]}: ");
                trackers[i].PrintStatus();
            }
            Console.WriteLine();
        }

        Console.WriteLine("Итоги тренировки");
        for (int i = 0; i < trackers.Length; i++)
        {
            Console.Write($"{names[i]}: ");
            trackers[i].PrintStatus();
        }

        Console.WriteLine("\nНовый день: сброс и подзарядка часов Веры");
        trackers[2].ResetDailyStats();
        trackers[2].Recharge(50);
        trackers[2].PrintStatus();
    }
}
