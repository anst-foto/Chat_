using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSignalR();
var app = builder.Build();
app.UseHttpsRedirection();

app.MapHub<Chat.Server.Chat>("/chat");

await app.RunAsync();