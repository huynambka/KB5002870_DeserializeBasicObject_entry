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

namespace Microsoft.SharePoint.Utilities;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public static class SPWebRequest
{
	private const string SharePointMark = "X-SharePoint-Created-By";

	private const string ClientRequestIdHeader = "client-request-id";

	public static WebRequest SafeCreate(Uri requestUri, SPContext context)
	{
		return SafeCreate(requestUri, context, typeof(Exception), "unknown");
	}

	internal static WebRequest SafeCreate(Uri requestUri, SPContext context, Type callingType, string callingInstanceTag)
	{
		VerifyInputArguments(requestUri, context, callingType, callingInstanceTag);
		PreventLoopback(requestUri, context, callingType, callingInstanceTag);
		return SafeCreateWithoutContext(requestUri, context.Web, callingType, callingInstanceTag);
	}

	public static WebRequest SafeCreateForMSFTHost(Uri requestUri, SPContext context, Type callingType = null, string callingInstanceTag = "unknown")
	{
		if (callingType == null)
		{
			callingType = typeof(Exception);
		}
		VerifyInputArguments(requestUri, context, callingType, callingInstanceTag);
		PreventLoopback(requestUri, context, callingType, callingInstanceTag);
		return SafeCreateWithoutContext(requestUri, context.Web, callingType, callingInstanceTag, preventIntranetCalls: false);
	}

	internal static HttpWebRequest SafeCreateXGeo(Uri requestUri, SPContext context, Type callingType, string callingInstanceTag, HttpRequest incomingRequest, bool preventLoopback = true)
	{
		ULS.SendTraceTag(36739156u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Creating multi-geo request to {0}", requestUri.OriginalString);
		VerifyInputArguments(requestUri, context, callingType, callingInstanceTag);
		if (preventLoopback)
		{
			PreventLoopback(requestUri, context, callingType, callingInstanceTag);
		}
		HttpWebRequest httpWebRequest = (HttpWebRequest)SafeCreateWithoutContext(requestUri, context.Web, callingType, callingInstanceTag, preventIntranetCalls: false);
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

	private static void VerifyInputArguments(Uri requestUri, SPContext context, Type callingType, string callingInstanceTag)
	{
		if (!requestUri.IsAbsoluteUri)
		{
			SPUtility.ThrowSPExceptionWithTraceTag(2367692u, ULSCat.msoulscat_WSS_General, "WebRequestUriNotAbsolute", requestUri.ToString());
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
			SPUtility.ThrowSPExceptionWithTraceTag(2367693u, ULSCat.msoulscat_WSS_General, "WebRequestContextNull", text);
		}
	}

	internal static WebRequest SafeCreateWithoutContext(Uri requestUri, SPWeb web, Type callingType, string callingInstanceTag)
	{
		return SafeCreateWithoutContext(requestUri, web, callingType, callingInstanceTag, preventIntranetCalls: true);
	}

	internal static WebRequest SafeCreateWithoutContext(Uri requestUri, SPWeb web, Type callingType, string callingInstanceTag, bool preventIntranetCalls)
	{
		Verify.ArgumentNotNullTag(2367689u, ULSCat.msoulscat_WSS_General, requestUri, "requestUri");
		Verify.ArgumentNotNullTag(24524829u, ULSCat.msoulscat_WSS_General, web, "web");
		Verify.ArgumentNotNullTag(2367690u, ULSCat.msoulscat_WSS_General, callingType, "callingType");
		Verify.ArgumentNotNullTag(2367691u, ULSCat.msoulscat_WSS_General, callingInstanceTag, "callingInstanceTag");
		string text = CreateSharePointMarkValue(requestUri, web.Site.SiteSubscription, callingType, callingInstanceTag);
		string text2 = CreateAppContextLoggingValue(web);
		WebRequest webRequest = CreateWebRequest(requestUri);
		HttpWebRequest httpWebRequest = webRequest as HttpWebRequest;
		if (httpWebRequest == null)
		{
			ULS.SendTraceTag(2367688u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "[Outbound] [SPWebRequest] Non-http request created. Mark='{0}', App='{1}', TypeName='{2}', InstanceTag='{3}', OutboundUrl='{4}'.", text, text2, callingType.FullName, callingInstanceTag, requestUri.AbsoluteUri);
			return webRequest;
		}
		if (preventIntranetCalls)
		{
			PreventIntranetCalls(requestUri, web, text, text2, out var ipAddress);
			if (ipAddress != null)
			{
				ULS.SendTraceTag(579347398u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Updating web request to point to ipAddress:{0}", ipAddress.ToString());
				string host = httpWebRequest.Host;
				UriBuilder uriBuilder = new UriBuilder(requestUri.OriginalString);
				uriBuilder.Host = ipAddress.ToString();
				webRequest = CreateWebRequest(uriBuilder.Uri);
				httpWebRequest = webRequest as HttpWebRequest;
				httpWebRequest.Host = host;
			}
		}
		httpWebRequest.Pipelined = false;
		AddMandatoryHttpHeaders(httpWebRequest, text);
		ULS.SendTraceTag(1340001u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "[Outbound] [SPWebRequest] Http request created. Mark='{0}', App='{1}', TypeName='{2}', InstanceTag='{3}', OutboundUrl='{4}'.", text, text2, callingType.FullName, callingInstanceTag, requestUri.AbsoluteUri);
		return webRequest;
	}

	private static void PreventLoopback(Uri requestUri, SPContext context, Type callingType, string callingInstanceTag)
	{
		NameValueCollection headers = context.HttpRequestContext.Request.Headers;
		string text = headers.Get("X-SharePoint-Created-By");
		if (!string.IsNullOrEmpty(text))
		{
			ULS.SendTraceTag(2367694u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "[SPWebRequest] Denying an outbound request to prevent a loopback! Mark='{0}', TypeName='{1}', InstanceTag='{2}', OutboundUrl='{3}'", text, callingType.FullName, callingInstanceTag, requestUri.AbsoluteUri);
			throw new SPException(SPResource.GetString("WebRequestDeniedLoopback"));
		}
	}

	private static string CreateSharePointMarkValue(Uri requestUri, SPSiteSubscription siteSubscription, Type callingType, string callingInstanceTag)
	{
		SPMonitoredScope current = SPMonitoredScope.Current;
		string text = ((current != null) ? ("C" + current.Id.ToString()) : ("T" + Thread.CurrentThread.ManagedThreadId.ToString(CultureInfo.InvariantCulture)));
		if (siteSubscription != null)
		{
			SPSiteSubscriptionIdentifier id = siteSubscription.Id;
			if (id != null)
			{
				text = text + "/S" + id.Id.ToString();
			}
		}
		ULS.SendTraceTag(2367695u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "[SPWebRequest] Outbound request will be marked as SharePoint-created. Mark='{0}', TypeName='{1}', InstanceTag='{2}', OutboundUrl='{3}'", text, callingType.FullName, callingInstanceTag, requestUri.AbsoluteUri);
		return text;
	}

	private static string CreateAppContextLoggingValue(SPWeb web)
	{
		if (web != null && web.IsAppWeb)
		{
			SPAppInstance appInstanceForAppWeb = SPAppCatalog.GetAppInstanceForAppWeb(web);
			Guid id = appInstanceForAppWeb.Id;
			Guid productId = appInstanceForAppWeb.App.ProductId;
			return string.Format(CultureInfo.InvariantCulture, "I{0}/P{1}", new object[2] { id, productId });
		}
		return "None";
	}

	private static WebRequest CreateWebRequest(Uri requestUri)
	{
		try
		{
			return WebRequest.Create(requestUri);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1339999u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "[SPWebRequest] An exception has occurred while trying to create a WebRequest based on the input requestUri '{0}'. The exception is {1}.", requestUri.ToString(), ex.ToString());
			throw;
		}
	}

	private static void AddMandatoryHttpHeaders(HttpWebRequest httpWebRequest, string sharePointMarkValue)
	{
		httpWebRequest.Headers.Add("X-SharePoint-Created-By", sharePointMarkValue);
		httpWebRequest.AutomaticDecompression = DecompressionMethods.None;
		httpWebRequest.AllowAutoRedirect = false;
	}

	private static void PreventIntranetCalls(Uri requestUri, SPWeb web, string sharePointMarkValue, string appContextLoggingValue)
	{
		PreventIntranetCalls(requestUri, web, sharePointMarkValue, appContextLoggingValue, out var _);
	}

	private static void PreventIntranetCalls(Uri requestUri, SPWeb web, string sharePointMarkValue, string appContextLoggingValue, out IPAddress ipAddress)
	{
		ipAddress = null;
		string absoluteUri = requestUri.AbsoluteUri;
		try
		{
			using (new SPSite(absoluteUri))
			{
				ULS.SendTraceTag(2367696u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "[SPWebRequest] Skipping intranet call prevention since the request is for content database. OutboundUrl='{0}'.", absoluteUri);
				return;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1353733u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "[SPWebRequest] An exception occurred while checking whether the request is for content database. OutboundUrl='{0}', Exception={1}.", absoluteUri, ex.ToString());
		}
		bool flag = ((web == null || !web.IsAppWeb) ? SPUtility.DisableIntranetCalls : SPUtility.DisableIntranetCallsFromApps);
		if (flag && CommonUtility.IsIntranetAddress(requestUri, out ipAddress))
		{
			ULS.SendTraceTag(1340000u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "[SPWebRequest] Preventing an intranet call. Mark='{0}', App='{1}', OutboundUrl='{2}'.", sharePointMarkValue, appContextLoggingValue, absoluteUri);
			throw new SPException(SPResource.GetString("WebRequestRestrictedIntranetAccess", absoluteUri));
		}
	}
}
