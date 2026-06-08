using System;
using System.Text;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;

namespace Microsoft.Office.Server.Search.Query.Ims.Http;

public class XapSearchChallengeProvider : ISearchChallengeProvider
{
	private class BearerChallengeLock
	{
	}

	private string bearerChallenge;

	private readonly BearerChallengeLock bearerChallengeLock = new BearerChallengeLock();

	public string GetChallenge(string realm)
	{
		if (bearerChallenge == null)
		{
			lock (bearerChallengeLock)
			{
				SPSecurityTokenServiceManager local = SPSecurityTokenServiceManager.Local;
				SPTrustedSecurityTokenService defaultTrustedSecurityTokenIssuer = local.DefaultTrustedSecurityTokenIssuer;
				Uri uri = null;
				if ((SPPersistedObject)(object)defaultTrustedSecurityTokenIssuer != (SPPersistedObject)null)
				{
					uri = defaultTrustedSecurityTokenIssuer.AuthorizationEndPointUri;
				}
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.AppendFormat("Bearer client_id={1}", "d021bb27-ea8a-490c-b71e-ab17f94b9e71");
				if (uri != null)
				{
					stringBuilder.AppendFormat(", authorization_uri={0}", uri);
				}
				bearerChallenge = stringBuilder.ToString();
			}
		}
		return bearerChallenge;
	}
}
