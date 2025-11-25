using System.Threading.Tasks;

namespace DesktopAIChat.Interfaces;

public interface IOllamaService
{
    public Task<string> AskAsync(string prompt);
}