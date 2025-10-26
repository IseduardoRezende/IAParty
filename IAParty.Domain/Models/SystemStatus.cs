namespace IAParty.Domain.Models
{
    public interface ISystemStatus
    {
        StatusType StatusType { get; }

        event EventHandler<StatusType>? OnStatusChanged;

        void SetStatus(StatusType status);        
    }

    public class SystemStatus : ISystemStatus
    {
        public StatusType StatusType { get; private set; } = StatusType.IAReady;

        public event EventHandler<StatusType>? OnStatusChanged;
        
        public void SetStatus(StatusType status)
        {
            StatusType = status;
            OnStatusChanged?.Invoke(this, status);
        }        
    }

    public enum StatusType : byte
    {
        IAListening,
        IAThinking,
        IAAnswering,
        IAReady
    }
}
