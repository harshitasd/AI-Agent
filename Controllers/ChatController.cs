using Microsoft.AspNetCore.Mvc;
using ChatAgent.Api.Services;
using ChatAgent.Api.Models;
namespace ChatAgent.Api.Controllers;

[ApiController]
[Route("chat")]
public class ChatController : ControllerBase
{
    private readonly OllamaChatService _ollama;

    public ChatController(IHttpClientFactory factory)
    {
        _ollama = new OllamaChatService(factory.CreateClient());
    }

    [HttpPost]
    public async Task<IActionResult> Chat([FromBody] ChatRequest request)
    {
        var reply = await _ollama.AskAsync(request.Prompt);
        return Ok(new { response = reply });
    }
}