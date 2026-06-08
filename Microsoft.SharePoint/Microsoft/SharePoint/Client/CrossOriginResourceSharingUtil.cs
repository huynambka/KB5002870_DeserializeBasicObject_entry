using System;
using System.Web;
using Microsoft.SharePoint.ApplicationServices;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Client
{
	// Token: 0x0200118E RID: 4494
	internal static class CrossOriginResourceSharingUtil
	{
		// Token: 0x0600B511 RID: 46353 RVA: 0x0048CE3C File Offset: 0x0048B03C
		private static void AddAccessControlHeaders(HttpResponseBase httpResponse)
		{
			if (httpResponse == null)
			{
				throw new ArgumentNullException("httpResponse");
			}
			ULS.SendTraceTag(6640474U, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.Medium, "Adding response headers to CORS request.");
			httpResponse.Headers.Set("Access-Control-Allow-Origin", "*");
			httpResponse.Headers.Set("Access-Control-Max-Age", "2592000");
			if (!SPKillSwitch.IsActivated(new Guid("AFB268A8-DF49-4B39-8486-BBFECA9D40E0"), "01/11/2017", "Add Access-Control-Expose-Headers header to allowed HTTP responses"))
			{
				if (!SPKillSwitch.IsActivated(new Guid("d154a432-e5e5-4bfb-a1a4-84d747cf7865"), "08/24/2017", "Add X-MoveState to Access-Control-Expose-Headers"))
				{
					httpResponse.Headers.Set("Access-Control-Expose-Headers", "SPRequestGuid, X-MoveState");
					return;
				}
				httpResponse.Headers.Set("Access-Control-Expose-Headers", "SPRequestGuid");
			}
		}

		// Token: 0x0600B512 RID: 46354 RVA: 0x0048CEF8 File Offset: 0x0048B0F8
		private static bool AreSameOrigin(Uri first, Uri second)
		{
			return first.Authority.Equals(second.Authority, StringComparison.InvariantCultureIgnoreCase);
		}

		// Token: 0x0600B513 RID: 46355 RVA: 0x0048CF0C File Offset: 0x0048B10C
		internal static bool IsCrossOriginResponse(HttpResponseBase response)
		{
			return response.Headers["Access-Control-Allow-Origin"] != null;
		}

		// Token: 0x0600B514 RID: 46356 RVA: 0x0048CF24 File Offset: 0x0048B124
		internal static bool IsCrossOriginRequest(HttpRequestBase request)
		{
			if (request == null)
			{
				throw new ArgumentNullException("request");
			}
			string text = request.Headers.Get("Origin");
			Uri uri;
			return Uri.TryCreate(text, UriKind.Absolute, out uri) && !CrossOriginResourceSharingUtil.AreSameOrigin(request.Url, uri);
		}

		// Token: 0x0600B515 RID: 46357 RVA: 0x0048CF6C File Offset: 0x0048B16C
		internal static bool IsPreflightRequest(HttpRequestBase request)
		{
			return request.HttpMethod.Equals("OPTIONS", StringComparison.InvariantCultureIgnoreCase) && !string.IsNullOrWhiteSpace(request.Headers.Get("Access-Control-Request-Method"));
		}

		// Token: 0x0600B516 RID: 46358 RVA: 0x0048CF9C File Offset: 0x0048B19C
		private static void ProcessPreflightRequest(HttpContextBase httpContext)
		{
			ULS.SendTraceTag(6640475U, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.Medium, "Processing CORS Preflight request.");
			httpContext.Response.Headers.Add("Access-Control-Allow-Methods", "GET, POST, PUT, DELETE, OPTIONS, HEAD, TRACE, CONNECT, PATCH, MERGE");
			string text = httpContext.Request.Headers.Get("Access-Control-Request-Headers");
			if (!string.IsNullOrWhiteSpace(text))
			{
				ULS.SendTraceTag(6640476U, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.Medium, "Headers : '{0}' have been request for CORS usage by the browser.", new object[] { text });
				httpContext.Response.Headers.Add("Access-Control-Allow-Headers", text);
			}
		}

		// Token: 0x0600B517 RID: 46359 RVA: 0x0048D02F File Offset: 0x0048B22F
		internal static bool ProcessCrossOriginRequest(HttpContextBase httpContext, bool doNotRequireOAuth = false)
		{
			if (httpContext == null)
			{
				throw new ArgumentNullException("httpContext");
			}
			return DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.CrossOriginResourceSharing, null, null) && CrossOriginResourceSharingUtil.ProcessCrossOriginRequestInternal(httpContext, doNotRequireOAuth);
		}

		// Token: 0x0600B518 RID: 46360 RVA: 0x0048D058 File Offset: 0x0048B258
		internal static bool ProcessCrossOriginRequestInternal(HttpContextBase httpContext, bool doNotRequireOAuth = false)
		{
			if (CrossOriginResourceSharingUtil.IsCrossOriginRequest(httpContext.Request))
			{
				ULS.SendTraceTag(6640477U, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.Medium, "Request is a Cross-Origin request. Origin is : '{0}'. Host is : {1}", new object[]
				{
					httpContext.Request.Headers.Get("Origin"),
					httpContext.Request.Url
				});
				CrossOriginResourceSharingUtil.AddAccessControlHeaders(httpContext.Response);
				if (CrossOriginResourceSharingUtil.IsPreflightRequest(httpContext.Request))
				{
					CrossOriginResourceSharingUtil.ProcessPreflightRequest(httpContext);
					return true;
				}
				if (!doNotRequireOAuth && SPUtilityInternal.IsUserAuthenticated && !SPApplicationRequestHelper.IsOAuthRequest(httpContext))
				{
					ULS.SendTraceTag(24756959U, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.Medium, "Request is a Cross-Origin request for a user that was not authenticated using OAuth. Returning 403");
					httpContext.Response.StatusCode = 403;
					httpContext.Response.StatusDescription = "Forbidden";
					return true;
				}
			}
			return false;
		}

		// Token: 0x04006755 RID: 26453
		private const string OriginHeaderName = "Origin";

		// Token: 0x04006756 RID: 26454
		private const string AllowOriginHeaderName = "Access-Control-Allow-Origin";

		// Token: 0x04006757 RID: 26455
		private const string AllowOriginHeaderDefaultValue = "*";

		// Token: 0x04006758 RID: 26456
		private const string MaxAgeHeaderName = "Access-Control-Max-Age";

		// Token: 0x04006759 RID: 26457
		private const string MaxAgeHeaderDefaultValue = "2592000";

		// Token: 0x0400675A RID: 26458
		private const string RequestHeadersHeaderName = "Access-Control-Request-Headers";

		// Token: 0x0400675B RID: 26459
		private const string AllowHeadersHeaderName = "Access-Control-Allow-Headers";

		// Token: 0x0400675C RID: 26460
		private const string ExposeHeadersHeaderName = "Access-Control-Expose-Headers";

		// Token: 0x0400675D RID: 26461
		private const string ExposeHeadersHeaderValue = "SPRequestGuid";

		// Token: 0x0400675E RID: 26462
		private const string ExposeHeadersHeaderValue2 = "SPRequestGuid, X-MoveState";

		// Token: 0x0400675F RID: 26463
		private const string RequestMethodHeaderName = "Access-Control-Request-Method";

		// Token: 0x04006760 RID: 26464
		private const string AllowMethodsHeaderName = "Access-Control-Allow-Methods";

		// Token: 0x04006761 RID: 26465
		private const string AllowMethodsHeaderDefaultValue = "GET, POST, PUT, DELETE, OPTIONS, HEAD, TRACE, CONNECT, PATCH, MERGE";
	}
}
