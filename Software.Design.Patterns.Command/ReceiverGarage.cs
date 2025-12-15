namespace Software.Design.Patterns.Command;

// Receiver : Holds the business logic and implementation details
public class ReceiverGarage
{
    private string _location;

    public ReceiverGarage(string location)
    {
        _location = location;
    }

    public void Up()
    {
        Console.WriteLine("Garage Door Up in " + _location);
    }
    
    public void Down()
    {
        Console.WriteLine("Garage Door Down in " + _location);
    }
}