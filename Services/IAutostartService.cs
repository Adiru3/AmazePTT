namespace AmazePTT.Services
{
    public interface IAutostartService
    {
        bool IsAutostartEnabled();
        void SetAutostart(bool enable);
    }
}
