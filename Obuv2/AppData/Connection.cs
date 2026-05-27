using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Obuv2.AppData
{
    public class Connection
    {
        public static testT2Entities C;
        public static testT2Entities Context
        {
            get
            {
                if (C == null)
                {
                    C = new testT2Entities();
                }
                return C;
            }
        }
    }
}
