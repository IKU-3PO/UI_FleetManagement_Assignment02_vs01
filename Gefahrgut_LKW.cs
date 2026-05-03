namespace UI_FleetManagement_Assignment02_vs01;


{
    /// <summary>
    /// LKW für den Transport von Gefahrgut.
    /// </summary>
    public class GefahrgutLKW : LKW, IHazardousCargo
    {
        /// <summary>
        /// Gefahrgutklasse (z.B. ADR).
        /// </summary>
        public string HazardClass { get; private set; }

        /// <summary>
        /// Gibt an, ob Sicherheitsausrüstung vorhanden ist.
        /// </summary>
        public bool HasSafetyEquipment { get; private set; }

        /// <summary>
        /// Datum der letzten Sicherheitsinspektion.
        /// </summary>
        public DateTime LastSafetyInspection { get; private set; }

        /// <summary>
        /// Erstellt einen Gefahrgut-LKW mit Sicherheitsdaten.
        /// </summary>
        public GefahrgutLKW(
            string kennzeichen,
            string hersteller,
            string modell,
            int baujahr,
            IMotor motor,
            double maxLadegewicht,
            string hazardClass,
            bool hasSafetyEquipment,
            DateTime lastInspection)
            : base(kennzeichen, hersteller, modell, baujahr, motor, maxLadegewicht)
        {
            HazardClass = hazardClass;
            HasSafetyEquipment = hasSafetyEquipment;
            LastSafetyInspection = lastInspection;
        }

        /// <summary>
        /// Liefert eine Kurzbeschreibung des Gefahrgut-LKW.
        /// </summary>
        public override string GetFahrzeugInfo()
        {
            return $"Gefahrgut-LKW {Hersteller} {Modell}, Klasse {HazardClass}, Kennzeichen {Kennzeichen}";
        }
    }
}