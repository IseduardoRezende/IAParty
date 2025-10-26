namespace IAParty.Domain.Settings
{
    public class OllamaSettings
    {
        public OllamaSettings()
        {
            DefaultModel = string.Empty;
            DefaultAddress = string.Empty;
        }

        public string DefaultModel { get; set; }

        public string DefaultAddress { get; set; }
    }
}
