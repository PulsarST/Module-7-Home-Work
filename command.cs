namespace module7hw;

public interface ICommand
{
    void Execute();
    void Undo();
}

public class Light
{
    public void On()
    {
        Console.WriteLine("Light is ON");
    }

    public void Off()
    {
        Console.WriteLine("Light is OFF");
    }
}

public class Door
{
    public void Open()
    {
        Console.WriteLine("open door");
    }

    public void Close()
    {
        Console.WriteLine("close door");
    }
}

public class Thermostat
{
    public void IncreaseTemp()
    {
        Console.WriteLine("increasing temperature");
    }

    public void DecreaseTemp()
    {
        Console.WriteLine("decreasing temperature");
    }
}

public class LightOnCommand(Light light) : ICommand
{
    public Light Light { get; set; } = light;

    public void Execute()
    {
        Light.On();
    }

    public void Undo()
    {
        Light.Off();
    }
}

public class LightOffCommand(Light light) : ICommand
{
    public Light Light { get; set; } = light;

    public void Execute()
    {
        Light.Off();
    }

    public void Undo()
    {
        Light.On();
    }
}

public class OpenDoorCommand(Door door) : ICommand
{
    public Door Door { get; set; } = door;

    public void Execute()
    {
        Door.Open();
    }

    public void Undo()
    {
        Door.Close();
    }
}

public class CloseDoorCommand(Door door) : ICommand
{
    public Door Door { get; set; } = door;

    public void Execute()
    {
        Door.Close();
    }

    public void Undo()
    {
        Door.Open();
    }
}

public class ThermostatInscreseTempCommand(Thermostat thermostat) : ICommand
{
    public Thermostat Ts { get; set; } = thermostat;

    public void Execute()
    {
        Ts.IncreaseTemp();
    }

    public void Undo()
    {
        Ts.DecreaseTemp();
    }
}

public class ThermostatDecreaseTempCommand(Thermostat thermostat) : ICommand
{
    public Thermostat Ts { get; set; } = thermostat;

    public void Execute()
    {
        Ts.DecreaseTemp();
    }

    public void Undo()
    {
        Ts.IncreaseTemp();
    }
}

public class RemoteControl
{
    public Stack<ICommand> History { get; private set; } = [];

    public void Execute(ICommand command)
    {
        command.Execute();
        History.Push(command);
    }

    public void Undo()
    {
        ICommand command = History.Pop();
        command.Undo();
    }
}
