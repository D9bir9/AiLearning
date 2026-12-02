using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using OpenAI;
using System.ClientModel;


// get credentials from user secrets
IConfiguration config = new ConfigurationBuilder()
    .AddUserSecrets<Program>()
    .Build();

var credentials = new ApiKeyCredential(config["OpenAI:ApiKey"] ?? throw new InvalidOperationException("OpenAI API key is not configured. Please set it in user secrets."));

var options = new OpenAIClientOptions();

IChatClient client = new OpenAIClient(credentials, options)
    .GetChatClient("gpt-5.4-mini")
    .AsIChatClient();

#region Chat Loop
/*
List <ChatMessage> messages = [
    new (ChatRole.System, "You are a helpful assistant.")
];

while (true)
{
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.Write("You: ");
    Console.ResetColor();
    string? userprompt = Console.ReadLine();

    if (string.IsNullOrEmpty(userprompt) || string.Equals(userprompt, "exit", StringComparison.OrdinalIgnoreCase))
    {
        break;
    }

    messages.Add(new (ChatRole.User, userprompt));

    ChatResponse completion = await client.GetResponseAsync(messages);

    messages.Add(new (ChatRole.Assistant, completion.Text));

    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine($"\nAI: {completion.Text}");
    Console.ResetColor();
    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine($"\nTokens used: Input = {completion.Usage?.InputTokenCount}, Output = {completion.Usage?.OutputTokenCount}\n");
    Console.ResetColor();
}
*/
#endregion

#region Streaming
string prompt = "What is AI? explain max 200 words";

var responseStream = client.GetStreamingResponseAsync(prompt);

await foreach (var message in responseStream)
{
    Console.Write(message.Text);
}
#endregion