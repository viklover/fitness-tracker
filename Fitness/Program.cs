using System.ClientModel;
using OpenAI;
using OpenAI.Chat;

var apiKey = Environment.GetEnvironmentVariable("DEEPSEEK_API_KEY");
if (apiKey == null) {
    await Console.Out.WriteLineAsync("Error: DEEPSEEK_API_KEY environment variable is not set.");
    return;
}

var apiKeyCredential = new ApiKeyCredential(apiKey);
var clientOptions = new OpenAIClientOptions {
    Endpoint = new Uri("https://api.deepseek.com"),
};

var client = new OpenAIClient(apiKeyCredential, clientOptions);
var chatClient = client.GetChatClient("deepseek-chat");

await Console.Out.WriteLineAsync("Sending test request to Deepseek API...");

var userMessage = new UserChatMessage("Hello, write a short greeting in Russian.");
var response = await chatClient.CompleteChatAsync(
    messages: [userMessage],
    cancellationToken: default
);

if (response.Value.FinishReason == ChatFinishReason.Stop) {
    await Console.Out.WriteLineAsync($"Response: {response.Value.Content[0].Text}");
} else {
    await Console.Out.WriteLineAsync($"Request finished with reason: {response.Value.FinishReason}");
}
