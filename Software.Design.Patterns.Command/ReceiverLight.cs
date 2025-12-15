namespace Software.Design.Patterns.Command;

// Receiver : Holds the business logic and implementation details
public class ReceiverLight
{
    private string _location;

    public ReceiverLight(string location)
    {
        _location = location;
    }

    public void On()
    {
        Console.WriteLine("Lights On in " + _location);
    }
    
    public void Off()
    {
        Console.WriteLine("Lights Off in " + _location);
    }
}