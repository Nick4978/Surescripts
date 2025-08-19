using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Surescript.AuthServer.Interfaces
{
    public interface ITokenHasher
    {
        string Hash(string value);
        bool Verify(string value, string hash);
    }
}
