using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Sharing;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint;

internal static class SPAnonymousResourceTallyCache
{
	private const string HttpMethodGet = "GET";

	private static readonly string[] pageViewExtensions = new string[2] { ".aspx", ".html" };

	private static readonly string[] reservedNames = new string[5] { "_layouts/", "_vti_bin/", "_api/", "_catalogs/", "_forms/" };

	internal static string GetIdentityFromContext(HttpContext context)
	{
		string result = null;
		if (context != null && IsUserAnonymous(context.User))
		{
			result = GetSiteName(context);
		}
		return result;
	}

	internal static void ApplyToThread(HttpContext context)
	{
		string identityFromContext = GetIdentityFromContext(context);
		if (identityFromContext != null)
		{
			SPWebApplication contextWebApplication = SPControl.GetContextWebApplication(context);
			if (contextWebApplication != null)
			{
				SPAnonymousResourceTrackingSettings anonymousResourceTrackingSettingsCore = contextWebApplication.AnonymousResourceTrackingSettingsCore;
				anonymousResourceTrackingSettingsCore.Cache?.ApplyToThread(identityFromContext);
			}
		}
	}

	private static bool IsUserAnonymous(IPrincipal user)
	{
		if (user != null)
		{
			IIdentity identity = user.Identity;
			if (identity != null && !identity.IsAuthenticated)
			{
				return true;
			}
			if (SPGuestSharingHandler.IsCurrentUserAnonymousGuest())
			{
				ULS.SendTraceTag(22648074u, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Verbose, "Apply AnonymousResourceTally for anonymous guests.");
				return true;
			}
		}
		return false;
	}

	private static string GetSiteName(HttpContext context)
	{
		return SPControl.GetContextSite(context)?.ID.ToString();
	}

	internal static bool IsAnonymousRequest(HttpContext context)
	{
		if (context != null)
		{
			HttpRequest request = context.Request;
			if (request != null && IsUserAnonymous(context.User))
			{
				if (SPKillSwitch.IsActivated(SPRequestModule.AnonymousEgressRefactorSignInPageKillSwitchId, "3/5/2018", "AnonymousEgressSigninPageIgnoreThrottling"))
				{
					string filePath = request.FilePath;
					if (!string.IsNullOrEmpty(filePath) && SPUtility.StsStartsWith(filePath, "/_layouts/") && SPUtility.StsEndsWith(filePath, "Authenticate.aspx"))
					{
						ULS.SendTraceTag(24171290u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Request ignored for AnonymousRequests SPResourceKind (sign-in page)");
						return false;
					}
				}
				else if (IsSigninPage(context))
				{
					ULS.SendTraceTag(36536604u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Request ignored for AnonymousRequests SPResourceKind (is sign-in page)");
					return false;
				}
				return true;
			}
		}
		return false;
	}

	internal static bool IsSigninPage(HttpContext context)
	{
		if (context != null)
		{
			HttpRequest request = context.Request;
			if (request != null)
			{
				string filePath = request.FilePath;
				if (!string.IsNullOrEmpty(filePath) && SPUtility.StsStartsWith(filePath, "/_layouts/") && SPUtility.StsEndsWith(filePath, "Authenticate.aspx"))
				{
					ULS.SendTraceTag(36536605u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Request is a sign-in page");
					return true;
				}
			}
		}
		return false;
	}

	internal static bool IsAnonymousPageViewRequest(HttpContext context)
	{
		if (context != null)
		{
			HttpRequest request = context.Request;
			if (request != null)
			{
				if (IsUserAnonymous(context.User) && IsHttpGetRequest(request.HttpMethod) && IsPageViewRequest(request.Url))
				{
					return !IsSystemPage(request.Url);
				}
				return false;
			}
		}
		return false;
	}

	private static bool IsHttpGetRequest(string httpMethod)
	{
		if (string.IsNullOrEmpty(httpMethod))
		{
			return false;
		}
		return "GET".Equals(httpMethod, StringComparison.OrdinalIgnoreCase);
	}

	private static bool IsPageViewRequest(Uri requestUrl)
	{
		if (requestUrl == null)
		{
			return false;
		}
		if (IsFriendlyUrlCandidate(requestUrl))
		{
			return true;
		}
		return pageViewExtensions.Any((string pageViewExtension) => requestUrl.AbsolutePath.TrimEnd('/').EndsWith(pageViewExtension));
	}

	private static bool IsFriendlyUrlCandidate(Uri url)
	{
		if (url == null)
		{
			return false;
		}
		IList<string> segments = url.Segments;
		if (segments.Count == 0)
		{
			return true;
		}
		if (segments[segments.Count - 1].IndexOf('.') >= 0)
		{
			return false;
		}
		return true;
	}

	private static bool IsSystemPage(Uri url)
	{
		if (url == null)
		{
			return false;
		}
		IList<string> segments = url.Segments;
		return reservedNames.Any((string reservedName) => segments.Any((string segment) => segment.Equals(reservedName, StringComparison.OrdinalIgnoreCase)));
	}
}
