using System.Threading.Tasks;
using Chat_.Lib;
using Microsoft.AspNetCore.SignalR;

namespace Chat.Server;

public class Chat : Hub
{
    public async Task SendMessage(string user, string message)
    {
        await Clients.Others.SendAsync(Names.ReciveMessage, user, message);
    }
}