using OpenAI.Chat;

namespace SmartChatGateway.API.Services;

public class OpenAIChatService
{
    private readonly string _apiKey;

    public OpenAIChatService(IConfiguration configuration)
    {
        _apiKey = configuration["OpenAI:ApiKey"];
    }

    public async Task<string> AskAsync(string question)
    {
        var client = new ChatClient(
            model: "gpt-4.1-mini",
            apiKey: _apiKey);

        var messages = new List<ChatMessage>
        {
            new SystemChatMessage(
                "You are a helpful AI assistant."),

            new UserChatMessage(question)
        };

        var result =
            await client.CompleteChatAsync(messages);

        return result.Value.Content[0].Text;
    }
}