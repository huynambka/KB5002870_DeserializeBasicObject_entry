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

namespace Microsoft.SharePoint
{
	// Token: 0x02001DEC RID: 7660
	internal static class SPAnonymousResourceTallyCache
	{
		// Token: 0x06012EB0 RID: 77488 RVA: 0x007476C0 File Offset: 0x007458C0
		internal static string GetIdentityFromContext(HttpContext context)
		{
			string text = null;
			if (context != null && SPAnonymousResourceTallyCache.IsUserAnonymous(context.User))
			{
				text = SPAnonymousResourceTallyCache.GetSiteName(context);
			}
			return text;
		}

		// Token: 0x06012EB1 RID: 77489 RVA: 0x007476E8 File Offset: 0x007458E8
		internal static void ApplyToThread(HttpContext context)
		{
			string identityFromContext = SPAnonymousResourceTallyCache.GetIdentityFromContext(context);
			if (identityFromContext != null)
			{
				SPWebApplication contextWebApplication = SPControl.GetContextWebApplication(context);
				if (contextWebApplication != null)
				{
					SPAnonymousResourceTrackingSettings anonymousResourceTrackingSettingsCore = contextWebApplication.AnonymousResourceTrackingSettingsCore;
					SPResourceTallyCache<string> cache = anonymousResourceTrackingSettingsCore.Cache;
					if (cache != null)
					{
						cache.ApplyToThread(identityFromContext);
					}
				}
			}
		}

		// Token: 0x06012EB2 RID: 77490 RVA: 0x00747728 File Offset: 0x00745928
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
					ULS.SendTraceTag(22648074U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Verbose, "Apply AnonymousResourceTally for anonymous guests.");
					return true;
				}
			}
			return false;
		}

		// Token: 0x06012EB3 RID: 77491 RVA: 0x0074776C File Offset: 0x0074596C
		private static string GetSiteName(HttpContext context)
		{
			SPSite contextSite = SPControl.GetContextSite(context);
			if (contextSite != null)
			{
				return contextSite.ID.ToString();
			}
			return null;
		}

		// Token: 0x06012EB4 RID: 77492 RVA: 0x0074779C File Offset: 0x0074599C
		internal static bool IsAnonymousRequest(HttpContext context)
		{
			if (context != null)
			{
				HttpRequest request = context.Request;
				if (request != null && SPAnonymousResourceTallyCache.IsUserAnonymous(context.User))
				{
					if (SPKillSwitch.IsActivated(SPRequestModule.AnonymousEgressRefactorSignInPageKillSwitchId, "3/5/2018", "AnonymousEgressSigninPageIgnoreThrottling"))
					{
						string filePath = request.FilePath;
						if (!string.IsNullOrEmpty(filePath) && SPUtility.StsStartsWith(filePath, "/_layouts/") && SPUtility.StsEndsWith(filePath, "Authenticate.aspx"))
						{
							ULS.SendTraceTag(24171290U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Request ignored for AnonymousRequests SPResourceKind (sign-in page)");
							return false;
						}
					}
					else if (SPAnonymousResourceTallyCache.IsSigninPage(context))
					{
						ULS.SendTraceTag(36536604U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Request ignored for AnonymousRequests SPResourceKind (is sign-in page)");
						return false;
					}
					return true;
				}
			}
			return false;
		}

		// Token: 0x06012EB5 RID: 77493 RVA: 0x00747844 File Offset: 0x00745A44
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
						ULS.SendTraceTag(36536605U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Request is a sign-in page");
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x06012EB6 RID: 77494 RVA: 0x007478A0 File Offset: 0x00745AA0
		internal static bool IsAnonymousPageViewRequest(HttpContext context)
		{
			if (context != null)
			{
				HttpRequest request = context.Request;
				if (request != null)
				{
					return SPAnonymousResourceTallyCache.IsUserAnonymous(context.User) && SPAnonymousResourceTallyCache.IsHttpGetRequest(request.HttpMethod) && SPAnonymousResourceTallyCache.IsPageViewRequest(request.Url) && !SPAnonymousResourceTallyCache.IsSystemPage(request.Url);
				}
			}
			return false;
		}

		// Token: 0x06012EB7 RID: 77495 RVA: 0x007478F3 File Offset: 0x00745AF3
		private static bool IsHttpGetRequest(string httpMethod)
		{
			return !string.IsNullOrEmpty(httpMethod) && "GET".Equals(httpMethod, StringComparison.OrdinalIgnoreCase);
		}

		// Token: 0x06012EB8 RID: 77496 RVA: 0x00747944 File Offset: 0x00745B44
		private static bool IsPageViewRequest(Uri requestUrl)
		{
			return !(requestUrl == null) && (SPAnonymousResourceTallyCache.IsFriendlyUrlCandidate(requestUrl) || SPAnonymousResourceTallyCache.pageViewExtensions.Any<string>((string pageViewExtension) => requestUrl.AbsolutePath.TrimEnd(new char[] { '/' }).EndsWith(pageViewExtension)));
		}

		// Token: 0x06012EB9 RID: 77497 RVA: 0x00747994 File Offset: 0x00745B94
		private static bool IsFriendlyUrlCandidate(Uri url)
		{
			if (url == null)
			{
				return false;
			}
			IList<string> segments = url.Segments;
			return segments.Count == 0 || segments[segments.Count - 1].IndexOf('.') < 0;
		}

		// Token: 0x06012EBA RID: 77498 RVA: 0x00747A30 File Offset: 0x00745C30
		private static bool IsSystemPage(Uri url)
		{
			if (url == null)
			{
				return false;
			}
			IList<string> segments = url.Segments;
			return SPAnonymousResourceTallyCache.reservedNames.Any<string>((string reservedName) => segments.Any<string>((string segment) => segment.Equals(reservedName, StringComparison.OrdinalIgnoreCase)));
		}

		// Token: 0x0400C655 RID: 50773
		private const string HttpMethodGet = "GET";

		// Token: 0x0400C656 RID: 50774
		private static readonly string[] pageViewExtensions = new string[] { ".aspx", ".html" };

		// Token: 0x0400C657 RID: 50775
		private static readonly string[] reservedNames = new string[] { "_layouts/", "_vti_bin/", "_api/", "_catalogs/", "_forms/" };
	}
}
