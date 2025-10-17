using Microsoft.Extensions.AI;
using System.ClientModel;
using OpenAI.Chat;

namespace Demo_AI_Agent.Agents.CustomChatClient
{
    public class CustomChatClient : ICustomChatClient
    {
        private readonly IChatClient chatBot;
        public CustomChatClient()
        {
            chatBot = new ChatClient(
                    "gpt-4o-mini",
                    new ApiKeyCredential("-Your-github-model-key"),
                    new OpenAI.OpenAIClientOptions
                    {
                        Endpoint = new Uri("https://models.github.ai/inference")
                    })
                    .AsIChatClient();
        }

        public IChatClient GetChatClient() => chatBot;
    }
}
