using System.Threading.Channels;
using WorkerNET;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddResponseCompression();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var options = new BoundedChannelOptions(capacity: 10)
{
    FullMode = BoundedChannelFullMode.Wait
};

var channel = Channel.CreateBounded<Order>(options);
builder.Services.AddSingleton(channel);

builder.Services.AddHostedService<ProcessOrderWorker>();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseResponseCompression();
app.UseAuthorization();

app.MapControllers();

app.Run();
