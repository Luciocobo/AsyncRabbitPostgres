using AsyncRabbitApi.Data;
using AsyncRabbitApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace AsyncRabbitApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MessagesController : ControllerBase
    {
        private readonly RabbitMQProducer _producer;

        public MessagesController(RabbitMQProducer producer)
        {
            _producer = producer;
        }

        [HttpPost]
        public IActionResult SendMessage([FromBody] string content)
        {
            var message = new MessageEntity { Content = content };
            _producer.SendMessage(message);
            return Ok("Mensagem enviada!");
        }
    }
}
