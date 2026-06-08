using System;
using System.Collections.Specialized;
using System.Globalization;
using System.Net;
using System.Security.Permissions;
using System.Threading;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.IdentityModel;
using Microsoft.SharePoint.IdentityModel.OAuth2;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002147 RID: 8519
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public static class SPWebRequest
	{
		// Token: 0x06014DAA RID: 85418 RVA: 0x00809648 File Offset: 0x00807848
		public static WebRequest SafeCreate(Uri requestUri, SPContext context)
		{
			return SPWebRequest.SafeCreate(requestUri, context, typeof(Exception), "unknown");
		}

		// Token: 0x06014DAB RID: 85419 RVA: 0x00809660 File Offset: 0x00807860
		internal static WebRequest SafeCreate(Uri requestUri, SPContext context, Type callingType, string callingInstanceTag)
		{
			SPWebRequest.VerifyInputArguments(requestUri, context, callingType, callingInstanceTag);
			SPWebRequest.PreventLoopback(requestUri, context, callingType, callingInstanceTag);
			return SPWebRequest.SafeCreateWithoutContext(requestUri, context.Web, callingType, callingInstanceTag);
		}

		// Token: 0x06014DAC RID: 85420 RVA: 0x00809682 File Offset: 0x00807882
		public static WebRequest SafeCreateForMSFTHost(Uri requestUri, SPContext context, Type callingType = null, string callingInstanceTag = "unknown")
		{
			if (callingType == null)
			{
				callingType = typeof(Exception);
			}
			SPWebRequest.VerifyInputArguments(requestUri, context, callingType, callingInstanceTag);
			SPWebRequest.PreventLoopback(requestUri, context, callingType, callingInstanceTag);
			return SPWebRequest.SafeCreateWithoutContext(requestUri, context.Web, callingType, callingInstanceTag, false);
		}

		// Token: 0x06014DAD RID: 85421 RVA: 0x008096BC File Offset: 0x008078BC
		internal static HttpWebRequest SafeCreateXGeo(Uri requestUri, SPContext context, Type callingType, string callingInstanceTag, HttpRequest incomingRequest, bool preventLoopback = true)
		{
			ULS.SendTraceTag(36739156U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Creating multi-geo request to {0}", new object[] { requestUri.OriginalString });
			SPWebRequest.VerifyInputArguments(requestUri, context, callingType, callingInstanceTag);
			if (preventLoopback)
			{
				SPWebRequest.PreventLoopback(requestUri, context, callingType, callingInstanceTag);
			}
			HttpWebRequest httpWebRequest = (HttpWebRequest)SPWebRequest.SafeCreateWithoutContext(requestUri, context.Web, callingType, callingInstanceTag, false);
			httpWebRequest.Accept = ((incomingRequest.AcceptTypes != null && incomingRequest.AcceptTypes.Length > 0) ? string.Join(";", incomingRequest.AcceptTypes) : null);
			httpWebRequest.AllowAutoRedirect = true;
			httpWebRequest.ContentType = incomingRequest.ContentType;
			httpWebRequest.Credentials = SPOAuth2BearerCredentials.Create(SPIdentityContext.Current);
			httpWebRequest.Method = incomingRequest.HttpMethod;
			httpWebRequest.PreAuthenticate = true;
			httpWebRequest.Timeout = 180000;
			httpWebRequest.UserAgent = incomingRequest.UserAgent;
			httpWebRequest.ContentLength = 0L;
			httpWebRequest.Headers.Add(HttpRequestHeader.Authorization, "Bearer");
			httpWebRequest.Headers["client-request-id"] = ULS.CorrelationGetVisibleID().ToString();
			if (incomingRequest.Headers["If-Match"] != null)
			{
				httpWebRequest.Headers.Add(HttpRequestHeader.IfMatch, incomingRequest.Headers["If-Match"]);
			}
			if (incomingRequest.Headers["X-HTTP-Method"] != null)
			{
				httpWebRequest.Headers.Add("X-HTTP-Method", incomingRequest.Headers["X-HTTP-Method"]);
			}
			return httpWebRequest;
		}

		// Token: 0x06014DAE RID: 85422 RVA: 0x00809840 File Offset: 0x00807A40
		private static void VerifyInputArguments(Uri requestUri, SPContext context, Type callingType, string callingInstanceTag)
		{
			if (!requestUri.IsAbsoluteUri)
			{
				SPUtility.ThrowSPExceptionWithTraceTag(2367692U, ULSCat.msoulscat_WSS_General, "WebRequestUriNotAbsolute", new object[] { requestUri.ToString() });
			}
			if (context == null)
			{
				context = SPContext.Current;
			}
			string text = null;
			if (context == null)
			{
				text = "context";
			}
			else if (context.HttpRequestContext == null)
			{
				text = "context.HttpRequestContext";
			}
			else if (context.HttpRequestContext.Request == null)
			{
				text = "context.HttpRequestContext.Request";
			}
			else if (context.HttpRequestContext.Request.Headers == null)
			{
				text = "context.HttpRequestContext.Request.Headers";
			}
			if (!string.IsNullOrEmpty(text))
			{
				SPUtility.ThrowSPExceptionWithTraceTag(2367693U, ULSCat.msoulscat_WSS_General, "WebRequestContextNull", new object[] { text });
			}
		}

		// Token: 0x06014DAF RID: 85423 RVA: 0x008098F6 File Offset: 0x00807AF6
		internal static WebRequest SafeCreateWithoutContext(Uri requestUri, SPWeb web, Type callingType, string callingInstanceTag)
		{
			return SPWebRequest.SafeCreateWithoutContext(requestUri, web, callingType, callingInstanceTag, true);
		}

		// Token: 0x06014DB0 RID: 85424 RVA: 0x00809904 File Offset: 0x00807B04
		internal static WebRequest SafeCreateWithoutContext(Uri requestUri, SPWeb web, Type callingType, string callingInstanceTag, bool preventIntranetCalls)
		{
			Verify.ArgumentNotNullTag(2367689U, ULSCat.msoulscat_WSS_General, requestUri, "requestUri");
			Verify.ArgumentNotNullTag(24524829U, ULSCat.msoulscat_WSS_General, web, "web");
			Verify.ArgumentNotNullTag(2367690U, ULSCat.msoulscat_WSS_General, callingType, "callingType");
			Verify.ArgumentNotNullTag(2367691U, ULSCat.msoulscat_WSS_General, callingInstanceTag, "callingInstanceTag");
			string text = SPWebRequest.CreateSharePointMarkValue(requestUri, web.Site.SiteSubscription, callingType, callingInstanceTag);
			string text2 = SPWebRequest.CreateAppContextLoggingValue(web);
			WebRequest webRequest = SPWebRequest.CreateWebRequest(requestUri);
			HttpWebRequest httpWebRequest = webRequest as HttpWebRequest;
			if (httpWebRequest == null)
			{
				ULS.SendTraceTag(2367688U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "[Outbound] [SPWebRequest] Non-http request created. Mark='{0}', App='{1}', TypeName='{2}', InstanceTag='{3}', OutboundUrl='{4}'.", new object[] { text, text2, callingType.FullName, callingInstanceTag, requestUri.AbsoluteUri });
				return webRequest;
			}
			if (preventIntranetCalls)
			{
				IPAddress ipaddress;
				SPWebRequest.PreventIntranetCalls(requestUri, web, text, text2, out ipaddress);
				if (ipaddress != null)
				{
					ULS.SendTraceTag(579347398U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Updating web request to point to ipAddress:{0}", new object[] { ipaddress.ToString() });
					string host = httpWebRequest.Host;
					webRequest = SPWebRequest.CreateWebRequest(new UriBuilder(requestUri.OriginalString)
					{
						Host = ipaddress.ToString()
					}.Uri);
					httpWebRequest = webRequest as HttpWebRequest;
					httpWebRequest.Host = host;
				}
			}
			httpWebRequest.Pipelined = false;
			SPWebRequest.AddMandatoryHttpHeaders(httpWebRequest, text);
			ULS.SendTraceTag(1340001U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "[Outbound] [SPWebRequest] Http request created. Mark='{0}', App='{1}', TypeName='{2}', InstanceTag='{3}', OutboundUrl='{4}'.", new object[] { text, text2, callingType.FullName, callingInstanceTag, requestUri.AbsoluteUri });
			return webRequest;
		}

		// Token: 0x06014DB1 RID: 85425 RVA: 0x00809AA8 File Offset: 0x00807CA8
		private static void PreventLoopback(Uri requestUri, SPContext context, Type callingType, string callingInstanceTag)
		{
			NameValueCollection headers = context.HttpRequestContext.Request.Headers;
			string text = headers.Get("X-SharePoint-Created-By");
			if (!string.IsNullOrEmpty(text))
			{
				ULS.SendTraceTag(2367694U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "[SPWebRequest] Denying an outbound request to prevent a loopback! Mark='{0}', TypeName='{1}', InstanceTag='{2}', OutboundUrl='{3}'", new object[] { text, callingType.FullName, callingInstanceTag, requestUri.AbsoluteUri });
				throw new SPException(SPResource.GetString("WebRequestDeniedLoopback", new object[0]));
			}
		}

		// Token: 0x06014DB2 RID: 85426 RVA: 0x00809B28 File Offset: 0x00807D28
		private static string CreateSharePointMarkValue(Uri requestUri, SPSiteSubscription siteSubscription, Type callingType, string callingInstanceTag)
		{
			SPMonitoredScope spmonitoredScope = SPMonitoredScope.Current;
			string text = ((spmonitoredScope != null) ? ("C" + spmonitoredScope.Id.ToString()) : ("T" + Thread.CurrentThread.ManagedThreadId.ToString(CultureInfo.InvariantCulture)));
			if (siteSubscription != null)
			{
				SPSiteSubscriptionIdentifier id = siteSubscription.Id;
				if (id != null)
				{
					text = text + "/S" + id.Id.ToString();
				}
			}
			ULS.SendTraceTag(2367695U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "[SPWebRequest] Outbound request will be marked as SharePoint-created. Mark='{0}', TypeName='{1}', InstanceTag='{2}', OutboundUrl='{3}'", new object[] { text, callingType.FullName, callingInstanceTag, requestUri.AbsoluteUri });
			return text;
		}

		// Token: 0x06014DB3 RID: 85427 RVA: 0x00809BF4 File Offset: 0x00807DF4
		private static string CreateAppContextLoggingValue(SPWeb web)
		{
			if (web != null && web.IsAppWeb)
			{
				SPAppInstance appInstanceForAppWeb = SPAppCatalog.GetAppInstanceForAppWeb(web);
				Guid id = appInstanceForAppWeb.Id;
				Guid productId = appInstanceForAppWeb.App.ProductId;
				return string.Format(CultureInfo.InvariantCulture, "I{0}/P{1}", new object[] { id, productId });
			}
			return "None";
		}

		// Token: 0x06014DB4 RID: 85428 RVA: 0x00809C58 File Offset: 0x00807E58
		private static WebRequest CreateWebRequest(Uri requestUri)
		{
			WebRequest webRequest;
			try
			{
				webRequest = WebRequest.Create(requestUri);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1339999U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "[SPWebRequest] An exception has occurred while trying to create a WebRequest based on the input requestUri '{0}'. The exception is {1}.", new object[]
				{
					requestUri.ToString(),
					ex.ToString()
				});
				throw;
			}
			return webRequest;
		}

		// Token: 0x06014DB5 RID: 85429 RVA: 0x00809CB4 File Offset: 0x00807EB4
		private static void AddMandatoryHttpHeaders(HttpWebRequest httpWebRequest, string sharePointMarkValue)
		{
			httpWebRequest.Headers.Add("X-SharePoint-Created-By", sharePointMarkValue);
			httpWebRequest.AutomaticDecompression = DecompressionMethods.None;
			httpWebRequest.AllowAutoRedirect = false;
		}

		// Token: 0x06014DB6 RID: 85430 RVA: 0x00809CD8 File Offset: 0x00807ED8
		private static void PreventIntranetCalls(Uri requestUri, SPWeb web, string sharePointMarkValue, string appContextLoggingValue)
		{
			IPAddress ipaddress;
			SPWebRequest.PreventIntranetCalls(requestUri, web, sharePointMarkValue, appContextLoggingValue, out ipaddress);
		}

		// Token: 0x06014DB7 RID: 85431 RVA: 0x00809CF0 File Offset: 0x00807EF0
		private static void PreventIntranetCalls(Uri requestUri, SPWeb web, string sharePointMarkValue, string appContextLoggingValue, out IPAddress ipAddress)
		{
			ipAddress = null;
			string absoluteUri = requestUri.AbsoluteUri;
			try
			{
				using (new SPSite(absoluteUri))
				{
					ULS.SendTraceTag(2367696U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "[SPWebRequest] Skipping intranet call prevention since the request is for content database. OutboundUrl='{0}'.", new object[] { absoluteUri });
					return;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1353733U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "[SPWebRequest] An exception occurred while checking whether the request is for content database. OutboundUrl='{0}', Exception={1}.", new object[]
				{
					absoluteUri,
					ex.ToString()
				});
			}
			bool flag = web != null && web.IsAppWeb;
			bool flag2;
			if (flag)
			{
				flag2 = SPUtility.DisableIntranetCallsFromApps;
			}
			else
			{
				flag2 = SPUtility.DisableIntranetCalls;
			}
			if (flag2 && CommonUtility.IsIntranetAddress(requestUri, out ipAddress))
			{
				ULS.SendTraceTag(1340000U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "[SPWebRequest] Preventing an intranet call. Mark='{0}', App='{1}', OutboundUrl='{2}'.", new object[] { sharePointMarkValue, appContextLoggingValue, absoluteUri });
				throw new SPException(SPResource.GetString("WebRequestRestrictedIntranetAccess", new object[] { absoluteUri }));
			}
		}

		// Token: 0x0400D940 RID: 55616
		private const string SharePointMark = "X-SharePoint-Created-By";

		// Token: 0x0400D941 RID: 55617
		private const string ClientRequestIdHeader = "client-request-id";
	}
}
