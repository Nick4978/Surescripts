using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Surescript.AuthServer.Models
{
    public class PasskeyRegistrationChallenge
    {
        public string ChallengeId { get; set; } = Guid.NewGuid().ToString();
        public string RpId { get; set; } = "localhost";
        public string UserId { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string Challenge { get; set; } = "stub-challenge";
    }
}
