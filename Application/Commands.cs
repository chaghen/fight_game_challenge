using Combat.Domain;

namespace Combat.Application;

public interface ICommand
{
    string Execute();
}

public class CommandeAction : ICommand
{
    private readonly ICombatAction _action;
    private readonly Heros _heros;
    private readonly List<Ennemi> _ennemis;

    public CommandeAction(ICombatAction action, Heros heros, List<Ennemi> ennemis)
    {
        _action = action;
        _heros = heros;
        _ennemis = ennemis;
    }

    public string Execute() => _action.Executer(_heros, _ennemis);
}

public class CommandeJournal : ICommand
{
    private readonly JournalCombat _journal;

    public CommandeJournal(JournalCombat journal)
    {
        _journal = journal;
    }

    public string Execute()
    {
        _journal.Afficher();
        return "";
    }
}
