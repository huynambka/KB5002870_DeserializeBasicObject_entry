using System;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.IdentityModel;
using Microsoft.SharePoint.IdentityModel.OAuth2;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.Utilities;

internal static class ProofTokenUtility
{
	public static Uri AddHashedProofTokenToUri(SPWeb signingWeb, Uri targetUri, DateTime expirationDateTime, bool bypassWebUrlValidation = false, bool forSigningWebUser = false)
	{
		if (signingWeb == null)
		{
			throw new ArgumentNullException("signingWeb");
		}
		if (targetUri == null)
		{
			throw new ArgumentNullException("targetUri");
		}
		string hashedProofToken = GetHashedProofToken(signingWeb, targetUri, expirationDateTime, bypassWebUrlValidation, forSigningWebUser);
		if (hashedProofToken == null)
		{
			ULS.SendTraceTag(22815887u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "ProofTokenUtility::GetHashedProofToken returned null");
			throw new InvalidOperationException("ProofTokenUtility::GetHashedProofToken returned null");
		}
		return AddQueryParametersToUri(targetUri, null, null, hashedProofToken);
	}

	public static string GetHashedProofToken(SPWeb signingWeb, Uri targetUri, DateTime expirationDateTime, bool bypassWebUrlValidation = false, bool forSigningWebUser = false, bool readonlyProofToken = false)
	{
		if (signingWeb == null)
		{
			throw new ArgumentNullException("signingWeb");
		}
		if (targetUri == null)
		{
			throw new ArgumentNullException("targetUri");
		}
		SPIdentityContext current = SPIdentityContext.Current;
		if (!SPKillSwitch.IsActivated(new Guid("DDBC946C-72F4-4176-8E77-4F3424C96967"), "10/4/2017", "ProofToken for SigningWebUser") && forSigningWebUser)
		{
			if (signingWeb.CurrentUser == null || !signingWeb.CurrentUser.IsShareByLinkGuestUser)
			{
				ULS.SendTraceTag(24974033u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "ProofTokenUtility::GetHashedProofToken: [signingWeb.CurrentUser.IsShareByLinkGuestUser] is false. Not allowed for GetHashedProofToken.");
				throw new InvalidOperationException("[signingWeb.CurrentUser.IsShareByLinkGuestUser] is false. Not allowed for GetHashedProofToken.");
			}
			ULS.SendTraceTag(24974032u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "ProofTokenUtility::GetHashedProofToken: Generating HashedProofToken for [signingWeb.CurrentUser]. User ID={0}", signingWeb.CurrentUser.ID);
			current = SPIdentityContext.Create(signingWeb.CurrentUser);
		}
		else
		{
			current = SPIdentityContext.Current;
		}
		string authenticationRealm = null;
		if (SPServiceContext.Current != null && SPServiceContext.Current.SiteSubscriptionId != null)
		{
			SPAuthenticationRealmCache.Current.TryGetOrRefreshAuthenticationRealm(SPServiceContext.Current.SiteSubscriptionId.Id, out authenticationRealm);
		}
		OAuth2EndpointIdentity endpoint = OAuth2EndpointIdentity.Create(authenticationRealm, "00000003-0000-0ff1-ce00-000000000000", targetUri);
		string text = SPIdentityProofTokenManager.IssueHashedProofToken(endpoint, signingWeb, current, targetUri.AbsoluteUri, expirationDateTime, bypassWebUrlValidation, readonlyProofToken);
		if (string.IsNullOrEmpty(text))
		{
			return null;
		}
		return text;
	}

	public static bool TryAddProofTokenToSPUri(Uri spResourceUri, Uri rootUri, DateTime expirationDateTime, out Uri uriWithProofToken)
	{
		if (spResourceUri == null)
		{
			throw new ArgumentNullException("spResourceUri", "SPResourceUri cannot be empty");
		}
		if (rootUri == null)
		{
			throw new ArgumentNullException("rootUri", "rootUri cannot be empty");
		}
		uriWithProofToken = null;
		SPProofTokenCacheItem proofToken = GetProofToken(expirationDateTime);
		string accessToken = GetAccessToken(proofToken, spResourceUri, rootUri, expirationDateTime);
		if (accessToken != null)
		{
			uriWithProofToken = AddQueryParametersToUri(spResourceUri, accessToken, proofToken.ProofTokenString);
			return true;
		}
		return false;
	}

	public static void GetAccessProofToken(Uri spResourceUri, Uri rootUri, DateTime expirationDateTime, out string proofToken, out string accessToken)
	{
		if (rootUri == null)
		{
			throw new ArgumentNullException("rootUri", "rootUri cannot be empty");
		}
		GetProofToken(expirationDateTime);
		proofToken = string.Empty;
		accessToken = string.Empty;
	}

	public static Uri AppendProofTokenToTargetUri(Uri targetUri, string proofToken, string accessToken)
	{
		return AddQueryParametersToUri(targetUri, accessToken, proofToken);
	}

	private static Uri AddQueryParametersToUri(Uri targetUri, string accessToken = null, string proofToken = null, string hashedProofToken = null)
	{
		if (targetUri == null)
		{
			throw new ArgumentNullException("targetUri", "TargetUri cannot be empty");
		}
		bool flag = !string.IsNullOrEmpty(accessToken);
		bool flag2 = !string.IsNullOrEmpty(hashedProofToken);
		bool flag3 = !string.IsNullOrEmpty(proofToken);
		if (flag == flag2)
		{
			throw new ArgumentException("One, and only one, of accessToken or hashedProofToken must be provided");
		}
		if (!flag && flag3)
		{
			throw new ArgumentException("proofToken can only be provided with accessToken");
		}
		string absoluteUri = targetUri.AbsoluteUri;
		string text = null;
		text = ((!flag) ? ("tempauth=" + hashedProofToken) : ("access_token=" + accessToken + "&" + "prooftoken=" + proofToken));
		string text2 = "&";
		if (string.IsNullOrEmpty(targetUri.Query))
		{
			text2 = "?";
		}
		else if (targetUri.Query.Equals("?", StringComparison.OrdinalIgnoreCase))
		{
			text2 = string.Empty;
		}
		return new Uri(absoluteUri + text2 + text);
	}

	private static string GetAccessToken(SPProofTokenCacheItem proofTokenItem, Uri spResourceUri, Uri rootUri, DateTime expirationDateTime)
	{
		return string.Empty;
	}

	private static SPProofTokenCacheItem GetProofToken(DateTime minimumExpirationDateTime)
	{
		return null;
	}
}
