using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(ITS_Programme.Startup))]
namespace ITS_Programme
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);
        }
    }
}
