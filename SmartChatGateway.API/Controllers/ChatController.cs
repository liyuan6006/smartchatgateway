using Microsoft.AspNetCore.Mvc;
using SmartChatGateway.API.Models;
using SmartChatGateway.API.Services;

namespace SmartChatGateway.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ChatController : ControllerBase
{
    //private readonly OpenAIChatService _chatService;

    private readonly PromptChainService _promptService;

    public ChatController(
        PromptChainService promptService)
    {
        _promptService = promptService;
    }

    [HttpPost]
    public async Task<IActionResult> Chat(
        [FromBody] ChatRequest request)
    {
        var response =
            await _promptService.ProcessAsync(
                request.Message);

        return Ok(response);
    }
}