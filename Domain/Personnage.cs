namespace Combat.Domain;

public abstract class Personnage
{
    public string Nom { get; set; }
    public int PvActuels { get; set; }
    public int PvMax { get; set; }
    public int Attaque { get; set; }
    public int Armure { get; set; }

    public bool EstVivant => PvActuels > 0;

    protected Personnage(string nom, int pvMax, int attaque, int armure = 0)
    {
        Nom = nom;
        PvMax = pvMax;
        PvActuels = pvMax;
        Attaque = attaque;
        Armure = armure;
    }

    public void SubirDegats(int degats)
    {
        int degatsEffectifs = Math.Max(0, degats - Armure);
        PvActuels = Math.Max(0, PvActuels - degatsEffectifs);
    }

    public void Soigner(int soin)
    {
        PvActuels = Math.Min(PvMax, PvActuels + soin);
    }
}
