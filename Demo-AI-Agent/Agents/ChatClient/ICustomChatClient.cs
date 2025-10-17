using Microsoft.Extensions.AI;

namespace Demo_AI_Agent.Agents.ChatClient
{
    public interface ICustomChatClient
    {
        IChatClient GetChatClient();
    }
}