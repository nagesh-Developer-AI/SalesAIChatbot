using Microsoft.AspNetCore.Mvc;
using SalesAIChatbot.Models;
using SalesAIChatbot.Services;

namespace SalesAIChatbot.Controllers
{
    [ApiController]
    [Route("api/chat")]
    public class ChatController : ControllerBase
    {
        private readonly ChatService _chatService;

        public ChatController(ChatService chatService)
        {
            _chatService = chatService;
        }

        [HttpPost]
        public async Task<IActionResult> Ask([FromBody] ChatRequest request)
        {
            var response = await _chatService.ProcessQuestion(request.Message);
            return Ok(response);
        }
    }
}