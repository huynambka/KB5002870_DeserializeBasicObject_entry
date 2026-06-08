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

namespace Microsoft.SharePoint.ApplicationServices;

internal static class SPApplicationRequestHelper
{
	private const string IsOAuthRequestVariableName = "IsOAuthRequest";

	private const string IdentityTypeVariableName = "OAuthIdentityType";

	private const string TokenTypeVariableName = "OAuthTokenType";

	internal const string IsAuthenticatedOAuthRequestVariableName = "IsAuthenticatedOAuth";

	public static bool IsOAuthRequest(HttpContextBase context)
	{
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		string value = context.Request.ServerVariables["IsOAuthRequest"];
		if (string.IsNullOrWhiteSpace(value))
		{
			return false;
		}
		return true;
	}

	public static bool IsOAuthRequest(HttpContext context)
	{
		return IsOAuthRequest(new HttpContextWrapper(context));
	}

	public static void SetIsOAuthRequest(HttpRequest request)
	{
		if (request == null)
		{
			throw new ArgumentNullException("request");
		}
		request.ServerVariables["IsOAuthRequest"] = true.ToString();
	}

	public static void SetIsAuthenticatedOAuthRequest(HttpRequest request)
	{
		if (request == null || request.ServerVariables == null)
		{
			ULS.SendTraceTag(538474381u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "The HTTP context's ServerVariables is null. Not setting IsAuthenticatedOAuth header.");
		}
		else
		{
			request.ServerVariables["IsAuthenticatedOAuth"] = true.ToString();
		}
	}

	public static bool IsAuthenticatedOAuthRequest(HttpRequest request)
	{
		if (request == null || request.ServerVariables == null)
		{
			ULS.SendTraceTag(538474380u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.High, "The HttpRequest is null or its ServerVariables are null");
			return false;
		}
		string value = request.ServerVariables["IsAuthenticatedOAuth"];
		return !string.IsNullOrWhiteSpace(value);
	}

	public static bool ShouldBypassFormDigestValidationForOAuth(HttpContext context)
	{
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		bool result = false;
		if (IsOAuthRequest(context))
		{
			if (!IsAuthenticatedOAuthRequest(context?.Request))
			{
				ULS.SendTraceTag(538474379u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Encountered empty or invalid OAuth token on request. Do not bypass FormDigest for OAuth.");
			}
			else
			{
				result = true;
			}
		}
		return result;
	}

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
		if (!int.TryParse(text, out var result))
		{
			throw new InvalidOperationException("");
		}
		return (SPIncomingOAuthIdentityType)result;
	}

	public static void SetIncomingOAuthIdentityType(HttpRequest request, SPIncomingOAuthIdentityType identityType)
	{
		if (request == null)
		{
			throw new ArgumentNullException("request");
		}
		NameValueCollection serverVariables = request.ServerVariables;
		int num = (int)identityType;
		serverVariables["OAuthIdentityType"] = num.ToString(CultureInfo.InvariantCulture);
	}

	public static SPIncomingTokenType IncomingOAuthTokenType(HttpContext context)
	{
		SPArgumentHelper.LogAndThrowOnInvalid(TaggingUtilities.ReserveTag(18483332u), ULSCat.msoulscat_WSS_ApplicationAuthentication, "context", context);
		string text = context.Request.ServerVariables["OAuthTokenType"];
		if (string.IsNullOrWhiteSpace(text))
		{
			return SPIncomingTokenType.None;
		}
		if (!int.TryParse(text, out var result))
		{
			ULS.SendTraceTag(18483333u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "Invalid token type: {0}", text);
			throw new InvalidOperationException("Invalid token type");
		}
		return (SPIncomingTokenType)result;
	}

	public static void SetIncomingOAuthTokenType(HttpRequest request, SPIncomingTokenType tokenType)
	{
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(18483334u), ULSCat.msoulscat_WSS_ApplicationAuthentication, "request", request);
		NameValueCollection serverVariables = request.ServerVariables;
		int num = (int)tokenType;
		serverVariables["OAuthTokenType"] = num.ToString(CultureInfo.InvariantCulture);
	}

	public static bool IsApplicationRequest(HttpContext context)
	{
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		SPIncomingOAuthIdentityType sPIncomingOAuthIdentityType = IncomingOAuthIdentityType(context);
		if (IsOAuthRequest(context))
		{
			if (sPIncomingOAuthIdentityType != SPIncomingOAuthIdentityType.UserAndApplication)
			{
				return sPIncomingOAuthIdentityType == SPIncomingOAuthIdentityType.ApplicationOnly;
			}
			return true;
		}
		return false;
	}

	public static bool IsWorkflowRequest(HttpContext context)
	{
		if (context == null || context.Request == null)
		{
			return false;
		}
		if (IsApplicationRequest(context) && !string.IsNullOrEmpty(context.Request.Headers["client-request-id"]))
		{
			return !string.IsNullOrEmpty(context.Request.Headers["X-MS-WF-RequestorId"]);
		}
		return false;
	}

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

	public static bool IsBadgerHeader(string authorizationHeader)
	{
		if (string.IsNullOrWhiteSpace(authorizationHeader))
		{
			return false;
		}
		if (authorizationHeader.StartsWith(SPServerToServerProtocolConstants.BadgerAuthenticationType, StringComparison.OrdinalIgnoreCase))
		{
			return true;
		}
		return false;
	}

	public static bool IsOAuthHeader(string authorizationHeader)
	{
		if (string.IsNullOrWhiteSpace(authorizationHeader))
		{
			return false;
		}
		if (authorizationHeader.StartsWith("Bearer", StringComparison.OrdinalIgnoreCase))
		{
			return true;
		}
		return false;
	}

	internal static string GetAuthorizationHeader(HttpRequest request)
	{
		return request?.Headers[HttpRequestHeader.Authorization.ToString()];
	}
}
