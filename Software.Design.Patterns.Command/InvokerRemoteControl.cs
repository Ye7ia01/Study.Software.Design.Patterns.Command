namespace Software.Design.Patterns.Command;

public class InvokerRemoteControl
{
    private List<CommandAbstract> _onCommands;
    private List<CommandAbstract> _offCommands;
    private CommandAbstract _lastCommand;

    public InvokerRemoteControl(int numSlots)
    {
        _onCommands = new List<CommandAbstract>();
        _offCommands = new List<CommandAbstract>();
        _lastCommand = new NoCommand();
        
        for (int i = 0; i < numSlots; i++)
        {
            // Initialize with no command
            _onCommands.Add(new NoCommand());
            _offCommands.Add(new NoCommand());
        }
    }

    // This the process of "Mapping" called by clients as a configuration 
    public void SetCommand(int slotNum, CommandAbstract onCommand, CommandAbstract offCommand)
    {
        _onCommands[slotNum] = onCommand;
        _offCommands[slotNum] = offCommand;
    }

    public void PressOnButton(int slotNum)
    {
        _onCommands[slotNum].Execute();
        _lastCommand = _onCommands[slotNum];
    }

    public void PressOffButton(int slotNum)
    {
        _offCommands[slotNum].Execute();
        _lastCommand = _offCommands[slotNum];
    }

    public void Undo()
    {
        _lastCommand.Undo();
    }
}