namespace Software.Design.Patterns.Command;

public class CommandGarageDoorUp : CommandAbstract
{
    // Holds an association to Receiver (to be able to execute receiver methods)
    private ReceiverGarage _receiverGarage;

    public CommandGarageDoorUp(ReceiverGarage receiverGarage)
    {
        _receiverGarage = receiverGarage;
    }
    
    // Execute calls Receiver.businessLogic()
    public override void Execute()
    {
        _receiverGarage.Up();
    }

    public override void Undo()
    {
        _receiverGarage.Down();
    }
}