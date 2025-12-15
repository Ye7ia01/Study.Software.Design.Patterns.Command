namespace Software.Design.Patterns.Command;

public class CommandGarageDoorDown : CommandAbstract
{
    // Holds an association to Receiver (to be able to execute receiver methods)
    private ReceiverGarage _receiverGarage;

    public CommandGarageDoorDown(ReceiverGarage receiverGarage)
    {
        _receiverGarage = receiverGarage;
    }
    
    // Execute calls Receiver.businessLogic()
    public override void Execute()
    {
        _receiverGarage.Down();
    }

    public override void Undo()
    {
        _receiverGarage.Up();
    }
}