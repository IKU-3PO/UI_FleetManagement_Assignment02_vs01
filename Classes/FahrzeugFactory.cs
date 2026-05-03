namespace UI_FleetManagement_Assignment02_vs01;

public class FahrzeugFactory : IFahrzeugFactory
{
    private Random _random = new Random();

    public Fahrzeug Create(string typ)
    {
        return typ switch
        {
            "PKW" => new PKW(
                "W-AB 1234",
                "VW",
                "Golf",
                2022,
                new BenzinMotor(110, 6.5),
                   5
            ),

            "LKW" => new LKW(
                "W-CD 5678",
                "MAN",
                "TGX",
                2021,
                new DieselMotor(400, 25),
                30
            ),

            "ELEKTRO" => new Elektrofahrzeug(
                "W-EF 9999",
                "Tesla",
                "Model 3",
                2023,
                new ElektroMotor(150, 0),
                75
            ),

            "KUEHL" => new KuehlLKW(
                "W-GH 2222",
                "Mercedes",
                "Actros",
                2020,
                new DieselMotor(320, 27),
                25
            ),

            "GEFAHRGUT" => new GefahrgutLKW(
                "W-IJ 3333",
                "Scania",
                "R500",
                2019,
                new DieselMotor(450, 30),
                35,
                "Klasse A",
                true,
                DateTime.Now
            ),

            _ => throw new ArgumentException("Unbekannter Fahrzeugtyp")
        };
    }

    public Fahrzeug CreateRandom()
    {
        var typen = new[] { "PKW", "LKW", "ELEKTRO", "KUEHL", "GEFAHRGUT" };
        return Create(typen[_random.Next(typen.Length)]);
    }
}