using System.Threading.Tasks;
using MollymawkApp.Core.Models;

namespace MollymawkApp.Core.Interfaces
{
    public interface ISettingsService
    {
        AppSettings Settings { get; }
        Task LoadSettingsAsync();
        Task SaveSettingsAsync();
    }
}
