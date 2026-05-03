

namespace UI_FleetManagement_Assignment02_vs01;

public interface IFahrzeugFactory
{
    Fahrzeug Create(string typ);
    Fahrzeug CreateRandom();
}