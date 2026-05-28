namespace Combat.Domain;

public enum ClasseHeros { Guerrier, Mage, Voleur }

public class Heros : Personnage
{
    public ClasseHeros Classe { get; }
    public string NomCompetence { get; }
    public int CooldownActuel { get; set; }
    public int CooldownMax { get; }
    public int SoinsRestants { get; set; }

    public bool PeutUtiliserCompetence => CooldownActuel == 0;

    public Heros(string nom, ClasseHeros classe, int pvMax, int attaque, string nomCompetence, int cooldownMax)
        : base(nom, pvMax, attaque)
    {
        Classe = classe;
        NomCompetence = nomCompetence;
        CooldownMax = cooldownMax;
        CooldownActuel = 0;
        SoinsRestants = 2;
    }
}
