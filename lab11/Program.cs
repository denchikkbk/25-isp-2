try
{
    Sportsman s1 = new Sportsman("Иванов", 10, 25);
    Console.WriteLine(s1.GetInfo());
    Console.WriteLine("Q = " + s1.CalculateQ().ToString("F3"));

    Sportsman2 s2 = new Sportsman2("Петров", 8, 15, true);
    Console.WriteLine(s2.GetInfo());
    Console.WriteLine("Q = " + s2.CalculateQ().ToString("F3"));
    Console.WriteLine("Qp = " + s2.CalculateQp().ToString("F3"));

    Sportsman2 s3 = new Sportsman2("Сидоров", 6, 20, false);
    Console.WriteLine(s3.GetInfo());
    Console.WriteLine("Q = " + s3.CalculateQ().ToString("F3"));
    Console.WriteLine("Qp = " + s3.CalculateQp().ToString("F3"));

    Console.WriteLine("\nВведите фамилию:");
    string name = Console.ReadLine();
    Console.WriteLine("Число соревнований:");
    int comps = int.Parse(Console.ReadLine());
    Console.WriteLine("Сумма мест:");
    int sum = int.Parse(Console.ReadLine());
    Console.WriteLine("Занимал 1 место? (да/нет):");
    bool first = Console.ReadLine().ToLower() == "да";

    Sportsman2 s4 = new Sportsman2(name, comps, sum, first);
    Console.WriteLine(s4.GetInfo());
    Console.WriteLine("Q = " + s4.CalculateQ().ToString("F3"));
    Console.WriteLine("Qp = " + s4.CalculateQp().ToString("F3"));
}
catch (Exception e)
{
    Console.WriteLine(e.Message);
}

class Sportsman
{
    public string Surname;
    public int Competitions;
    public int SumPlaces;

    public Sportsman(string surname, int competitions, int sumPlaces)
    {
        Surname = surname;
        Competitions = competitions;
        SumPlaces = sumPlaces;
    }

    public string GetInfo()
    {
        return "Спортсмен: " + Surname + ", Соревнований: " + Competitions + ", Сумма мест: " + SumPlaces;
    }

    public double CalculateQ()
    {
        if (SumPlaces == 0) return 0;
        return (double)Competitions / SumPlaces;
    }
}

class Sportsman2 : Sportsman
{
    public bool FirstPlace;

    public Sportsman2(string surname, int competitions, int sumPlaces, bool firstPlace)
        : base(surname, competitions, sumPlaces)
    {
        FirstPlace = firstPlace;
    }

    public double CalculateQp()
    {
        if (FirstPlace)
            return 1.5 * CalculateQ();
        else
            return CalculateQ();
    }
}