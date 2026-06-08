using System;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.IdentityModel;
using Microsoft.SharePoint.IdentityModel.OAuth2;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02001FCA RID: 8138
	internal static class ProofTokenUtility
	{
		// Token: 0x06014119 RID: 82201 RVA: 0x007C6354 File Offset: 0x007C4554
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
			string hashedProofToken = ProofTokenUtility.GetHashedProofToken(signingWeb, targetUri, expirationDateTime, bypassWebUrlValidation, forSigningWebUser, false);
			if (hashedProofToken == null)
			{
				ULS.SendTraceTag(22815887U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "ProofTokenUtility::GetHashedProofToken returned null");
				throw new InvalidOperationException("ProofTokenUtility::GetHashedProofToken returned null");
			}
			return ProofTokenUtility.AddQueryParametersToUri(targetUri, null, null, hashedProofToken);
		}

		// Token: 0x0601411A RID: 82202 RVA: 0x007C63C0 File Offset: 0x007C45C0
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
			SPIdentityContext spidentityContext = SPIdentityContext.Current;
			if (!SPKillSwitch.IsActivated(new Guid("DDBC946C-72F4-4176-8E77-4F3424C96967"), "10/4/2017", "ProofToken for SigningWebUser") && forSigningWebUser)
			{
				if (signingWeb.CurrentUser == null || !signingWeb.CurrentUser.IsShareByLinkGuestUser)
				{
					ULS.SendTraceTag(24974033U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "ProofTokenUtility::GetHashedProofToken: [signingWeb.CurrentUser.IsShareByLinkGuestUser] is false. Not allowed for GetHashedProofToken.");
					throw new InvalidOperationException("[signingWeb.CurrentUser.IsShareByLinkGuestUser] is false. Not allowed for GetHashedProofToken.");
				}
				ULS.SendTraceTag(24974032U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "ProofTokenUtility::GetHashedProofToken: Generating HashedProofToken for [signingWeb.CurrentUser]. User ID={0}", new object[] { signingWeb.CurrentUser.ID });
				spidentityContext = SPIdentityContext.Create(signingWeb.CurrentUser);
			}
			else
			{
				spidentityContext = SPIdentityContext.Current;
			}
			string text = null;
			if (SPServiceContext.Current != null && SPServiceContext.Current.SiteSubscriptionId != null)
			{
				SPAuthenticationRealmCache.Current.TryGetOrRefreshAuthenticationRealm(SPServiceContext.Current.SiteSubscriptionId.Id, out text);
			}
			OAuth2EndpointIdentity oauth2EndpointIdentity = OAuth2EndpointIdentity.Create(text, "00000003-0000-0ff1-ce00-000000000000", targetUri);
			string text2 = SPIdentityProofTokenManager.IssueHashedProofToken(oauth2EndpointIdentity, signingWeb, spidentityContext, targetUri.AbsoluteUri, expirationDateTime, bypassWebUrlValidation, readonlyProofToken);
			if (string.IsNullOrEmpty(text2))
			{
				return null;
			}
			return text2;
		}

		// Token: 0x0601411B RID: 82203 RVA: 0x007C64FC File Offset: 0x007C46FC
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
			SPProofTokenCacheItem proofToken = ProofTokenUtility.GetProofToken(expirationDateTime);
			string accessToken = ProofTokenUtility.GetAccessToken(proofToken, spResourceUri, rootUri, expirationDateTime);
			if (accessToken != null)
			{
				uriWithProofToken = ProofTokenUtility.AddQueryParametersToUri(spResourceUri, accessToken, proofToken.ProofTokenString, null);
				return true;
			}
			return false;
		}

		// Token: 0x0601411C RID: 82204 RVA: 0x007C6565 File Offset: 0x007C4765
		public static void GetAccessProofToken(Uri spResourceUri, Uri rootUri, DateTime expirationDateTime, out string proofToken, out string accessToken)
		{
			if (rootUri == null)
			{
				throw new ArgumentNullException("rootUri", "rootUri cannot be empty");
			}
			ProofTokenUtility.GetProofToken(expirationDateTime);
			proofToken = string.Empty;
			accessToken = string.Empty;
		}

		// Token: 0x0601411D RID: 82205 RVA: 0x007C6596 File Offset: 0x007C4796
		public static Uri AppendProofTokenToTargetUri(Uri targetUri, string proofToken, string accessToken)
		{
			return ProofTokenUtility.AddQueryParametersToUri(targetUri, accessToken, proofToken, null);
		}

		// Token: 0x0601411E RID: 82206 RVA: 0x007C65A4 File Offset: 0x007C47A4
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
			string text;
			if (flag)
			{
				text = string.Concat(new string[] { "access_token=", accessToken, "&", "prooftoken=", proofToken });
			}
			else
			{
				text = "tempauth=" + hashedProofToken;
			}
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

		// Token: 0x0601411F RID: 82207 RVA: 0x007C66A0 File Offset: 0x007C48A0
		private static string GetAccessToken(SPProofTokenCacheItem proofTokenItem, Uri spResourceUri, Uri rootUri, DateTime expirationDateTime)
		{
			return string.Empty;
		}

		// Token: 0x06014120 RID: 82208 RVA: 0x007C66A7 File Offset: 0x007C48A7
		private static SPProofTokenCacheItem GetProofToken(DateTime minimumExpirationDateTime)
		{
			return null;
		}
	}
}
