try
{
    ForceMotion fm1 = new ForceMotion(5.0, 10, 50);
    Console.WriteLine(fm1.GetInfo());
    Console.WriteLine("Сила: " + fm1.Force + " Н");
    Console.WriteLine("Расстояние: " + fm1.CalculateDistance() + " м");
    Console.WriteLine("Работа: " + fm1.CalculateWork() + " Дж");

    Console.WriteLine("\nВведите скорость (м/с):");
    double speed = double.Parse(Console.ReadLine());
    Console.WriteLine("Введите время (мин):");
    int time = int.Parse(Console.ReadLine());
    Console.WriteLine("Введите силу (Н):");
    double force = double.Parse(Console.ReadLine());

    ForceMotion fm2 = new ForceMotion(speed, time, force);
    Console.WriteLine(fm2.GetInfo());
    Console.WriteLine("Сила: " + fm2.Force + " Н");
    Console.WriteLine("Расстояние: " + fm2.CalculateDistance() + " м");
    Console.WriteLine("Работа: " + fm2.CalculateWork() + " Дж");
}
catch (Exception e)
{
    Console.WriteLine(e.Message);
}

class Motion
{
    public double Speed;
    public int TimeMinutes;

    public Motion(double speed, int timeMinutes)
    {
        Speed = speed;
        TimeMinutes = timeMinutes;
    }

    public string GetInfo()
    {
        return "Скорость: " + Speed + " м/с, Время: " + TimeMinutes + " мин";
    }

    public double CalculateDistance()
    {
        return Speed * TimeMinutes * 60;
    }
}

class ForceMotion : Motion
{
    public double Force;

    public ForceMotion(double speed, int timeMinutes, double force) : base(speed, timeMinutes)
    {
        Force = force;
    }

    public double CalculateWork()
    {
        return Force * CalculateDistance();
    }
}