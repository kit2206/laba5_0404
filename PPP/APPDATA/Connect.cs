using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PPP.APPDATA
{
    internal class Connect
    {
        public static PPEntities c;
        public static PPEntities context

        {
            get
            {
                if (c == null)
                    c = new PPEntities();
                return c;
            }
        }
    }

    
}
