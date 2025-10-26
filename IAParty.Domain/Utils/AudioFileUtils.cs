namespace IAParty.Domain.Utils
{
    public static class AudioFileUtils
    {
        const string Folder = "IA_Party";

        public static string CreateFilePath()
        {
            var logDirectory = Path.Combine(Path.GetTempPath(), Folder);

            if (!Directory.Exists(logDirectory))
                Directory.CreateDirectory(logDirectory);

            var dateTime = DateTime.Now.ToString("dd-MM-yyyy-HH-mm-ss");
            var fileName = $"ia_party_{dateTime}.wav";

            return Path.Combine(logDirectory, fileName);
        }
    }
}
