namespace Software.Design.Patterns.Command;

// Defines the command contract
public abstract class CommandAbstract
{
    public abstract void Execute();
    public abstract void Undo();
}