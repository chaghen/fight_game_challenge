namespace Combat.Domain;

public class Ennemi : Personnage
{
    public bool EstBoss { get; }

    public Ennemi(string nom, int pvMax, int attaque, int armure = 0, bool estBoss = false)
        : base(nom, pvMax, attaque, armure)
    {
        EstBoss = estBoss;
    }
}
