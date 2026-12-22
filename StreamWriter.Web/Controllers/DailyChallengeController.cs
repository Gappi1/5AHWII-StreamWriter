using Microsoft.AspNetCore.Mvc;

namespace StreamWriter.Web.Controllers
{
    [Route("daily-challenge")]
    [ApiController]
    public class DailyChallengeController : ControllerBase
    {
        private readonly DailyChallengeTextService _dailyChallengeTextService;

        public DailyChallengeController(DailyChallengeTextService dailyChallengeTextService)
        {
            _dailyChallengeTextService = dailyChallengeTextService;
        }

        [HttpGet("text")]
        public async Task<ActionResult<string>> GetDailyChallengeText()
        {
            var (text, error) = await _dailyChallengeTextService.TryGetText();
            if (error is not null)
            {
                // Meldung der Exception an den Browser zurückgeben
                return Problem(
                    title: "Der Text konnte nicht erzeugt werden.",
                    detail: error.Message,
                    statusCode: StatusCodes.Status500InternalServerError);
            }

            return text!;
        }
    }
}
