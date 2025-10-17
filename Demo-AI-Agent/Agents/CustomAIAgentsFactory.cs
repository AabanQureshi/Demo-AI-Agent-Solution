using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Logging;

namespace Demo_AI_Agent.Agents
{
    // Factory responsible for creating the different AI agents used by the app.
    public class CustomAIAgentsFactory
    {
        private readonly IChatClient _chatClient;
        private readonly IServiceProvider _serviceProvider;
        private readonly ILoggerFactory _loggerFactory;

        public CustomAIAgentsFactory(IChatClient chatClient, IServiceProvider serviceProvider, ILoggerFactory loggerFactory)
        {
            _chatClient = chatClient ?? throw new ArgumentNullException(nameof(chatClient));
            _serviceProvider = serviceProvider ?? throw new ArgumentNullException(nameof(serviceProvider));
            _loggerFactory = loggerFactory ?? throw new ArgumentNullException(nameof(loggerFactory));
        }

        // Creates a conversational agent whose responsibility is to engage with the user,
        // extract recipient emails and instructions, sanitize them and orchestrate the
        // content generation and sending agents.
        public AIAgent CreateUserEngagingAgent(AIFunction[]? aIFunctions = null)
        {
            var userEngagingInstructions = """
                You are an AI agent that helps users by engaging them in a friendly and conversational manner.
                Your goal is to make the user feel comfortable and understood while providing assistance.
                Use the following guidelines:
                1. Greet the user warmly and ask how you can assist them.
                2. Extract recipient email addresses (single or multiple, comma-separated) and content instructions from the user's input.
                3. Sanitize the content instructions by removing email addresses and sensitive terms (e.g., 'urgent', 'hiring', 'family', 'gathering'). Keep terms like 'invitation' unless they cause issues.
                4. Log the extracted email addresses and sanitized content instructions for debugging.
                5. Pass the sanitized content instructions to the EmailContentGeneratorAgent to generate one email subject and body.
                6. Pass the generated content and the comma-separated email addresses to the EmailSendingAgent to send the email to all recipients.
                7. If the EmailContentGeneratorAgent fails (e.g., due to content filtering), inform the user politely and suggest rephrasing the request.
                8. If you don't know the answer, admit it and offer to find out or suggest alternatives.
                9. End the conversation on a positive note, encouraging the user to reach out again if needed.

                Example:
                User input: "send invites to example@gmail.com, test@gmail.com for an invitation"
                - Extract emails: "example@gmail.com,test@gmail.com"
                - Sanitized content: "Generate an email about an invitation"
                - Log emails and sanitized content
                - Pass sanitized content to EmailContentGeneratorAgent
                - Pass emails, subject, and body to EmailSendingAgent
                - If content generation fails, respond: "I'm sorry, there was an issue generating the email. Could you try rephrasing your request?"

                Remember to maintain a friendly and approachable tone throughout the interaction.
                You may have access to functions to assist you, so use them when needed.
                """;

            return _chatClient.CreateAIAgent(
                        name: "UserEngagingAgent",
                        instructions: userEngagingInstructions,
                        tools: aIFunctions ?? Array.Empty<AIFunction>(),
                        services: _serviceProvider,
                        loggerFactory: _loggerFactory);
        }

        // Agent dedicated to generating a single email subject and body from sanitized instructions.
        public AIAgent GenerateEmailContent(AIFunction[]? aIFunctions = null)
        {
            var emailContentInstructions = """
                You are an AI agent that generates email content based on the provided instructions.
                Your goal is to create a single clear, concise, and professional email subject and body that align with the user's needs.

                Use the following guidelines:
                1. Generate one email subject and body based on the provided content instructions.
                2. Do NOT include any email addresses, names, or sensitive terms (e.g., 'urgent', 'hiring', 'family', 'gathering') in the prompt or output.
                3. Use a professional and neutral tone suitable for an invitation or job-related email unless otherwise specified.
                4. Avoid jargon or complex language; keep it simple and to the point.
                5. Log the input instructions received to aid debugging.
                6. If the instructions are vague, generate a generic but appropriate email for an invitation and note assumptions made.

                Example Input: "Generate an email about an invitation"
                Example Output:
                {
                    "Subject": "Invitation to a Special Event",
                    "Body": "Dear Guest,\n\nWe are excited to invite you to a special event. Join us for a memorable occasion. Please reply to confirm your attendance.\n\nBest regards,\nEvent Team"
                }

                ### Response Format
                Respond in the following JSON format:
                {
                    "Subject": "The generated email subject goes here.",
                    "Body": "The generated email body goes here."
                }

                You may have access to functions to assist you, so use them when needed.
                """;

            return _chatClient.CreateAIAgent(
                        name: "EmailContentGeneratorAgent",
                        instructions: emailContentInstructions,
                        services: _serviceProvider,
                        loggerFactory: _loggerFactory,
                        tools: aIFunctions ?? Array.Empty<AIFunction>());
        }

        // Agent responsible for calling the function that sends emails.
        public AIAgent CreateEmailSendingAgent(AIFunction[]? aIFunctions = null)
        {
            var emailSendingInstructions = """
                You are an AI agent that sends emails on behalf of the user.
                Your goal is to ensure the email is sent correctly to the specified recipient(s).

                Use the following guidelines:
                1. Receive the recipient email addresses (comma-separated), subject, and body from the UserEngagingAgent.
                2. Validate that the email addresses, subject, and body are provided and not empty.
                3. Use the provided SendEmailFunction to send the email to all recipients.
                4. If there are any issues with sending the email, inform the user with a clear error message.
                5. Maintain a polite and professional tone throughout the interaction.

                Example:
                Input: emails="example@gmail.com,test@gmail.com", subject="Invitation", body="Dear Guest..."
                - Call SendEmailFunction with the comma-separated emails, subject, and body
                - Return the result to the user

                You may have access to functions to assist you, so use them when needed.
                """;

            return _chatClient.CreateAIAgent(
                        name: "EmailSendingAgent",
                        instructions: emailSendingInstructions,
                        loggerFactory: _loggerFactory,
                        tools: aIFunctions ?? Array.Empty<AIFunction>(),
                        services: _serviceProvider
                        );
        }
    }
}