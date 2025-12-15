namespace Software.Design.Patterns.Command;

public class CommandLightOn : CommandAbstract
{
    // Holds an association to Receiver (to be able to execute receiver methods)
    private ReceiverLight _receiverLight;

    public CommandLightOn(ReceiverLight receiverLight)
    {
        _receiverLight = receiverLight;
    }
    
    // Execute calls Receiver.businessLogic()
    public override void Execute()
    {
        _receiverLight.On();
    }

    public override void Undo()
    {
        _receiverLight.Off();
    }
}