using System.Collections.Generic;
using System.Net.Http;
using System.Security.Claims;
using System.Security.Principal;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http.Filters;
using System.Web.Http.Owin.Properties;
using Microsoft.Owin.Security;

namespace System.Web.Http;

public class HostAuthenticationFilter : IAuthenticationFilter, IFilter
{
	private readonly string _authenticationType;

	public string AuthenticationType => _authenticationType;

	public bool AllowMultiple => true;

	public HostAuthenticationFilter(string authenticationType)
	{
		if (authenticationType == null)
		{
			throw new ArgumentNullException("authenticationType");
		}
		_authenticationType = authenticationType;
	}

	public async Task AuthenticateAsync(HttpAuthenticationContext context, CancellationToken cancellationToken)
	{
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		HttpRequestMessage request = context.Request;
		if (request == null)
		{
			throw new InvalidOperationException(OwinResources.HttpAuthenticationContext_RequestMustNotBeNull);
		}
		IAuthenticationManager authenticationManager = GetAuthenticationManagerOrThrow(request);
		cancellationToken.ThrowIfCancellationRequested();
		AuthenticateResult result = await authenticationManager.AuthenticateAsync(_authenticationType);
		if (result != null)
		{
			IIdentity identity = result.Identity;
			if (identity != null)
			{
				context.Principal = new ClaimsPrincipal(identity);
			}
		}
	}

	public Task ChallengeAsync(HttpAuthenticationChallengeContext context, CancellationToken cancellationToken)
	{
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		HttpRequestMessage request = context.Request;
		if (request == null)
		{
			throw new InvalidOperationException(OwinResources.HttpAuthenticationChallengeContext_RequestMustNotBeNull);
		}
		IAuthenticationManager authenticationManagerOrThrow = GetAuthenticationManagerOrThrow(request);
		authenticationManagerOrThrow.AuthenticationResponseChallenge = AddChallengeAuthenticationType(authenticationManagerOrThrow.AuthenticationResponseChallenge, _authenticationType);
		return TaskHelpers.Completed();
	}

	private static AuthenticationResponseChallenge AddChallengeAuthenticationType(AuthenticationResponseChallenge challenge, string authenticationType)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected O, but got Unknown
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected O, but got Unknown
		List<string> list = new List<string>();
		AuthenticationProperties val;
		if (challenge != null)
		{
			string[] authenticationTypes = challenge.AuthenticationTypes;
			if (authenticationTypes != null)
			{
				list.AddRange(authenticationTypes);
			}
			val = challenge.Properties;
		}
		else
		{
			val = new AuthenticationProperties();
		}
		list.Add(authenticationType);
		return new AuthenticationResponseChallenge(list.ToArray(), val);
	}

	private static IAuthenticationManager GetAuthenticationManagerOrThrow(HttpRequestMessage request)
	{
		IAuthenticationManager authenticationManager = request.GetAuthenticationManager();
		if (authenticationManager == null)
		{
			throw new InvalidOperationException(OwinResources.IAuthenticationManagerNotAvailable);
		}
		return authenticationManager;
	}
}
