namespace UI_FleetManagement_Assignment02_vs01


{
    /// <summary>
    /// Repräsentiert die Ladung eines Fahrzeugs.
    /// </summary>
    public class Ladung
    {
        /// <summary>
        /// Aktuelles Gewicht der Ladung in Tonnen.
        /// </summary>
        public double GewichtTonnen { get; private set; }

        /// <summary>
        /// Maximales zulässiges Gewicht in Tonnen.
        /// </summary>
        public double MaxGewichtTonnen { get; private set; }

        /// <summary>
        /// Volumen der Ladung in m³ (optional).
        /// </summary>
        public double Volumen { get; private set; }

        /// <summary>
        /// Typ der Ladung (z.B. Stückgut, Kühlware, Gefahrgut).
        /// </summary>
        public string Typ { get; private set; }

        /// <summary>
        /// Erzeugt eine neue, leere Ladung.
        /// </summary>
        /// <param name="maxGewichtTonnen">Maximales Gewicht in Tonnen</param>
        /// <param name="volumen">Volumen in m³ (optional)</param>
        public Ladung(double maxGewichtTonnen = 100, double volumen = 0)
        {
            MaxGewichtTonnen = maxGewichtTonnen;
            Volumen = volumen;
            GewichtTonnen = 0;
            Typ = "";
        }

        /// <summary>
        /// Belädt das Fahrzeug mit einer bestimmten Menge Ladung.
        /// </summary>
        /// <param name="gewicht">Gewicht in Tonnen</param>
        /// <param name="typ">Typ der Ladung</param>
        /// <exception cref="InvalidOperationException">Wenn das maximale Ladegewicht überschritten wird.</exception>
        public void Beladen(double gewicht, string typ)
        {
            if (gewicht < 0) throw new ArgumentException("Gewicht muss positiv sein");
            if (GewichtTonnen + gewicht > MaxGewichtTonnen)
                throw new InvalidOperationException("Maximale Ladegewicht überschritten!");

            GewichtTonnen += gewicht;
            Typ = typ;
        }

        /// <summary>
        /// Entlädt die komplette Ladung.
        /// </summary>
        public void Entladen()
        {
            GewichtTonnen = 0;
            Typ = "";
        }
    }
}
