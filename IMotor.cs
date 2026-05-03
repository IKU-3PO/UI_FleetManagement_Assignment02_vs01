namespace UI_FleetManagement_Assignment02_vs01;

{
    /// <summary>
    /// Schnittstelle für Motoren aller Fahrzeugtypen.
    /// </summary>
    public interface IMotor
    {
        /// <summary>Motor-Typ (Diesel, Benzin, Elektro).</summary>
        string Typ { get; }

        /// <summary>Leistung in kW.</summary>
        double LeistungKW { get; }

        /// <summary>Verbrauch pro 100 km (Liter oder kWh).</summary>
        double VerbrauchPro100Km { get; }

        /// <summary>Zustand des Motors.</summary>
        MotorZustand Zustand { get; }

        /// <summary>Motor starten.</summary>
        void Starte();

        /// <summary>Motor stoppen.</summary>
        void Stoppe();

        /// <summary>Motor für eine bestimmte Zeit fahren (Betriebsstunden erhöhen).</summary>
        /// <param name="stunden">Fahrdauer in Stunden</param>
        void Fahren(double stunden);

        /// <summary>Motor warten (Zustand zurücksetzen).</summary>
        void Warten();
    }
}