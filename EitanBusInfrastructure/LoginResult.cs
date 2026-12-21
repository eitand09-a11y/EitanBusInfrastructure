using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EitanBusInfrastructure
{
    public class LoginResult
    {
        public Profile User { get; set; }
        public bool IsRepresentative { get; set; }
    }
}
