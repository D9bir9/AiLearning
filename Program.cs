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
/*
string prompt = "What is AI? explain max 200 words";

var responseStream = client.GetStreamingResponseAsync(prompt);

await foreach (var message in responseStream)
{
    Console.Write(message.Text);
}
*/
#endregion

#region Streaming Chat Loop
/*
List<ChatMessage> messages = [
    new ChatMessage(ChatRole.System, "You are a senior C# and .Net developer. Explain things in a simple way, as if you're teaching a Junior developer.")
];


int inputTokenCount = 0;
int outputTokenCount = 0;
while (true)
{
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.Write("You: ");
    Console.ResetColor();
    string? userprompt = Console.ReadLine();

    if (string.IsNullOrEmpty(userprompt) || string.Equals(userprompt, "exit", StringComparison.OrdinalIgnoreCase))
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine($"\nTokens used: Input = {inputTokenCount}, Output = {outputTokenCount}\n");
        Console.ResetColor();
        break;
    }
    messages.Add(new ChatMessage(ChatRole.User, userprompt));

    var responseStream = client.GetStreamingResponseAsync(messages);

    Console.ForegroundColor = ConsoleColor.Green;
    Console.Write("\nAI: ");
    await foreach (var message in responseStream)
    {
        Console.Write(message.Text);
    }
    Console.WriteLine("\n");
    Console.ResetColor();

    ChatResponse response = await responseStream.ToChatResponseAsync();
    messages.Add(new ChatMessage(ChatRole.Assistant, response.Text));

    inputTokenCount += Convert.ToInt32(response.Usage?.InputTokenCount);
    outputTokenCount += Convert.ToInt32(response.Usage?.OutputTokenCount);
}
*/
#endregion

#region Classification
/*
var classificationPrompt = """
Please classify the following sentences into categories:
- 'complaint'
- 'suggestion'
- 'praise'
- 'other'

1) "I love the new layout!"
2) "You should add a night mode."
3) "When I try to log in, it keeps failing."
4) "This app is decent."
""";

Console.WriteLine($"User >>> {classificationPrompt}");

ChatResponse classificationresponse = await client.GetResponseAsync(classificationPrompt);

Console.WriteLine($"\nAssistant >>> {classificationresponse.Text}");
*/
#endregion

#region Summarization
/*
var summaryPrompt = """
Summarize the following blog in 1 concise sentences:

*Microservices architecture is increasingly popular in building complex applications, but it comes with additional overhead. It's crucial to ensure each service is as small and focused as possible, and that the team invests in robust CI/CD pipelines to manage deployments and updates. Proper monitoring is also essential to maintain reliability as the system grows. By embracing these practices, teams can leverage the benefits of microservices while minimizing the associated challenges.*
""";

Console.WriteLine($"User >>> {summaryPrompt}");

ChatResponse summaryResponse = await client.GetResponseAsync(summaryPrompt);

Console.WriteLine($"\nAssistant >>> {summaryResponse.Text}");
*/
#endregion

#region Sentiment Analysis
var analysisPrompt = """
You will analyze the sentiment of the following product reviews.
Each line is its own review.. Output the sentiment of each review in a bulleted list and then provide a general sentiment of all reviews.

I bought this product and it's amazing. Ilove it!
This product is terrible. I hate it.
I'm not sure about this product. It's okay.
I found this product based on the other reviews. It worked for a bit, and then it didn't.
""";

Console.WriteLine($"User >>> {analysisPrompt}");

ChatResponse responseAnalysis = await client.GetResponseAsync(analysisPrompt);

Console.WriteLine($"\nAssistant >>> {responseAnalysis.Text}");
#endregion