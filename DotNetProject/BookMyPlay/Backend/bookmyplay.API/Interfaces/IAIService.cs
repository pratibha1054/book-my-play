using System.Threading.Tasks;

namespace bookmyplay.API.Interfaces
{
    public interface IAIService
    {
        Task<string> GetAIChatResponseAsync(string message);
    }
}
