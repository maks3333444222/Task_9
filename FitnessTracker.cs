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
