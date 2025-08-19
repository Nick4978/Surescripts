namespace Surescript.AuthServer.Models
{
    public class PasskeyLoginChallenge
    {
        public string ChallengeId { get; set; } = Guid.NewGuid().ToString();
        public string Challenge { get; set; } = "stub-login";
    }
}
