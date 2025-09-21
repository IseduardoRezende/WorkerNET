using Microsoft.Extensions.Hosting;
using System.Threading.Channels;

namespace WorkerNET
{
    public class ProcessOrderWorker(Channel<Order> channel) : BackgroundService
    {
        private readonly Channel<Order> _channel = channel;

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            await foreach (var order in _channel.Reader.ReadAllAsync(stoppingToken))
            {
                try
                {
                    await Task.Delay(5000, stoppingToken);
             
                    Console.WriteLine("{0} Output: {1} - {2}", DateTime.Now, order.Id, order.Product);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Erro: {ex.Message}");
                }
            }
        }
    }
}
