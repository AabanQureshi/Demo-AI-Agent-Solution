using Demo_AI_Agent.Agents;
using Demo_AI_Agent.Agents.ChatClient;
using Demo_AI_Agent.Data;
using Demo_AI_Agent.Data.DbModels;
using Demo_AI_Agent.Infrastructure.Services.Implementations;
using Demo_AI_Agent.Infrastructure.Services.Interfaces;
using Demo_AI_Agent.Models;
using Demo_AI_Agent.Utils.Demo_AI_Agent.Infrastructure.Logging;
using Microsoft.Agents.AI;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System.Text;
using System.Threading.Tasks;

// -----------------------------------------------------------------------------
// Simple console application that initializes services and runs a small loop
// interacting with an AI agent pipeline (user-engaging -> content generator -> sender).
// The Program has been cleaned for clarity and includes brief comments.
// -----------------------------------------------------------------------------

var builder = Host.CreateApplicationBuilder(args);

// Configure EF Core with SQLite
builder.Services.AddDbContext<AIAgentDbContext>(op =>
{
    op.UseSqlite("Data Source=agents.db");
});

// Replace default console logger with a custom provider for nicer colors
builder.Services.AddLogging(op =>
{
    op.ClearProviders();
    op.AddProvider(new CustomConsoleLoggerProvider(LogLevel.Information)); // Cyan logger
});

// Application services
builder.Services.AddSingleton<ICustomChatClient, CustomChatClient>();
builder.Services.AddSingleton<ISmtpService, SmtpService>();
builder.Services.AddSingleton(new MailSettings
{
    Host = "smtp.gmail.com",
    Port = 587,
    Username = "team.stride.management@gmail.com",
    Password = "lveceqdkmrxjgcrz", // Updated app password
    UseSsl = true,
    From = "team.stride.management@gmail.com"
});

var app = builder.Build();


// Resolve commonly used services
var logger = app.Services.GetRequiredService<ILoggerFactory>().CreateLogger("Program");
var chatClient = app.Services.GetRequiredService<ICustomChatClient>().GetChatClient();
var serviceProvider = app.Services;

// Create factory for AI agents
var aiAgentsFactory = new CustomAIAgentsFactory(chatClient, serviceProvider, app.Services.GetRequiredService<ILoggerFactory>());

// Create a function wrapper that can be exposed to the AI as a callable tool
var sendEmailFunction = AIFunctionFactory.Create(
    (string to, string subject, string body) =>
        CustomAIFunctionsFactory.CreateSendEmailFunction(to, subject, body, serviceProvider));

// Build the agents and wire them together. Use arrays (not attribute syntax).
var sendEmailAgent = aiAgentsFactory.CreateEmailSendingAgent(new AIFunction[] { sendEmailFunction });
var emailContentAgent = aiAgentsFactory.GenerateEmailContent(new AIFunction[] { sendEmailAgent.AsAIFunction() });
var userEngagingAgent = aiAgentsFactory.CreateUserEngagingAgent(new AIFunction[] { emailContentAgent.AsAIFunction(), AIFunctionFactory.Create(CustomAIFunctionsFactory.SanitizeContent) });

// Seed initial system prompt and prepare response builder
var chatHistory = new List<ChatMessage>
{
    new ChatMessage(ChatRole.System, "send user a welcome message, which should be energetic, engaging and user-friendly. you should tell about yourself, your JOB and fetch details as required. the messgae should be not too long but also not too concise")
};

var responseBuilder = new StringBuilder();

Console.OutputEncoding = Encoding.UTF8;
Console.ForegroundColor = ConsoleColor.Green;
Console.Write("Agent:");

// Helper to run an agent and stream its output to console and our builder
async Task RunAgentAndAppendAsync(AIAgent agent, List<ChatMessage> history, StringBuilder builder)
{
    var response = agent.RunStreamingAsync(history);
    await foreach (var message in response.AsChatResponseUpdatesAsync())
    {
        if (!string.IsNullOrEmpty(message.Text))
        {
            Console.Write(message.Text);
            builder.Append(message.Text);
        }
    }
}

try
{
    await RunAgentAndAppendAsync(userEngagingAgent, chatHistory, responseBuilder);
}
catch (Exception ex)
{
    logger.LogError(ex, "[Error] UserEngagingAgent failed to start");
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine("\nOops, something went wrong! I'm here to help, but it seems I hit a snag. Please try again or tell me how I can assist you.");
    responseBuilder.Append("Error: Please try again.");
}

// Add assistant's initial response to history
chatHistory.Add(new ChatMessage(ChatRole.Assistant, responseBuilder.ToString()));

// Main interaction loop — runs until assistant response stops asking for more input
while (true)
{
    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.Write("\nUser: ");
    var userInput = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(userInput))
    {
        logger.LogWarning("[Warning] User input was empty.");
        continue;
    }

    chatHistory.Add(new ChatMessage(ChatRole.User, userInput));
    responseBuilder.Clear();

    try
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("Agent:");
        await RunAgentAndAppendAsync(userEngagingAgent, chatHistory, responseBuilder);
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "[Error] Agent failed while processing user input");
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("I'm sorry, something went wrong while processing your request. Could you try rephrasing it or provide simpler instructions?");
        responseBuilder.Append("Error: Please try rephrasing your request.");
    }

    chatHistory.Add(new ChatMessage(ChatRole.Assistant, responseBuilder.ToString()));

    // Stop condition: if assistant response doesn't appear to be asking for more info
    var assistantText = responseBuilder.ToString().ToLowerInvariant();
    var asksForMore = assistantText.Contains("provide") || assistantText.Contains("enter") || assistantText.Contains("share") ||
                      assistantText.Contains("tell me") || assistantText.Contains("your name") || assistantText.Contains("your email") ||
                      assistantText.Contains("confirm") || assistantText.Contains("choose") || assistantText.Contains("select") ||
                      assistantText.Contains("what") || assistantText.Contains("ask") || assistantText.Contains('?');

    if (!asksForMore)
        break;
}

await app.RunAsync();