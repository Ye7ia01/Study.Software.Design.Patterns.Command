namespace Software.Design.Patterns.Command;

public class CommandLightOff : CommandAbstract
{
    // Holds an association to Receiver (to be able to execute receiver methods)
    private ReceiverLight _receiverLight;

    public CommandLightOff(ReceiverLight receiverLight)
    {
        _receiverLight = receiverLight;
    }
    
    // Execute calls Receiver.businessLogic()
    public override void Execute()
    {
        _receiverLight.Off();
    }

    public override void Undo()
    {
        _receiverLight.On();
    }
}