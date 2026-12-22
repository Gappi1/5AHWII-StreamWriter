namespace StreamWriter.Web
{
    public class FailingTextGenerator : IDailyChallengeTextGenerator
    {
        private readonly double _failureRatio;
        private readonly IDailyChallengeTextGenerator _inner;

        // failureRatio: Wahrscheinlichkeit für einen Fehler, z. B. 0.1 = 10 % der Aufrufe schlagen fehl
        public FailingTextGenerator(
            double failureRatio,
            IDailyChallengeTextGenerator inner)
        {
            ArgumentNullException.ThrowIfNull(inner);

            if (double.IsNaN(failureRatio) || failureRatio < 0 || failureRatio > 1)
            {
                throw new ArgumentOutOfRangeException(nameof(failureRatio), "FailureRatio must be between 0 and 1.");
            }

            _failureRatio = failureRatio;
            _inner = inner;
        }

        public Task<string> GetText()
        {
            if (Random.Shared.NextDouble() < _failureRatio)
            {
                return Task.FromException<string>(new InvalidOperationException("Text konnte nicht geladen werden!"));
            }

            return _inner.GetText();
        }
    }
}
