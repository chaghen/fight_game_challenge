using Combat.Application;
using Combat.Domain;
using Combat.Infrastructure;

var ui = new ConsoleUI();

Console.WriteLine("=== Jeu de combat tour par tour ===\n");

string nom = ui.DemanderNom();
if (string.IsNullOrWhiteSpace(nom)) nom = "Héros";

ClasseHeros classe = ui.DemanderClasse();

var heros = HeroFactory.Creer(nom, classe);
var journal = new JournalCombat();
var bus = new CombatEventBus();
bus.Abonner(journal);

var ctx = new CombatContext(heros, bus);
ctx.Ennemis = EnnemiFactory.CreerVague(1);

var tourEnnemi = new TourEnnemiState();
var entreVagues = new EntreVaguesState();

while (ctx.Etat != EtatCombat.Victoire && ctx.Etat != EtatCombat.Defaite)
{
    if (ctx.Etat == EtatCombat.TourJoueur)
    {
        // décrémenter cooldown
        if (ctx.Heros.CooldownActuel > 0)
            ctx.Heros.CooldownActuel--;

        ui.AfficherEtat(ctx);
        ui.AfficherMenu(ctx.Heros);

        int choix = ui.LireChoix();

        ICombatAction? action = null;
        ICommand? commande = null;

        switch (choix)
        {
            case 1:
                action = new AttaqueBasique();
                break;
            case 2:
                action = ctx.Heros.Classe switch
                {
                    ClasseHeros.Guerrier => new FrappeLourde(),
                    ClasseHeros.Mage => new Eclair(),
                    ClasseHeros.Voleur => new CoupCritique(),
                    _ => new AttaqueBasique()
                };
                if (!action.PeutExecuter(ctx.Heros))
                {
                    ui.AfficherMessage($"{action.Nom} n'est pas disponible (cooldown : {ctx.Heros.CooldownActuel} tour(s)).");
                    ui.Pause();
                    // on re-décrémente car on va re-boucler
                    ctx.Heros.CooldownActuel = Math.Min(ctx.Heros.CooldownActuel + 1, ctx.Heros.CooldownMax);
                    continue;
                }
                break;
            case 3:
                action = new ActionSoin();
                if (!action.PeutExecuter(ctx.Heros))
                {
                    ui.AfficherMessage("Vous n'avez plus de soins disponibles !");
                    ui.Pause();
                    ctx.Heros.CooldownActuel = Math.Min(ctx.Heros.CooldownActuel + 1, ctx.Heros.CooldownMax);
                    continue;
                }
                break;
            case 4:
                commande = new CommandeJournal(journal);
                commande.Execute();
                ui.Pause();
                ctx.Heros.CooldownActuel = Math.Min(ctx.Heros.CooldownActuel + 1, ctx.Heros.CooldownMax);
                continue;
            default:
                ui.AfficherMessage("Choix invalide, entrez un nombre entre 1 et 4.");
                ui.Pause();
                ctx.Heros.CooldownActuel = Math.Min(ctx.Heros.CooldownActuel + 1, ctx.Heros.CooldownMax);
                continue;
        }

        // exécuter via Command
        commande = new CommandeAction(action, ctx.Heros, ctx.Ennemis.Where(e => e.EstVivant).ToList());
        string resultat = commande.Execute();
        bus.Publier(resultat);
        ui.AfficherMessage(resultat);
        ui.Pause();

        if (ctx.TousEnnemisVaincus)
            ctx.Etat = EtatCombat.EntreVagues;
        else
            ctx.Etat = EtatCombat.TourEnnemi;
    }
    else if (ctx.Etat == EtatCombat.TourEnnemi)
    {
        ctx.Etat = tourEnnemi.Executer(ctx);

        // afficher ce que les ennemis ont fait
        ui.AfficherEtat(ctx);
        Console.WriteLine($"  >> PV restants : {ctx.Heros.PvActuels}/{ctx.Heros.PvMax}");
        ui.Pause();
    }
    else if (ctx.Etat == EtatCombat.EntreVagues)
    {
        ctx.Etat = entreVagues.Executer(ctx);
        Console.WriteLine($"\n  >> {journal.Entrees.Last()}");
        ui.Pause();
    }
}

Console.WriteLine();
if (ctx.Etat == EtatCombat.Victoire)
{
    Console.WriteLine("╔══════════════════════════════════════╗");
    Console.WriteLine("║      VICTOIRE ! Bien joué !          ║");
    Console.WriteLine("╚══════════════════════════════════════╝");
}
else
{
    Console.WriteLine("╔══════════════════════════════════════╗");
    Console.WriteLine("║      DÉFAITE... Game over.           ║");
    Console.WriteLine("╚══════════════════════════════════════╝");
}

Console.WriteLine("\nAppuyez sur Entrée pour quitter.");
Console.ReadLine();
