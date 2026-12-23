using System.ComponentModel;
using Azure;
using Azure.AI.OpenAI;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI.Chat;

// Read environment variables
var endpoint = Environment.GetEnvironmentVariable("AZURE_OPENAI_ENDPOINT")
    ?? throw new InvalidOperationException("Endpoint is missing.");

var apiKey = Environment.GetEnvironmentVariable("AZURE_OPENAI_API_KEY")
    ?? throw new InvalidOperationException("API key is missing.");

var deployment = Environment.GetEnvironmentVariable("AZURE_OPENAI_DEPLOYMENT")
    ?? throw new InvalidOperationException("Deployment is missing.");

// Connect to Azure OpenAI
var client = new AzureOpenAIClient(
    new Uri(endpoint),
    new AzureKeyCredential(apiKey));

// Create AI agent
AIAgent agent = client
    .GetChatClient(deployment)
    .AsAIAgent(
        name: "CustomerSupportAgent",
        instructions: """
            You are a customer support assistant.
            Always use GetOrderStatus for order status questions.
            Never invent order information.
            Answer in simple English.
            """,
        tools: [AIFunctionFactory.Create(GetOrderStatus)]);

// Run the agent
Console.WriteLine("Customer Support Agent Started");

while (true)
{
    Console.Write("\nYou: ");
    var question = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(question))
        continue;

    if (question.Equals("exit", StringComparison.OrdinalIgnoreCase))
        break;

    var response = await agent.RunAsync(question);

    Console.WriteLine($"Agent: {response}");
}

// Local tool
[Description("Retrieves the status of an order using its order ID.")]
static string GetOrderStatus(
    [Description("The customer's order ID")] string orderId)
{
    Console.WriteLine($"[TOOL EXECUTED] GetOrderStatus({orderId})");

    return orderId switch
    {
        "123" => "Order 123 has been shipped.",
        "456" => "Order 456 is being processed.",
        "789" => "Order 789 has been delivered.",
        _ => "Order not found."
    };
}