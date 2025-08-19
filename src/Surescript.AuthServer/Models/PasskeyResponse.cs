using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Surescript.AuthServer.Models
{
    public class PasskeyResponse
    {
        public string ClientDataJSON { get; set; } = string.Empty;
        public string AttestationObject { get; set; } = string.Empty;
        public string AuthenticatorData { get; set; } = string.Empty;
        public string Signature { get; set; } = string.Empty;
        public string UserHandle { get; set; } = string.Empty;
    }
}
