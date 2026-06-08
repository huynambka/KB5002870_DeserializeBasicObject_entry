using System.Net;
using System.Security.Principal;

namespace Microsoft.Office.Server.Search.Query.Http;

public class HttpListenerContextAdapter : HttpListenerContextBase
{
	private readonly HttpListenerContext httpListenerContext;

	private readonly HttpListenerRequestBase request;

	private readonly HttpListenerResponseBase response;

	public override HttpListenerRequestBase Request => request;

	public override HttpListenerResponseBase Response => response;

	public override IPrincipal User => httpListenerContext.User;

	public HttpListenerContextAdapter(HttpListenerContext context)
	{
		httpListenerContext = context;
		request = new HttpListenerRequestAdapter(context.Request);
		response = new HttpListenerResponseAdapter(context.Response);
	}
}
