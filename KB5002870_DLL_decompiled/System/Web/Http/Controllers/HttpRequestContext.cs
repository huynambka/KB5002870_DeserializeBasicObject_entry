using System.Security.Cryptography.X509Certificates;
using System.Security.Principal;
using System.Web.Http.Routing;

namespace System.Web.Http.Controllers;

public class HttpRequestContext
{
	public virtual X509Certificate2 ClientCertificate { get; set; }

	public virtual HttpConfiguration Configuration { get; set; }

	public virtual bool IncludeErrorDetail { get; set; }

	public virtual bool IsLocal { get; set; }

	public virtual IPrincipal Principal { get; set; }

	public virtual IHttpRouteData RouteData { get; set; }

	public virtual UrlHelper Url { get; set; }

	public virtual string VirtualPathRoot { get; set; }
}
