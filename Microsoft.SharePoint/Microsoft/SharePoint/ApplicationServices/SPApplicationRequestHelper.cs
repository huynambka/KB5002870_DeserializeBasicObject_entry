using System;
using System.Collections.Specialized;
using System.Globalization;
using System.Net;
using System.Web;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.IdentityModel;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationServices
{
	// Token: 0x02000FFB RID: 4091
	internal static class SPApplicationRequestHelper
	{
		// Token: 0x0600A60B RID: 42507 RVA: 0x00438494 File Offset: 0x00436694
		public static bool IsOAuthRequest(HttpContextBase context)
		{
			if (context == null)
			{
				throw new ArgumentNullException("context");
			}
			string text = context.Request.ServerVariables["IsOAuthRequest"];
			return !string.IsNullOrWhiteSpace(text);
		}

		// Token: 0x0600A60C RID: 42508 RVA: 0x004384D0 File Offset: 0x004366D0
		public static bool IsOAuthRequest(HttpContext context)
		{
			return SPApplicationRequestHelper.IsOAuthRequest(new HttpContextWrapper(context));
		}

		// Token: 0x0600A60D RID: 42509 RVA: 0x004384E0 File Offset: 0x004366E0
		public static void SetIsOAuthRequest(HttpRequest request)
		{
			if (request == null)
			{
				throw new ArgumentNullException("request");
			}
			request.ServerVariables["IsOAuthRequest"] = true.ToString();
		}

		// Token: 0x0600A60E RID: 42510 RVA: 0x00438514 File Offset: 0x00436714
		public static void SetIsAuthenticatedOAuthRequest(HttpRequest request)
		{
			if (request == null || request.ServerVariables == null)
			{
				ULS.SendTraceTag(538474381U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "The HTTP context's ServerVariables is null. Not setting IsAuthenticatedOAuth header.");
				return;
			}
			request.ServerVariables["IsAuthenticatedOAuth"] = true.ToString();
		}

		// Token: 0x0600A60F RID: 42511 RVA: 0x0043855C File Offset: 0x0043675C
		public static bool IsAuthenticatedOAuthRequest(HttpRequest request)
		{
			if (request == null || request.ServerVariables == null)
			{
				ULS.SendTraceTag(538474380U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.High, "The HttpRequest is null or its ServerVariables are null");
				return false;
			}
			string text = request.ServerVariables["IsAuthenticatedOAuth"];
			return !string.IsNullOrWhiteSpace(text);
		}

		// Token: 0x0600A610 RID: 42512 RVA: 0x004385A8 File Offset: 0x004367A8
		public static bool ShouldBypassFormDigestValidationForOAuth(HttpContext context)
		{
			if (context == null)
			{
				throw new ArgumentNullException("context");
			}
			bool flag = false;
			if (SPApplicationRequestHelper.IsOAuthRequest(context))
			{
				if (!SPApplicationRequestHelper.IsAuthenticatedOAuthRequest((context != null) ? context.Request : null))
				{
					ULS.SendTraceTag(538474379U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Encountered empty or invalid OAuth token on request. Do not bypass FormDigest for OAuth.");
				}
				else
				{
					flag = true;
				}
			}
			return flag;
		}

		// Token: 0x0600A611 RID: 42513 RVA: 0x004385FC File Offset: 0x004367FC
		public static SPIncomingOAuthIdentityType IncomingOAuthIdentityType(HttpContext context)
		{
			if (context == null)
			{
				throw new ArgumentNullException("context");
			}
			string text = context.Request.ServerVariables["OAuthIdentityType"];
			if (string.IsNullOrWhiteSpace(text))
			{
				return SPIncomingOAuthIdentityType.NotSet;
			}
			int num;
			if (!int.TryParse(text, out num))
			{
				throw new InvalidOperationException("");
			}
			return (SPIncomingOAuthIdentityType)num;
		}

		// Token: 0x0600A612 RID: 42514 RVA: 0x00438650 File Offset: 0x00436850
		public static void SetIncomingOAuthIdentityType(HttpRequest request, SPIncomingOAuthIdentityType identityType)
		{
			if (request == null)
			{
				throw new ArgumentNullException("request");
			}
			NameValueCollection serverVariables = request.ServerVariables;
			string text = "OAuthIdentityType";
			int num = (int)identityType;
			serverVariables[text] = num.ToString(CultureInfo.InvariantCulture);
		}

		// Token: 0x0600A613 RID: 42515 RVA: 0x0043868C File Offset: 0x0043688C
		public static SPIncomingTokenType IncomingOAuthTokenType(HttpContext context)
		{
			SPArgumentHelper.LogAndThrowOnInvalid(TaggingUtilities.ReserveTag(18483332U), ULSCat.msoulscat_WSS_ApplicationAuthentication, "context", context);
			string text = context.Request.ServerVariables["OAuthTokenType"];
			if (string.IsNullOrWhiteSpace(text))
			{
				return SPIncomingTokenType.None;
			}
			int num;
			if (!int.TryParse(text, out num))
			{
				ULS.SendTraceTag(18483333U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "Invalid token type: {0}", new object[] { text });
				throw new InvalidOperationException("Invalid token type");
			}
			return (SPIncomingTokenType)num;
		}

		// Token: 0x0600A614 RID: 42516 RVA: 0x0043870C File Offset: 0x0043690C
		public static void SetIncomingOAuthTokenType(HttpRequest request, SPIncomingTokenType tokenType)
		{
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(18483334U), ULSCat.msoulscat_WSS_ApplicationAuthentication, "request", request);
			NameValueCollection serverVariables = request.ServerVariables;
			string text = "OAuthTokenType";
			int num = (int)tokenType;
			serverVariables[text] = num.ToString(CultureInfo.InvariantCulture);
		}

		// Token: 0x0600A615 RID: 42517 RVA: 0x00438754 File Offset: 0x00436954
		public static bool IsApplicationRequest(HttpContext context)
		{
			if (context == null)
			{
				throw new ArgumentNullException("context");
			}
			SPIncomingOAuthIdentityType spincomingOAuthIdentityType = SPApplicationRequestHelper.IncomingOAuthIdentityType(context);
			return SPApplicationRequestHelper.IsOAuthRequest(context) && (spincomingOAuthIdentityType == SPIncomingOAuthIdentityType.UserAndApplication || spincomingOAuthIdentityType == SPIncomingOAuthIdentityType.ApplicationOnly);
		}

		// Token: 0x0600A616 RID: 42518 RVA: 0x0043878C File Offset: 0x0043698C
		public static bool IsWorkflowRequest(HttpContext context)
		{
			return context != null && context.Request != null && (SPApplicationRequestHelper.IsApplicationRequest(context) && !string.IsNullOrEmpty(context.Request.Headers["client-request-id"])) && !string.IsNullOrEmpty(context.Request.Headers["X-MS-WF-RequestorId"]);
		}

		// Token: 0x0600A617 RID: 42519 RVA: 0x004387EC File Offset: 0x004369EC
		public static void Send401OAuthChallenge(HttpApplication httpApplication)
		{
			if (httpApplication == null)
			{
				throw new ArgumentNullException("httpApplication");
			}
			if (httpApplication.Response == null)
			{
				throw new ArgumentException(null, "httpApplication");
			}
			SPOAuthHttpChallenge.SetOAuthChallenge(httpApplication.Response);
			if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenSuspendedFeaturesHeader))
			{
				SPSuspendedFeaturesHttpHeader.SetHeader(httpApplication.Response);
			}
			httpApplication.CompleteRequest();
		}

		// Token: 0x0600A618 RID: 42520 RVA: 0x00438843 File Offset: 0x00436A43
		public static bool IsBadgerHeader(string authorizationHeader)
		{
			return !string.IsNullOrWhiteSpace(authorizationHeader) && authorizationHeader.StartsWith(SPServerToServerProtocolConstants.BadgerAuthenticationType, StringComparison.OrdinalIgnoreCase);
		}

		// Token: 0x0600A619 RID: 42521 RVA: 0x00438860 File Offset: 0x00436A60
		public static bool IsOAuthHeader(string authorizationHeader)
		{
			return !string.IsNullOrWhiteSpace(authorizationHeader) && authorizationHeader.StartsWith("Bearer", StringComparison.OrdinalIgnoreCase);
		}

		// Token: 0x0600A61A RID: 42522 RVA: 0x00438880 File Offset: 0x00436A80
		internal static string GetAuthorizationHeader(HttpRequest request)
		{
			if (request == null)
			{
				return null;
			}
			return request.Headers[HttpRequestHeader.Authorization.ToString()];
		}

		// Token: 0x04005FCA RID: 24522
		private const string IsOAuthRequestVariableName = "IsOAuthRequest";

		// Token: 0x04005FCB RID: 24523
		private const string IdentityTypeVariableName = "OAuthIdentityType";

		// Token: 0x04005FCC RID: 24524
		private const string TokenTypeVariableName = "OAuthTokenType";

		// Token: 0x04005FCD RID: 24525
		internal const string IsAuthenticatedOAuthRequestVariableName = "IsAuthenticatedOAuth";
	}
}
