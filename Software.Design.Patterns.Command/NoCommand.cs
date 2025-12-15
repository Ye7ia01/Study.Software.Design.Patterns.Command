namespace Software.Design.Patterns.Command;

public class NoCommand : CommandAbstract
{
    public override void Execute()
    {
    }

    public override void Undo()
    {
    }
}