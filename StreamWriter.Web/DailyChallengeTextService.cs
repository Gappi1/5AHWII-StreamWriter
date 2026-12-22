namespace StreamWriter.Web
{
    // Holt den Text vom Generator und fängt dabei Exceptions ab,
    // damit die App nicht abstürzt (und der Debugger nicht anhält)
    public class DailyChallengeTextService
    {
        private readonly IDailyChallengeTextGenerator _dailyChallengeTextGenerator;
        private readonly ILogger<DailyChallengeTextService> _logger;

        public DailyChallengeTextService(
            IDailyChallengeTextGenerator dailyChallengeTextGenerator,
            ILogger<DailyChallengeTextService> logger)
        {
            _dailyChallengeTextGenerator = dailyChallengeTextGenerator;
            _logger = logger;
        }

        // Liefert entweder den Text oder die aufgetretene Exception zurück
        public async Task<(string? Text, Exception? Error)> TryGetText()
        {
            try
            {
                return (await _dailyChallengeTextGenerator.GetText(), null);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Generating the daily challenge text failed.");
                return (null, ex);
            }
        }
    }
}
