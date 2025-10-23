public interface ICommand
{
    void Execute();
    void Undo();
}

public class CommandLogger
{
    private static readonly List<string> history = new List<string>();

    public static void Log(string commandName)
    {
        string logEntry = $"{DateTime.Now:T} - Выполнена команда: {commandName}";
        history.Add(logEntry);
        Console.WriteLine($"[LOG]: {logEntry}");
    }
}

public class NoCommand : ICommand
{
    public void Execute() { }
    public void Undo() { }
}

public class Light
{
    private readonly string _location;
    public Light(string location) => _location = location;
    public void On() => Console.WriteLine($"Свет в '{_location}' включен.");
    public void Off() => Console.WriteLine($"Свет в '{_location}' выключен.");
}

public class Television
{
    public void On() => Console.WriteLine("Телевизор включен.");
    public void Off() => Console.WriteLine("Телевизор выключен.");
}

public class AirConditioner
{
    private string _mode = "Normal";
    public void On() => Console.WriteLine("Кондиционер включен.");
    public void Off() => Console.WriteLine("Кондиционер выключен.");
    public void SetEnergySavingMode()
    {
        _mode = "Energy Saving";
        Console.WriteLine($"Кондиционер переключен в режим '{_mode}'.");
    }
    public void SetNormalMode()
    {
        _mode = "Normal";
        Console.WriteLine($"Кондиционер переключен в режим '{_mode}'.");
    }
}

public class LightOnCommand : ICommand
{
    private readonly Light _light;
    public LightOnCommand(Light light) => _light = light;
    public void Execute() => _light.On();
    public void Undo() => _light.Off();
}

public class LightOffCommand : ICommand
{
    private readonly Light _light;
    public LightOffCommand(Light light) => _light = light;
    public void Execute() => _light.Off();
    public void Undo() => _light.On();
}

public class TelevisionOnCommand : ICommand
{
    private readonly Television _tv;
    public TelevisionOnCommand(Television tv) => _tv = tv;
    public void Execute() => _tv.On();
    public void Undo() => _tv.Off();
}

public class TelevisionOffCommand : ICommand
{
    private readonly Television _tv;
    public TelevisionOffCommand(Television tv) => _tv = tv;
    public void Execute() => _tv.Off();
    public void Undo() => _tv.On();
}

public class ACOnCommand : ICommand
{
    private readonly AirConditioner _ac;
    public ACOnCommand(AirConditioner ac) => _ac = ac;
    public void Execute() => _ac.On();
    public void Undo() => _ac.Off();
}

public class ACOffCommand : ICommand
{
    private readonly AirConditioner _ac;
    public ACOffCommand(AirConditioner ac) => _ac = ac;
    public void Execute() => _ac.Off();
    public void Undo() => _ac.On();
}

public class ACSetEnergySavingModeCommand : ICommand
{
    private readonly AirConditioner _ac;
    public ACSetEnergySavingModeCommand(AirConditioner ac) => _ac = ac;
    public void Execute() => _ac.SetEnergySavingMode();
    public void Undo() => _ac.SetNormalMode();
}

public class MacroCommand : ICommand
{
    private readonly ICommand[] _commands;
    public MacroCommand(ICommand[] commands) => _commands = commands;
    public void Execute()
    {
        foreach (var command in _commands)
        {
            command.Execute();
        }
    }
    public void Undo()
    {
        foreach (var command in _commands.Reverse())
        {
            command.Undo();
        }
    }
}

public class RemoteControl
{
    private readonly ICommand[] _onCommands;
    private readonly ICommand[] _offCommands;
    private ICommand _undoCommand;

    public RemoteControl(int slotCount = 7)
    {
        _onCommands = new ICommand[slotCount];
        _offCommands = new ICommand[slotCount];
        ICommand noCommand = new NoCommand();
        for (int i = 0; i < slotCount; i++)
        {
            _onCommands[i] = noCommand;
            _offCommands[i] = noCommand;
        }
        _undoCommand = noCommand;
    }

    public void SetCommand(int slot, ICommand onCommand, ICommand offCommand)
    {
        _onCommands[slot] = onCommand;
        _offCommands[slot] = offCommand;
    }

    private void Execute(ICommand command)
    {
        if (command is NoCommand)
        {
            Console.WriteLine("[Ошибка]: Команда не назначена на эту кнопку.");
            return;
        }
        command.Execute();
        _undoCommand = command;
        CommandLogger.Log(command.GetType().Name);
    }

    public void PressOnButton(int slot)
    {
        Console.WriteLine($"--- Нажата кнопка [ON] для слота {slot} ---");
        Execute(_onCommands[slot]);
    }

    public void PressOffButton(int slot)
    {
        Console.WriteLine($"--- Нажата кнопка [OFF] для слота {slot} ---");
        Execute(_offCommands[slot]);
    }

    public void PressUndoButton()
    {
        Console.WriteLine("--- Нажата кнопка [UNDO] ---");
        _undoCommand.Undo();
        CommandLogger.Log($"Undo for {_undoCommand.GetType().Name}");
        _undoCommand = new NoCommand();
    }
}

public class Program
{
    static void Main(string[] args)
    {
        RemoteControl remote = new RemoteControl();

        Light livingRoomLight = new Light("Гостиная");
        Television tv = new Television();
        AirConditioner ac = new AirConditioner();

        remote.SetCommand(0, new LightOnCommand(livingRoomLight), new LightOffCommand(livingRoomLight));
        remote.SetCommand(1, new TelevisionOnCommand(tv), new TelevisionOffCommand(tv));
        remote.SetCommand(2, new ACOnCommand(ac), new ACOffCommand(ac));
        remote.SetCommand(3, new ACSetEnergySavingModeCommand(ac), new NoCommand());

        Console.WriteLine("--- Тестирование света ---");
        remote.PressOnButton(0);
        remote.PressUndoButton();

        Console.WriteLine("\n--- Тестирование телевизора ---");
        remote.PressOnButton(1);
        remote.PressOffButton(1);
        
        Console.WriteLine("\n--- Тестирование кондиционера и режимов ---");
        remote.PressOnButton(2);
        remote.PressOnButton(3);
        remote.PressUndoButton();
        
        Console.WriteLine("\n--- Тестирование макрокоманды 'Включить всё' ---");
        ICommand[] allOn = { new LightOnCommand(livingRoomLight), new TelevisionOnCommand(tv), new ACOnCommand(ac) };
        ICommand[] allOff = { new LightOffCommand(livingRoomLight), new TelevisionOffCommand(tv), new ACOffCommand(ac) };
        MacroCommand allOnMacro = new MacroCommand(allOn);
        MacroCommand allOffMacro = new MacroCommand(allOff);
        
        remote.SetCommand(5, allOnMacro, allOffMacro);
        remote.PressOnButton(5);
        Console.WriteLine("\n--- Отмена макрокоманды ---");
        remote.PressUndoButton();

        Console.WriteLine("\n--- Тестирование пустой кнопки ---");
        remote.PressOnButton(6);
    }
}