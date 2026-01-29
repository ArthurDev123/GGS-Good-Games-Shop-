using Infrastructure.Repositories;
using Infrastructure.Utils;
using Microsoft.AspNetCore.Mvc;
using NHibernate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ISession = NHibernate.ISession;


namespace GGS.Controllers
{
    public class BasicController : Controller
    {
        protected ISession session; // importante que sea protected

        protected void SessionInitialize()
        {
            if (session == null || !session.IsOpen)
            {
                session = NHibernateHelper.OpenSession();
                if (session == null)
                    throw new Exception("NHibernateHelper.OpenSession() devolvió null");
            }
        }

        protected void SessionClose()
        {
            if (session != null && session.IsOpen)
            {
                session.Close();
                session.Dispose();
                session = null;
            }
        }
    }
}



/*namespace GGS.Controllers
/*{
    /*public class BasicController:Controller
    {
        private ISession sessionInside;


       // protected SessionCPNHibernate session;

        protected BasicController()
        {
        }

        protected void SessionInitialize()
        {
            if (session == null)
            {
                sessionInside = NHibernateHelper.OpenSession();
                session = new SessionCPNHibernate(sessionInside);
            }
        }


        protected void SessionClose()
        {
            if (session != null && sessionInside.IsOpen)
            {
                sessionInside.Close();
                sessionInside.Dispose();
                session = null;
            }
        }
    }
}
*/

