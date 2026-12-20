using Microsoft.Extensions.AI;
using OllamaSharp;

namespace LocalMind.CoreAI
{
    public class ChatEngine : IChatEngine
    {
        private readonly IChatClient _chatClient;

        public ChatEngine(string endpoint = "http://localhost:11434", string model = "llama3.2:latest")
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(endpoint);
            ArgumentException.ThrowIfNullOrWhiteSpace(model);

            _chatClient = new OllamaApiClient(new Uri(endpoint), model);
        }

        public IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(string prompt, CancellationToken cancellationToken = default)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(prompt);

            return _chatClient.GetStreamingResponseAsync(prompt, cancellationToken: cancellationToken);
        }
    }
}
