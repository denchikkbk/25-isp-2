try
{
    List<(string Name, int Quantity, double Price, string Manufacturer, DateTime Date)> products = new List<(string, int, double, string, DateTime)>();

    products.Add(("Молоко", 50, 85.5, "Домик", new DateTime(2026, 10, 15)));
    products.Add(("Хлеб", 100, 45.0, "Каравай", new DateTime(2026, 11, 20)));
    products.Add(("Сыр", 30, 320.0, "Брест", new DateTime(2026, 9, 5)));
    products.Add(("Масло", 40, 180.0, "Домик", new DateTime(2026, 10, 28)));
    products.Add(("Кефир", 60, 72.0, "Простоквашино", new DateTime(2026, 11, 25)));

    double sum = 0;
    for (int i = 0; i < products.Count; i++)
    {
        var p = products[i];
        Console.WriteLine(p.Name + " " + p.Quantity + " шт. " + p.Price + " руб. " + p.Manufacturer + " " + p.Date.ToString("dd.MM.yyyy"));
        sum += p.Price;
    }

    double avg = sum / products.Count;
    Console.WriteLine("Средняя цена: " + avg);

    Console.WriteLine("Товары выше средней:");
    for (int i = 0; i < products.Count; i++)
    {
        var p = products[i];
        if (p.Price > avg)
            Console.WriteLine(p.Name + " " + p.Quantity + " шт. " + p.Price + " руб. " + p.Manufacturer + " " + p.Date.ToString("dd.MM.yyyy"));
    }
}
catch (Exception e)
{
    Console.WriteLine(e.Message);
}