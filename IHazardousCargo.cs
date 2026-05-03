namespace UI_FleetManagement_Assignment02_vs01;

{
    /// <summary>
    /// Schnittstelle für Gefahrgut-Fahrzeuge.
    /// </summary>
    public interface IHazardousCargo
    {
        /// <summary>Gefahrgutklasse (z.B. ADR-Klasse).</summary>
        string HazardClass { get; }

        /// <summary>Gibt an, ob Sicherheitsausrüstung vorhanden ist.</summary>
        bool HasSafetyEquipment { get; }

        /// <summary>Datum der letzten Sicherheitsinspektion.</summary>
        DateTime LastSafetyInspection { get; }
    }
}