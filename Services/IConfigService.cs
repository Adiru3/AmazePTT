using AmazePTT.Models;

namespace AmazePTT.Services
{
    public interface IConfigService
    {
        AppSettings Settings { get; }
        void LoadConfig();
        void SaveConfig();
    }
}
