using System.Net.Http;
using System.Security.Claims;
using System.Security.Principal;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http.Controllers;
using System.Web.Http.Properties;

namespace System.Web.Http.Hosting;

public class SuppressHostPrincipalMessageHandler : DelegatingHandler
{
	private static readonly Lazy<IPrincipal> _anonymousPrincipal = new Lazy<IPrincipal>(() => new ClaimsPrincipal(new ClaimsIdentity()), isThreadSafe: true);

	protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
	{
		if (request == null)
		{
			throw new ArgumentNullException("request");
		}
		SetCurrentPrincipalToAnonymous(request);
		return base.SendAsync(request, cancellationToken);
	}

	private static void SetCurrentPrincipalToAnonymous(HttpRequestMessage request)
	{
		HttpRequestContext requestContext = request.GetRequestContext();
		if (requestContext == null)
		{
			throw new ArgumentException(SRResources.Request_RequestContextMustNotBeNull, "request");
		}
		requestContext.Principal = _anonymousPrincipal.Value;
	}
}
