using System.ClientModel;
using OpenAI;
using OpenAI.Chat;

string? apiKey = Environment.GetEnvironmentVariable("DEEPSEEK_API_KEY");
if (string.IsNullOrEmpty(apiKey)) {
    Console.WriteLine("Error: DEEPSEEK_API_KEY environment variable is not set.");
    return;
}

OpenAIClient client = new OpenAIClient(
    new ApiKeyCredential(apiKey),
    new OpenAIClientOptions {
        Endpoint = new Uri("https://api.deepseek.com"),
    });

ChatClient chatClient = client.GetChatClient("deepseek-chat");

try {
    Console.WriteLine("Sending test request to Deepseek API...");

    ClientResult<ChatCompletion> response = await chatClient.CompleteChatAsync(
        messages: [new UserChatMessage("Hello, write a short greeting in Russian.")],
        cancellationToken: default).ConfigureAwait(false);

    if (response.Value.FinishReason == ChatFinishReason.Stop) {
        Console.WriteLine($"Response: {response.Value.Content[0].Text}");
    } else {
        Console.WriteLine($"Request finished with reason: {response.Value.FinishReason}");
    }
} catch (Exception ex) {
    Console.WriteLine($"Error: {ex.Message}");
}
