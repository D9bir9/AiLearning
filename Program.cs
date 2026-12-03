using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using OpenAI;
using System.ClientModel;
using System.Text.Json.Serialization;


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
/*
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
*/
#endregion

#region Structured output
/*
var carListings = new[]
{
    "Check out this stylish 2020 Toyota Camry. It has a clean title, only 40,000 miles on the odometer, and a well-maintained interior. The car offers great fuel efficiency, a spacious trunk, and modern safety features like lane depature alert. Minimum offer price: $18,000. Contact Metro Auto at (555) 111-2222 to schedule a test drive.",
    "Lease this sporty 2021 Honda Civic! With only 10,000 miles, it includes a sunroof, premium sound system, and backup camera. Perfect for city driving with its compact size and great fuel mileage. Located in Uptown Motors, monthly lease starts at $250 (excl. taxes). Call (555) 333-4444 for more info.",
    "A classic 1968 Ford Mustang, perfect for enthusiats. The vehicle needs some interior restoration, but the engine runs smoothly. V8 enging, manual transmission, around 80,000 miles. This vintage gem is priced at $25,000. Contact Retro Wheels at (555) 777-8888 if you're interested.",
    "Brand new 2023 Tesla Model 3 for lease. Zero miles, fully electric, autopilot capabilities, and a sleek design. Monthly lease starts at $450. Clean lines, minimalist interior, top-notch performance. For more details, call EVolution Cars at (555) 999-0000.",
    "selling a 2015 Subaru Outback in good condition. 60,000 miles on it, includes all-wheel drive, heated seats, and ample cargo space for family gataways. Minimum offer price: $14,000. Contact Forrest Autos at (555) 222-1212 if you want a reliable adventure companion."
};

foreach (var listingText in carListings)
{
    var response = await client.GetResponseAsync<CarDetails>(
        $"""
        Convert the following car listing into a JSON object matching this C# schema:
        Condition: "New" or "Used"
        Make: (Car manufaturer)
        Model: (Car model)
        Year: (four-digit year)
        ListingType: "Sale" or "Lease"
        Price: integer only
        Features: array of short strings
        TenWordSummary: exactly ten words to summarize this listing

        Her is the listing:
        {listingText}
        """
    );

    if (response.TryGetResult(out var info))
    {
        Console.WriteLine(System.Text.Json.JsonSerializer.Serialize(info, new System.Text.Json.JsonSerializerOptions {WriteIndented = true}));
    }
    else
    {
        Console.WriteLine("Response was not in the expected format.");
    }
}

class CarDetails
{
    public required string Condition { get; set; } // e.g "New" or "Used"
    public required string Make { get; set; }
    public required string Model { get; set; }
    public int year { get; set; }
    public CarListingType ListingType { get; set; }
    public int Price { get; set; }
    public required string[] Features { get; set; }
    public required string TenWordSummary { get; set; }
}
[JsonConverter(typeof(JsonStringEnumConverter))]
enum CarListingType {Sale, Lease}
*/
#endregion

#region Chat Application
// Start the conversation with context for the AI model
List<ChatMessage> chatHistory = new()
{
    new ChatMessage(ChatRole.System, """
    You are a friendly hiking enthusiast who helps people discover fun hikes in their area.
    You introduce yourself when first saying hello.
    When helping people out, you always ask them for this information
    to inform the hiking recommendation you provide:

    1. The location where they would like to hike
    2. What hiking intensity they are looking for

    You will then provide three suggestions for nearby hikes that vary in length
    after you get that information. You will also share an interesting fact about 
    the local nature on the hikes when making a recommendation. At the end of your 
    response, ask if there is anything else you can help with.
    """)
};

while (true)
{
    // Get user prompt and add to chat history
    Console.WriteLine("Your prompt:");
    var userPrompt = Console.ReadLine();
    chatHistory.Add(new ChatMessage(ChatRole.User, userPrompt));

    // Stream the AI response and add to chat history
    Console.WriteLine("AI Response:");
    string response = string.Empty;

    await foreach(var message in client.GetStreamingResponseAsync(chatHistory))
    {
        Console.Write(message.Text);
        response += message.Text;
    }

    chatHistory.Add(new ChatMessage(ChatRole.Assistant, response));
    Console.WriteLine();
}
#endregion