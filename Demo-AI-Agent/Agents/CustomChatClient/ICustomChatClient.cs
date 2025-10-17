using Microsoft.Extensions.AI;

namespace Demo_AI_Agent.Agents.CustomChatClient
{
    public interface ICustomChatClient
    {
        IChatClient GetChatClient();
    }
}