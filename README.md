# Prakt-09 — Фитнес-трекер

Практическая работа №9 «Классы, свойства и конструкторы в C#».

Консольная программа моделирует три этапа тренировки Анны, Бориса и Веры. Класс FitnessTracker хранит пульс, число шагов, расход калорий и заряд батареи, а вычисляемое свойство определяет кардиозону. После тренировки программа выводит итоги, сбрасывает дневную статистику Веры и подзаряжает её часы.

## Исходный код

### Program.cs

```csharp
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
```

### FitnessTracker.cs

```csharp
using System;

public class FitnessTracker
{
    private int _pulse;
    private int _steps;
    private double _calories;
    private int _battery;

    public int Pulse
    {
        get => _pulse;
        set => _pulse = Math.Clamp(value, 40, 220);
    }

    public int Steps
    {
        get => _steps;
        private set => _steps = Math.Max(0, value);
    }

    public double Calories
    {
        get => _calories;
        private set => _calories = Math.Max(0, value);
    }

    public int Battery
    {
        get => _battery;
        private set => _battery = Math.Clamp(value, 0, 100);
    }

    public bool IsCardioZone => Pulse > 130;

    public FitnessTracker() : this(70, 0, 0, 100) { }

    public FitnessTracker(int pulse, int steps, double calories, int battery)
    {
        this.Pulse = pulse;
        this.Steps = steps;
        this.Calories = calories;
        this.Battery = battery;
    }

    public void LogSteps(int steps)
    {
        if (steps <= 0 || Battery == 0)
            return;

        int added = Math.Min(steps, int.MaxValue - Steps);
        if (added == 0)
            return;

        Steps += added;
        Calories += added * (IsCardioZone ? 0.06 : 0.04);
        Battery -= (int)Math.Ceiling(added / 500.0);
    }

    public void Recharge(int percent)
    {
        if (percent > 0)
            Battery += Math.Min(percent, 100 - Battery);
    }

    public void ResetDailyStats()
    {
        Steps = 0;
        Calories = 0;
    }

    public void PrintStatus()
    {
        string zone = IsCardioZone ? "да" : "нет";
        Console.WriteLine($"{Pulse} уд/мин | {Steps} шагов | {Calories:F1} ккал | заряд {Battery}% | кардио: {zone}");
    }
}
```

## Скриншоты работы программы

### Скриншот 1

![Скриншот 1 — Prakt-09: код и результат выполнения](01.png)
