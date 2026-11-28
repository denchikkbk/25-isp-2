try
{
    Console.WriteLine($"Текущая дата: {DateTime.Now:dd.MM.yyyy}");
    Console.WriteLine($"Текущее время: {DateTime.Now:HH:mm:ss}");
    Console.WriteLine();

    Console.Write("Часы начала: ");
    int h = int.Parse(Console.ReadLine());
    Console.Write("Минуты начала: ");
    int m = int.Parse(Console.ReadLine());
    Console.Write("Секунды начала: ");
    int s = int.Parse(Console.ReadLine());
    Console.Write("Продолжительность в секундах: ");
    int duration = int.Parse(Console.ReadLine());

    DateTime start = new DateTime(2026, 11, 28, h, m, s);
    DateTime end = start.AddSeconds(duration);

    int totalMinutes = duration / 60;
    int ads = duration / 300;

    Console.WriteLine($"Время окончания: {end:HH:mm:ss}");
    Console.WriteLine($"Продолжительность в минутах: {totalMinutes}");
    Console.WriteLine($"Количество рекламных пауз: {ads}");
}
catch (Exception e)
{
    Console.WriteLine(e.Message);
}