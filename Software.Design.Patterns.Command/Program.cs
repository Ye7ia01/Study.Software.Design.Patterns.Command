// Command Pattern is all about encapsulating a command a.k.a "Request" or behavior in an object
// This pattern is all about delegating "object.doSomething()"
// This pattern is useful when you need to delegate the execution of commands to another object
// without having this object knowing any details about the implementation
// (for e.g a thread pool or a queue of tasks where all tasks are going to be executed by the scheduler but the scheduler 
// do not know execution details , scheduling tasks where you implement scheduling and call task.execute() whatever the task is
// , used in undo operations)
// i.e task.execute() without having implementation details
// The command pattern have 4 core components : 
// 1) Receiver : This is the class that contains the implementation details that the pattern is trying to decouple
// This contains the business logic
// 2) Command Interface / abstract Class : Defines the contract for all commands
// Usually with 2 methods : execute , undo
// 2) Command Concrete Class : this class have a composite association with the Receiver class and this class is the one
// calling receiver.doSomething() (the main intent of the pattern)
// 3) Invoker (this is where we used to stuck a little) 
// The Invoker usually has 2 main roles : 1) THe Invoker has composite association with Command It must have a
// setCommand() method to bind with Command. 2) It has an action method which eventually calls Command.execute()  
// The Invoker Class has composite association with the Command interface

// IMPORTANT : This is the object that calls the execution method in the Command which executes the method in Receiver (Think of it like a chain)
// 4) Client : The client usually defines the commands to be executed and use the Invoker to start the execution 


// Notice that each command is represented as Object (for e.g we did not specify "CommandLight" object with On and Off
// , because this will prevent us from the abstraction of "command.execute" , every command has to be a separate object) 


using Software.Design.Patterns.Command;

var remoteControl = new InvokerRemoteControl(5);


var livingRoomLight = new ReceiverLight("Living Room");
var garage = new ReceiverGarage("Kitchen");

var livingRoomLightOnCmd = new CommandLightOn(livingRoomLight);
var livingRoomLightOffCmd = new CommandLightOff(livingRoomLight);

var garageUpCmd = new CommandGarageDoorUp(garage);
var garageDownCmd = new CommandGarageDoorDown(garage);

remoteControl.SetCommand(0, livingRoomLightOnCmd, livingRoomLightOffCmd);
remoteControl.SetCommand(1, garageUpCmd, garageDownCmd);

// --- Test Execution ---

Console.WriteLine("--- Pushing Button 0 (ON) ---");
remoteControl.PressOnButton(0); // Turns Living Room Light ON

Console.WriteLine("\n--- Pushing Button 1 (ON) ---");
remoteControl.PressOnButton(1); // Opens Kitchen Garage Door

Console.WriteLine("\n--- Pushing UNDO ---");
remoteControl.Undo(); // Closes Kitchen Garage Door (undoes the last action)

Console.WriteLine("\n--- Pushing Button 0 (OFF) ---");
remoteControl.PressOffButton(0); // Turns Living Room Light OFF

Console.WriteLine("\n--- Pushing UNDO ---");
remoteControl.Undo(); // Turns Living Room Light ON (undoes the last action)
