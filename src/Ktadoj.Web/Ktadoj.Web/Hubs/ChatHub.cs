using Ktadoj.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace Ktadoj.Web.Hubs;

[Authorize]
public sealed class ChatHub(ChatMessageStore messageStore) : Hub
{
    public async Task SendMessage(string message)
    {
        if (string.IsNullOrWhiteSpace(message))
            return;

        var user = Context.User?.Identity?.Name ?? "Аноним";
        var time = DateTime.Now.ToString("HH:mm:ss");
        messageStore.Add(user, message.Trim(), time);
        await Clients.All.SendAsync("ReceiveMessage", user, message.Trim(), time);
    }

    public override async Task OnConnectedAsync()
    {
        var user = Context.User?.Identity?.Name ?? "Пользователь";
        var time = DateTime.Now.ToString("HH:mm:ss");

        foreach (var entry in messageStore.GetAll())
            await Clients.Caller.SendAsync("ReceiveMessage", entry.User, entry.Text, entry.Time);

        await Clients.Others.SendAsync("ReceiveMessage", "Система", $"{user} вошёл в чат", time);
        await base.OnConnectedAsync();
    }
}
