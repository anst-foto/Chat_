using System;
using System.Threading;
using Chat_.Lib;
using Microsoft.AspNetCore.SignalR.Client;

Console.WriteLine("Username: ");
var user = Console.ReadLine();

var hubConnection = new HubConnectionBuilder()
    .WithUrl("http://localhost:5293/chat")
    .Build();

hubConnection.On<string, string>(Names.ReciveMessage, (user, message) => Console.WriteLine($"{user}: {message}"));

await hubConnection.StartAsync();

while (true)
{
    Console.Write("> ");
    var message = Console.ReadLine();
    await hubConnection.InvokeAsync(Names.SendMessage, user, message, CancellationToken.None);
    
    if (message == "exit") break;
}

await hubConnection.StopAsync();