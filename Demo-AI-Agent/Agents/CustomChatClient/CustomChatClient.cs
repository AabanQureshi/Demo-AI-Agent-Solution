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

            //chatBot = new ChatClient
            //    (
            //            "gpt-4o-mini",
            //            new ApiKeyCredential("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"),
            //            new OpenAI.OpenAIClientOptions
            //            {
            //                Endpoint = new Uri("https://models.github.ai/inference")
            //            }
            //        )
            //        .AsIChatClient();
            chatBot = new ChatClient(
                    "gpt-4o-mini",
                    new ApiKeyCredential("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"),
                    new OpenAI.OpenAIClientOptions
                    {
                        Endpoint = new Uri("https://models.github.ai/inference")
                    })
                    .AsIChatClient();
        }

        public IChatClient GetChatClient() => chatBot;
    }
}
