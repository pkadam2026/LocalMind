using LocalMind.CoreAI;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.Text.Json;

namespace LocalMind.API.Controllers
{
    [Route("api/chat")]
    [ApiController]
    public class ChatController : ControllerBase
    {
        private readonly IChatEngine _chatEngine;
        private readonly ILogger<ChatController> _logger;
        public ChatController(ChatEngine chatEngine, ILogger<ChatController> logger)
        {
            _chatEngine = chatEngine;
            _logger = logger;
        }

        [HttpPost("stream")]
        [Produces("text/event-stream")]
        public async Task ChatStream([FromBody] ChatRequest request)
        {
            var cancellationToken = HttpContext.RequestAborted;
            Response.ContentType = "text/event-stream";
            Response.Headers.CacheControl = "no-cache";
            Response.Headers.Append("X-Accel-Buffering", "no");
            await Response.StartAsync(cancellationToken);

            try
            {
                await foreach (var update in _chatEngine.GetStreamingResponseAsync(request.Message, cancellationToken))
                {
                    if (string.IsNullOrEmpty(update.Text))
                    {
                        continue;
                    }

                    await WriteEventAsync("message", new { text = update.Text }, cancellationToken);
                }

                await WriteEventAsync("done", new { }, cancellationToken);
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                // The client disconnected or cancelled the request.
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, "Chat response streaming failed.");
                await WriteEventAsync("error", new { message = "The assistant could not complete the response." }, cancellationToken);
            }
        }

        private async Task WriteEventAsync(string eventName, object data, CancellationToken cancellationToken)
        {
            var json = JsonSerializer.Serialize(data);
            await Response.WriteAsync($"event: {eventName}\ndata: {json}\n\n", cancellationToken);
            await Response.Body.FlushAsync(cancellationToken);
        }
    }

    public sealed record ChatRequest([Required, StringLength(16000)] string Message);
}
