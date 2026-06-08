using System.Net.Http;
using System.Security.Claims;
using System.Security.Principal;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http.Controllers;
using System.Web.Http.Owin.Properties;
using Microsoft.Owin.Security;

namespace System.Web.Http.Owin;

public class PassiveAuthenticationMessageHandler : DelegatingHandler
{
	private static readonly Lazy<IPrincipal> _anonymousPrincipal = new Lazy<IPrincipal>(() => new ClaimsPrincipal(new ClaimsIdentity()), isThreadSafe: true);

	protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
	{
		if (request == null)
		{
			throw new ArgumentNullException("request");
		}
		SetCurrentPrincipalToAnonymous(request);
		HttpResponseMessage response = await base.SendAsync(request, cancellationToken);
		SuppressDefaultAuthenticationChallenges(request);
		return response;
	}

	private static void SetCurrentPrincipalToAnonymous(HttpRequestMessage request)
	{
		HttpRequestContext requestContext = HttpRequestMessageExtensions.GetRequestContext(request);
		if (requestContext == null)
		{
			throw new ArgumentException(OwinResources.Request_RequestContextMustNotBeNull, "request");
		}
		requestContext.Principal = _anonymousPrincipal.Value;
	}

	private static void SuppressDefaultAuthenticationChallenges(HttpRequestMessage request)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected O, but got Unknown
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected O, but got Unknown
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected O, but got Unknown
		IAuthenticationManager authenticationManager = request.GetAuthenticationManager();
		if (authenticationManager == null)
		{
			throw new InvalidOperationException(OwinResources.IAuthenticationManagerNotAvailable);
		}
		AuthenticationResponseChallenge authenticationResponseChallenge = authenticationManager.AuthenticationResponseChallenge;
		string[] array = new string[1];
		string[] array2 = array;
		if (authenticationResponseChallenge == null)
		{
			authenticationManager.AuthenticationResponseChallenge = new AuthenticationResponseChallenge(array2, new AuthenticationProperties());
		}
		else if (authenticationResponseChallenge.AuthenticationTypes == null || authenticationResponseChallenge.AuthenticationTypes.Length == 0)
		{
			authenticationManager.AuthenticationResponseChallenge = new AuthenticationResponseChallenge(array2, authenticationResponseChallenge.Properties);
		}
	}
}
