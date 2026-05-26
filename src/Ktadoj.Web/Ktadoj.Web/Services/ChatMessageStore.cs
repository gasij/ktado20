namespace Ktadoj.Web.Services;

public sealed class ChatMessageStore
{
    private readonly List<ChatEntry> _messages = [];
    private readonly object _lock = new();
    private const int MaxMessages = 200;

    public void Add(string user, string text, string time)
    {
        lock (_lock)
        {
            _messages.Add(new ChatEntry(user, text, time));
            if (_messages.Count > MaxMessages)
                _messages.RemoveAt(0);
        }
    }

    public IReadOnlyList<ChatEntry> GetAll()
    {
        lock (_lock)
            return _messages.ToList();
    }

    public void Clear()
    {
        lock (_lock)
            _messages.Clear();
    }

    public sealed record ChatEntry(string User, string Text, string Time);
}
