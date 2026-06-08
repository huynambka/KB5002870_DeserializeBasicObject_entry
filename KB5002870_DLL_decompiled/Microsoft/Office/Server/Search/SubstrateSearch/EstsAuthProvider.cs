using System;
using System.Net;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.IdentityModel;
using Microsoft.SharePoint.IdentityModel.OAuth2;

namespace Microsoft.Office.Server.Search.SubstrateSearch;

internal class EstsAuthProvider : IAuthProvider
{
	private LogContext logContext = new LogContext("EstsAuthProvider");

	private readonly string Scopes = string.Empty;

	public EstsAuthProvider(string scopes)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Expected O, but got Unknown
		Scopes = scopes;
	}

	public void SetAuthorizationTokens(HttpWebRequest request, LogEvent diagnostics)
	{
		UpdateHttpWebRequestWithESTSCredential(request);
		AddAuthorizationHeader(request);
	}

	public void GetAuthenticationTime(HttpWebRequest request, ScenarioContext context, LogEvent diagnostics)
	{
		if (!KillSwitchControl.SubstrateSearchAuthLatency)
		{
			int result = 0;
			AbstractReliabilityMonitor monitor = MonitorFactory.GetMonitor(ScenarioType.EstsAuthenticationMonitor, context);
			if (request != null && request.Headers["Auth-Token-Time"] != null && int.TryParse(request.Headers["Auth-Token-Time"], out result))
			{
				diagnostics.AuthTokenLatency = result;
				monitor.Success(diagnostics);
			}
			else
			{
				monitor.Failure(diagnostics, ErrorClassification.AuthTimeError);
				monitor.LogEvent();
			}
		}
	}

	private void UpdateHttpWebRequestWithESTSCredential(HttpWebRequest request)
	{
		ICredentials eSTSCredential = GetESTSCredential();
		if (eSTSCredential == null)
		{
			ULS.SendTraceTag(25041099u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, logContext.Format("ESTS credential is null.", new object[0]));
			throw new ArgumentNullException("credentials");
		}
		request.Credentials = eSTSCredential;
		request.PreAuthenticate = true;
	}

	private void AddAuthorizationHeader(HttpWebRequest request)
	{
		request.Headers.Add(HttpRequestHeader.Authorization, "Bearer");
	}

	private ICredentials GetESTSCredential()
	{
		ICredentials credentials = null;
		try
		{
			string authenticationRealm = IdentityHelper.GetAuthenticationRealm();
			return (ICredentials)SPOAuth2BearerCredentials.CreateESTSCredential(SPIdentityContext.Current, Scopes, authenticationRealm);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(25041100u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, logContext.Format("GetEstsCredentials failed: {0}", new object[1] { ex.ToString() }));
			throw Extensions.PreserveStackTrace(ex);
		}
	}
}
