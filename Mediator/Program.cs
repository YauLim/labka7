public interface IMediator
{
    void SendGroupMessage(string group, string message, Colleague sender);
    void SendPrivateMessage(string recipientName, string message, Colleague sender);
    void RegisterColleague(Colleague colleague, string group);
    void UnregisterColleague(Colleague colleague, string group);
}

public abstract class Colleague
{
    protected IMediator mediator;
    public string Name { get; }

    public Colleague(string name)
    {
        Name = name;
    }

    public void JoinChat(IMediator newMediator) => mediator = newMediator;
    public abstract void ReceiveMessage(string message);
}

public class User : Colleague
{
    public User(string name) : base(name) { }

    public void SendToGroup(string group, string message)
    {
        if (mediator == null)
        {
            Console.WriteLine($"[Ошибка]: {Name} не состоит ни в одном чате.");
            return;
        }
        Console.WriteLine($"> {Name} отправляет в группу '{group}': {message}");
        mediator.SendGroupMessage(group, message, this);
    }

    public void SendPrivate(string recipientName, string message)
    {
        if (mediator == null)
        {
            Console.WriteLine($"[Ошибка]: {Name} не состоит ни в одном чате.");
            return;
        }
        Console.WriteLine($"> {Name} отправляет лично для {recipientName}: {message}");
        mediator.SendPrivateMessage(recipientName, message, this);
    }

    public override void ReceiveMessage(string message)
    {
        Console.WriteLine($"[{Name}'s Console]: {message}");
    }
}

public class ChatMediator : IMediator
{
    private readonly Dictionary<string, List<Colleague>> _groups = new Dictionary<string, List<Colleague>>();
    private readonly List<string> _messageLog = new List<string>();

    public void RegisterColleague(Colleague colleague, string group)
    {
        if (!_groups.ContainsKey(group))
        {
            _groups[group] = new List<Colleague>();
        }
        if (!_groups[group].Contains(colleague))
        {
            _groups[group].Add(colleague);
            colleague.JoinChat(this);
            Console.WriteLine($"[System]: {colleague.Name} присоединился к группе '{group}'.");
        }
    }
    
    public void UnregisterColleague(Colleague colleague, string group)
    {
        if (_groups.ContainsKey(group) && _groups[group].Contains(colleague))
        {
            _groups[group].Remove(colleague);
            Console.WriteLine($"[System]: {colleague.Name} покинул группу '{group}'.");
        }
    }

    private void LogMessage(string log)
    {
        _messageLog.Add(log);
    }

    public void PrintLog()
    {
        Console.WriteLine("\n--- История сообщений ---");
        _messageLog.ForEach(Console.WriteLine);
        Console.WriteLine("--- Конец истории ---");
    }

    public void SendGroupMessage(string group, string message, Colleague sender)
    {
        if (!_groups.ContainsKey(group) || !_groups[group].Contains(sender))
        {
            sender.ReceiveMessage($"[Ошибка]: Вы не состоите в группе '{group}'.");
            return;
        }

        string formattedMessage = $"[{group}] {sender.Name}: {message}";
        LogMessage(formattedMessage);

        foreach (var colleague in _groups[group].Where(c => c != sender))
        {
            colleague.ReceiveMessage(formattedMessage);
        }
    }

    public void SendPrivateMessage(string recipientName, string message, Colleague sender)
    {
        var allUsers = _groups.Values.SelectMany(u => u).Distinct();
        var recipient = allUsers.FirstOrDefault(u => u.Name == recipientName);

        if (recipient != null)
        {
            string formattedMessage = $"[Private from {sender.Name}]: {message}";
            LogMessage($"(Private) {sender.Name} to {recipient.Name}: {message}");
            recipient.ReceiveMessage(formattedMessage);
        }
        else
        {
            sender.ReceiveMessage($"[Ошибка]: Пользователь '{recipientName}' не найден.");
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        ChatMediator chat = new ChatMediator();

        User user1 = new User("user1");
        User user2 = new User("user2");
        User user3 = new User("user3");
        User user4 = new User("user4");

        chat.RegisterColleague(user1, "Общий");
        chat.RegisterColleague(user2, "Общий");
        chat.RegisterColleague(user3, "Разработка");
        
        Console.WriteLine("\n--- Общение в группах ---");
        user1.SendToGroup("Общий", "Привет всем!");
        user3.SendToGroup("Разработка", "Начинаем работу.");
        
        Console.WriteLine("\n--- Приватные сообщения ---");
        user1.SendPrivate("user2", "Можешь посмотреть мой код?");
        
        Console.WriteLine("\n--- Тестирование ошибок ---");
        user4.SendToGroup("Общий", "Меня кто-нибудь слышит?");
        user1.SendToGroup("Разработка", "Я могу помочь?");
        
        Console.WriteLine("\n--- Отключение от чата ---");
        chat.UnregisterColleague(user2, "Общий");

        chat.PrintLog();
    }
}