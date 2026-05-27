using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Obuv2.AppData
{
    public partial class Orders
    {
        public bool CheckUser
        {
            get
            {
                if (Nav.CurrentUser != null)
                    if (Nav.CurrentUser.RoleID == 2)
                        return true;
                return false;
            }
        }
    }
}
