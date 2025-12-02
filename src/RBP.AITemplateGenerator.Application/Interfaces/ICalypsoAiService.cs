using System.Threading.Tasks;

namespace RBP.AITemplateGenerator.Application.Interfaces
{
    public interface ICalypsoAiService
    {
        Task<bool> IsPromptSafeAsync(string prompt);
    }
}
