using module7hw;

Console.WriteLine("command: ");
var light = new Light();
var door = new Door();
var thermostat = new Thermostat();

var remote = new RemoteControl();
Console.WriteLine("=== Умный дом: Выполнение команд ===");
remote.Execute(new LightOnCommand(light));
remote.Execute(new OpenDoorCommand(door));
remote.Execute(new ThermostatInscreseTempCommand(thermostat));
remote.Execute(new ThermostatInscreseTempCommand(thermostat));
remote.Execute(new LightOffCommand(light));


Console.WriteLine("\n=== Умный дом: Отмена действий (Undo) ===");
remote.Undo();
remote.Undo();
remote.Undo();

Console.WriteLine("template: ");
Beverage beverage = new Tea();
beverage.Prepare();

beverage = new Coffee();
beverage.Prepare();

beverage = new HotChoco();
beverage.Prepare();

Console.WriteLine("mediator");
IMediator mediator = new ChatRoom();

IUser alice = new User(mediator, "Алиса");
IUser bob = new User(mediator, "Боб");
IUser charlie = new User(mediator, "Чарли");

mediator.AddUserToChannel("general", alice);
mediator.AddUserToChannel("general", bob);
mediator.AddUserToChannel("general", charlie);

Console.WriteLine("--- Сообщение в общий канал ---");
bob.Send("Всем привет!", "general");
