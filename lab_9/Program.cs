try
{
    Motion motion1 = new Motion(5.0, 10);
    Console.WriteLine(motion1.GetInfo());
    Console.WriteLine("Расстояние: " + motion1.CalculateDistance() + " м");

    Console.WriteLine("\nВведите скорость (м/с):");
    double speed = double.Parse(Console.ReadLine());
    Console.WriteLine("Введите время (мин):");
    int time = int.Parse(Console.ReadLine());

    Motion motion2 = new Motion(speed, time);
    Console.WriteLine(motion2.GetInfo());
    Console.WriteLine("Расстояние: " + motion2.CalculateDistance() + " м");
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