using Microsoft.AspNetCore.Mvc;
using System.Threading.Channels;
using WorkerNET;

namespace Worker.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController(Channel<Order> channel) : ControllerBase
    {
        private readonly Channel<Order> _channel = channel;

        [HttpPost("{product}")]
        public IActionResult Post(string product)
        {
            _ = Task.Run(async () =>
            {
                CancellationToken ct = default;
                await _channel.Writer.WriteAsync(new Order(product), ct);
                Console.WriteLine("{0} Input: {1}", DateTime.Now, product);
            });

            return Ok(true);
        }
    }
}
