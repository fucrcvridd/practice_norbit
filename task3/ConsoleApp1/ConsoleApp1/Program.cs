class Product
{
    private decimal _price;

    public string Name { get; set; }
    public string Proizvoditel { get; set; }
    public DateTime Dp { get; set; }

    public decimal Price
    {
        get => _price;
        set => _price = value >= 0 ? value : throw new ArgumentException("Cena ne mozhet byt otricatelnoi");
    }

    private int _sg;

    public int sg
    {
        get => _sg;
        set => _sg = value > 0 ? value : throw new ArgumentException("Srok godnosti dolzhen byt bolshe nulya");
    }


    public Product(string name, string proizvoditel, decimal price, int srokGodnosti, DateTime dp)
    {
        Name = name;
        Proizvoditel = proizvoditel;
        Price = price;
        sg = srokGodnosti;
        Dp = dp;
    }


    public override string ToString()
    {
        DateTime expirationDate = Dp.AddDays(sg);
        return $"Tovar: {Name} | Proizvoditel: {Proizvoditel} | Cena: {Price:F2} | Data proizvodstva: {Dp:dd.MM.yyyy} | Srok godnosti: {sg} dn. (do {expirationDate:dd.MM.yyyy})";
    }
}

class Program
{
    static void Main()
    {
        Console.Write("naimenovanie: ");
        string name = Console.ReadLine() ?? "";

        Console.Write("proizvoditel: ");
        string proizvoditel = Console.ReadLine() ?? "";

        Console.Write("cena: ");
        decimal price = decimal.Parse(Console.ReadLine() ?? "0");

        Console.Write("srok godnosti (v dnyah): ");
        int sg = int.Parse(Console.ReadLine() ?? "1");

        Console.Write("data proizvodstva (naprimer 15.12.2026): ");
        DateTime dp = DateTime.Parse(Console.ReadLine() ?? DateTime.Today.ToString());

        var product = new Product(name, proizvoditel, price, sg, dp);

        Console.WriteLine();
        Console.WriteLine("Rezultat:");
        Console.WriteLine(product);
    }
}

//Moloko, Prostokvashino,89,50,66,18.12.2026