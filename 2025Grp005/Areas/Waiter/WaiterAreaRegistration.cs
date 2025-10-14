using System.Web.Mvc;

namespace _2025Grp005.Areas.Waiter
{
    public class WaiterAreaRegistration : AreaRegistration 
    {
        public override string AreaName 
        {
            get 
            {
                return "Waiter";
            }
        }

        public override void RegisterArea(AreaRegistrationContext context) 
        {
            context.MapRoute(
                "Waiter_default",
                "Waiter/{controller}/{action}/{id}",
                new { controller = "Waiter", action = "Index", id = UrlParameter.Optional }
            );
            
            // Add a route for TwoFactorAuth controller in the Waiter area
            context.MapRoute(
                "Waiter_TwoFactorAuth",
                "Waiter/TwoFactorAuth/{action}/{id}",
                new { controller = "TwoFactorAuth", action = "Setup", id = UrlParameter.Optional }
            );
        }
    }
}