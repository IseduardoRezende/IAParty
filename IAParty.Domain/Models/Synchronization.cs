namespace IAParty.Domain.Models
{
    public class Synchronization
    {
        public Synchronization(bool start)
        {
            Start = start;
        }

        public bool Start { get; }
    }
}
