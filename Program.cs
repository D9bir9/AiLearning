using Microsoft.Extensions.Configuration;
using OpenAI.Chat;

var config = new ConfigurationBuilder()
    .AddUserSecrets<Program>()
    .Build();

string apiKey = config["OpenAI:ApiKey"] ?? throw new InvalidOperationException("OpenAI:API key not found in user secrets.");

ChatClient client = new(model: "gpt-5.4-mini", apiKey: apiKey);

List <ChatMessage> messages = [
    new SystemChatMessage("You are a helpful C# and .NET tutor. Keep answers concise.")
];

Console.WriteLine("AI Tutor ready! Type 'exit' to quit. \n");

while (true)
{
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.Write("You: ");
    Console.ResetColor();
    
    string? input = Console.ReadLine();
    if (string.IsNullOrEmpty(input) || input.Equals("exit", StringComparison.OrdinalIgnoreCase))
        break;

    messages.Add(new AssistantChatMessage(input));

    ChatCompletion completion = await client.CompleteChatAsync(messages);
    string reply = completion.Content[0].Text;

    messages.Add(new AssistantChatMessage(reply));

    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine($"\nAI: {reply}\n");

    Console.ResetColor();
}