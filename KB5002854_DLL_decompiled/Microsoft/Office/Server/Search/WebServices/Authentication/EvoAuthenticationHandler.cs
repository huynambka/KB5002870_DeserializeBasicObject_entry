using System;
using System.IdentityModel.Tokens;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Principal;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Query.Chameleon.Authentication;
using Microsoft.Office.Server.Search.Query.Ims.Http;

namespace Microsoft.Office.Server.Search.WebServices.Authentication;

public class EvoAuthenticationHandler : DelegatingHandler, IBearerAuthenticationProvider
{
	private const string WWWAuthenticateHeader = "WWW-Authenticate";

	private readonly IEvoValidationParametersAccessor evoTokenIssuer;

	internal EvoAuthenticationHandler(IEvoValidationParametersAccessor accessor)
	{
		evoTokenIssuer = accessor;
	}

	protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
	{
		try
		{
			IPrincipal principal = Authenticate(request.Headers.Authorization);
			request.Properties["ActorPrincipal"] = principal;
			request.Properties["BootstrapToken"] = ClaimsUtils.GetBootstrapToken(principal);
		}
		catch (Exception arg)
		{
			string text = $"Failed to authenticate, exception: [{arg}]";
			ULS.SendTraceTag(36708865u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, text);
			throw new InvalidOperationException(text);
		}
		HttpResponseMessage response = await base.SendAsync(request, cancellationToken);
		if (response.StatusCode == HttpStatusCode.Unauthorized)
		{
			Challenge(request, response);
		}
		return response;
	}

	private static void Challenge(HttpRequestMessage request, HttpResponseMessage response)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected O, but got Unknown
		try
		{
			string text = ChameleonTools.ExtractRealm(request.RequestUri);
			if (!string.IsNullOrEmpty(text))
			{
				ChameleonChallenge val = new ChameleonChallenge(text);
				response.Headers.Add("WWW-Authenticate", val.EncodeBearerChallenge());
				ULS.SendTraceTag(34628166u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "EvoAuthenticationHandler: Issuing challenge for realm: {0}", text);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(34628167u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "EvoAuthenticationHandler: Exception during challenge creation. Ex: {0}", ex);
		}
	}

	public IPrincipal Authenticate(AuthenticationHeaderValue authHeaderValue)
	{
		if (authHeaderValue == null || authHeaderValue.Scheme != "Bearer" || string.IsNullOrWhiteSpace(authHeaderValue.Parameter))
		{
			return null;
		}
		EvoTokenHandler evoTokenHandler = new EvoTokenHandler(evoTokenIssuer);
		try
		{
			ULS.SendTraceTag(25236034u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Chameleon: Validate the token");
			return evoTokenHandler.ValidateToken(authHeaderValue.Parameter);
		}
		catch (Exception ex)
		{
			if (ex is ArgumentException)
			{
				ULS.SendTraceTag(25236035u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Chameleon: Invalid security token: {0}", ex.Message);
			}
			if (ex is SecurityTokenValidationException)
			{
				ULS.SendTraceTag(25236036u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Chameleon: Failed to validate security token: {0}", ex.Message);
			}
			else
			{
				ULS.SendTraceTag(25236037u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Chameleon: Failed to read bearer credentials: {0}", ex);
			}
		}
		return null;
	}
}
