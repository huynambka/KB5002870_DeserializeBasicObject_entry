using System.Net.Http;
using System.Security.Principal;
using System.Web.Http.Controllers;

namespace System.Web.Http.Filters;

public class HttpAuthenticationContext
{
	public HttpActionContext ActionContext { get; private set; }

	public IPrincipal Principal { get; set; }

	public IHttpActionResult ErrorResult { get; set; }

	public HttpRequestMessage Request => ActionContext.Request;

	public HttpAuthenticationContext(HttpActionContext actionContext, IPrincipal principal)
	{
		if (actionContext == null)
		{
			throw new ArgumentNullException("actionContext");
		}
		ActionContext = actionContext;
		Principal = principal;
	}
}
