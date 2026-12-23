using System.ComponentModel;
using System.Diagnostics;
using System.Text;
using Azure;
using Azure.AI.OpenAI;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI.Chat;
using OpenTelemetry;
using OpenTelemetry.Trace;
using OpenTelemetry.Resources;
using OpenTelemetry.Exporter;

// Langfuse credentials
var langfusePublicKey =
    Environment.GetEnvironmentVariable("LANGFUSE_PUBLIC_KEY")
    ?? throw new InvalidOperationException("Langfuse public key missing.");

var langfuseSecretKey =
    Environment.GetEnvironmentVariable("LANGFUSE_SECRET_KEY")
    ?? throw new InvalidOperationException("Langfuse secret key missing.");

var langfuseBaseUrl =
    Environment.GetEnvironmentVariable("LANGFUSE_BASE_URL")
    ?? "https://cloud.langfuse.com";

var auth = Convert.ToBase64String(
    Encoding.UTF8.GetBytes(
        $"{langfusePublicKey}:{langfuseSecretKey}"));

// Configure OpenTelemetry
using var activitySource =
    new ActivitySource("Pronative.CustomerSupport");

using var tracerProvider = Sdk.CreateTracerProviderBuilder()
    .SetResourceBuilder(
        ResourceBuilder.CreateDefault()
            .AddService("PronativeCustomerSupportAgent"))
    .AddSource("Pronative.CustomerSupport")
    .AddConsoleExporter()
    .AddOtlpExporter(options =>
    {
        options.Endpoint = new Uri(
            $"{langfuseBaseUrl.TrimEnd('/')}/api/public/otel/v1/traces");

        options.Protocol = OtlpExportProtocol.HttpProtobuf;
        options.Headers = $"Authorization=Basic {auth}";
    })
    .Build();

// Azure credentials
var endpoint =
    Environment.GetEnvironmentVariable("AZURE_OPENAI_ENDPOINT")
    ?? throw new InvalidOperationException("Endpoint is missing.");

var apiKey =
    Environment.GetEnvironmentVariable("AZURE_OPENAI_API_KEY")
    ?? throw new InvalidOperationException("API key is missing.");

var deployment =
    Environment.GetEnvironmentVariable("AZURE_OPENAI_DEPLOYMENT")
    ?? throw new InvalidOperationException("Deployment is missing.");

// Connect to Azure OpenAI
var client = new AzureOpenAIClient(
    new Uri(endpoint),
    new AzureKeyCredential(apiKey));

// Enable LLM tracing
var instrumentedChatClient = client
    .GetChatClient(deployment)
    .AsIChatClient()
    .AsBuilder()
    .UseOpenTelemetry(
        sourceName: "Pronative.CustomerSupport")
    .Build();

// Create AI agent
AIAgent agent = new ChatClientAgent(
    instrumentedChatClient,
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

    if (question.Equals("exit",
        StringComparison.OrdinalIgnoreCase))
        break;

    // Parent agent span
    using var agentSpan = activitySource.StartActivity(
        "CustomerSupportAgent",
        ActivityKind.Internal);

    agentSpan?.SetTag(
        "openinference.span.kind", "AGENT");

    agentSpan?.SetTag(
        "agent.name", "CustomerSupportAgent");

    try
    {
        var response = await agent.RunAsync(question);

        agentSpan?.SetStatus(ActivityStatusCode.Ok);

        Console.WriteLine($"Agent: {response}");
    }
    catch (Exception ex)
    {
        agentSpan?.SetStatus(ActivityStatusCode.Error);

        agentSpan?.SetTag(
            "error.type", ex.GetType().Name);

        Console.WriteLine($"Error: {ex.Message}");
    }
}

// Local tool with child span
[Description("Retrieves the status of an order using its order ID.")]
string GetOrderStatus(
    [Description("The customer's order ID")] string orderId)
{
    using var toolSpan = activitySource.StartActivity(
        "GetOrderStatus",
        ActivityKind.Internal);

    toolSpan?.SetTag(
        "openinference.span.kind", "TOOL");

    toolSpan?.SetTag(
        "tool.name", "GetOrderStatus");

    toolSpan?.SetTag("order.id", orderId);

    Console.WriteLine(
        $"[TOOL EXECUTED] GetOrderStatus({orderId})");

    var result = orderId switch
    {
        "123" => "Order 123 has been shipped.",
        "456" => "Order 456 is being processed.",
        "789" => "Order 789 has been delivered.",
        _ => "Order not found."
    };

    toolSpan?.SetStatus(ActivityStatusCode.Ok);

    return result;
}