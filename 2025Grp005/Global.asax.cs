using _2025Grp005.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Security.Principal;
using System.Web;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;
using System.Web.Security;

namespace _2025Grp005
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            // Initialize Entity Framework migrations
            Database.SetInitializer(new MigrateDatabaseToLatestVersion<Db, Migrations.Configuration>());
            
            AreaRegistration.RegisterAllAreas();
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);
        }


        protected void Application_AuthenticateRequest()
        {

            try
            {
                //check if user is logged in
                if (User == null) { return; }

                //get username
                string Email = Context.User.Identity.Name;
                //declare array of roles
                string[] roles = null;

                using (Db db = new Db())
                {
                    User dto = db.Users.FirstOrDefault(x => x.Email == Email);
                    roles = db.Userroles.Where(x => x.UserId == dto.Id).Select(x => x.Role.Name).ToArray();
                }

                //build IPrincipal object
                IIdentity userIdentity = new GenericIdentity(Email);
                IPrincipal newUserObj = new GenericPrincipal(userIdentity, roles);
                //update context.user
                Context.User = newUserObj;
            }
            catch
            {
                FormsAuthentication.SignOut();
                Response.Cookies.Clear();
            }
        }
    }
}
