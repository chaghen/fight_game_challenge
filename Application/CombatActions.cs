using Combat.Domain;

namespace Combat.Application;

public interface ICombatAction
{
    string Nom { get; }
    bool PeutExecuter(Heros heros);
    string Executer(Heros heros, List<Ennemi> ennemis);
}

public class AttaqueBasique : ICombatAction
{
    public string Nom => "Attaque de base";

    public bool PeutExecuter(Heros heros) => true;

    public string Executer(Heros heros, List<Ennemi> ennemis)
    {
        var cible = ennemis.First(e => e.EstVivant);
        cible.SubirDegats(heros.Attaque);
        string msg = $"{heros.Nom} attaque {cible.Nom} pour {heros.Attaque} dégâts.";
        if (!cible.EstVivant)
            msg += $" {cible.Nom} est vaincu !";
        return msg;
    }
}

public class FrappeLourde : ICombatAction
{
    public string Nom => "Frappe lourde";

    public bool PeutExecuter(Heros heros) => heros.PeutUtiliserCompetence;

    public string Executer(Heros heros, List<Ennemi> ennemis)
    {
        var cible = ennemis.First(e => e.EstVivant);
        int degats = (int)(heros.Attaque * 1.5);
        cible.SubirDegats(degats);
        heros.CooldownActuel = heros.CooldownMax;
        string msg = $"{heros.Nom} utilise Frappe lourde sur {cible.Nom} pour {degats} dégâts !";
        if (!cible.EstVivant)
            msg += $" {cible.Nom} est vaincu !";
        return msg;
    }
}

public class Eclair : ICombatAction
{
    public string Nom => "Éclair";

    public bool PeutExecuter(Heros heros) => heros.PeutUtiliserCompetence;

    public string Executer(Heros heros, List<Ennemi> ennemis)
    {
        var cible = ennemis.First(e => e.EstVivant);
        int degats = 30;
        // ignore 50% armure
        int degatsEffectifs = Math.Max(0, degats - (cible.Armure / 2));
        cible.PvActuels = Math.Max(0, cible.PvActuels - degatsEffectifs);
        heros.CooldownActuel = heros.CooldownMax;
        string msg = $"{heros.Nom} lance Éclair sur {cible.Nom} pour {degatsEffectifs} dégâts magiques !";
        if (!cible.EstVivant)
            msg += $" {cible.Nom} est vaincu !";
        return msg;
    }
}

public class CoupCritique : ICombatAction
{
    private static Random _rng = new Random();
    public string Nom => "Coup critique";

    public bool PeutExecuter(Heros heros) => heros.PeutUtiliserCompetence;

    public string Executer(Heros heros, List<Ennemi> ennemis)
    {
        var cible = ennemis.First(e => e.EstVivant);
        bool critique = _rng.NextDouble() < 0.30;
        int degats = critique ? heros.Attaque * 2 : heros.Attaque;
        cible.SubirDegats(degats);
        heros.CooldownActuel = heros.CooldownMax;
        string msg = critique
            ? $"CRITIQUE ! {heros.Nom} inflige {degats} dégâts à {cible.Nom} !"
            : $"{heros.Nom} utilise Coup critique sur {cible.Nom} pour {degats} dégâts.";
        if (!cible.EstVivant)
            msg += $" {cible.Nom} est vaincu !";
        return msg;
    }
}

public class ActionSoin : ICombatAction
{
    public string Nom => "Se soigner (+25 PV)";

    public bool PeutExecuter(Heros heros) => heros.SoinsRestants > 0;

    public string Executer(Heros heros, List<Ennemi> ennemis)
    {
        heros.Soigner(25);
        heros.SoinsRestants--;
        return $"{heros.Nom} se soigne de 25 PV. PV actuels : {heros.PvActuels}/{heros.PvMax}. Soins restants : {heros.SoinsRestants}";
    }
}
