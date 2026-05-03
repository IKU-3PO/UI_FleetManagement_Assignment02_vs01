namespace UI_FleetManagement_Assignment02_vs01;


{
    public static class FahrzeugFactory
    {
        public static Fahrzeug CreateFahrzeug(string typ)
        {
            switch (typ)
            {
                case "PKW":
                    return new PKW("S-FA 0001", "VW", "Golf", 2020,
                        new BenzinMotor(110, 7.5), 5);

                case "LKW":
                    return new LKW("S-FA 0002", "MAN", "TGX", 2019,
                        new DieselMotor(360, 25), 40);

                case "ELEKTRO":
                    return new Elektrofahrzeug("S-FA 0004", "Tesla", "Model 3", 2022,
                        new ElektroMotor(150, 16.0, 75), 75);

                default:
                    throw new ArgumentException("Unbekannter Fahrzeugtyp");
            }
        }
    }
}