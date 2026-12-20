using Microsoft.Extensions.AI;

namespace LocalMind.CoreAI
{
    public interface IChatEngine
    {
        public IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(
            string prompt,
            CancellationToken cancellationToken = default);
    }
}
