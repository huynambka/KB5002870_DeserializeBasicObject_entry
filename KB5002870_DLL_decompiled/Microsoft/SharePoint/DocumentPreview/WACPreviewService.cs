using System;
using System.Globalization;
using System.IO;
using System.Net;
using System.Web;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.DocumentPreview;

internal class WACPreviewService : IRemotePreviewService
{
	private const string ULSPrefix = "WACPreviewService::";

	internal const string CorrelationIdHeaderName = "X-CorrelationId";

	private const int MaxWACResponseLength = 524288;

	protected const int WACResponseTimeout = 10000;

	public SPChunkedStream GetPreview(HttpContext httpContext, SPFile spFile, out string mimeType, params string[] args)
	{
		ULS.SendTraceTag(4544020u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "WACPreviewService::Querying WAC for preview of a file: {0}", "<PII spFile.Url>");
		int contentLength;
		using Stream stream = GetWACResponseStream(httpContext, spFile, out contentLength, out mimeType, args);
		if (stream == null)
		{
			ULS.SendTraceTag(4544025u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "WACPreviewService::Null response stream from WAC");
			return null;
		}
		ULS.SendTraceTag(4571218u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "WACPreviewService::Reading WAC response stream: {0} bytes", contentLength);
		if (contentLength > 524288)
		{
			ULS.SendTraceTag(4544026u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "WACPreviewService::Ignoring WAC response because of the too big length:{0}", contentLength);
			return null;
		}
		SPChunkedStream sPChunkedStream = new SPChunkedStream(contentLength);
		stream.CopyTo(sPChunkedStream);
		return sPChunkedStream;
	}

	protected virtual Stream GetWACResponseStream(HttpContext httpContext, SPFile spFile, out int contentLength, out string mimeType, params string[] args)
	{
		return DoGetWacResponseStream(httpContext, spFile, SPWOPIAction.ImagePreview, string.Empty, out contentLength, out mimeType);
	}

	internal static Stream DoGetWacResponseStream(HttpContext httpContext, SPFile spFile, SPWOPIAction wopiAction, string extraUrlQueryString, out int contentLength, out string mimeType)
	{
		SPContext context = SPContext.GetContext(httpContext);
		SPWOPIAction requestedAction = wopiAction;
		SPWeb web = spFile.Web;
		object spPrimeObject = spFile;
		SPWOPIHost.GetWOPITargetInternal(context.HttpRequestContext, web, ref spPrimeObject, ref requestedAction, context.RegionalSettings, string.Empty, out var wopiAppUrl, out var _, out var wopiAccessToken, out var wopiAccessTokenTtl, out var _, out var _);
		string uriString = string.Format(CultureInfo.InvariantCulture, "{0}&{1}={2}&{3}={4}" + extraUrlQueryString, wopiAppUrl, "access_token", SPHttpUtility.UrlKeyValueEncode(wopiAccessToken), "access_token_ttl", wopiAccessTokenTtl);
		Uri endpointUrl;
		try
		{
			endpointUrl = new Uri(uriString);
		}
		catch (Exception innerException)
		{
			ULS.SendTraceTag(4544021u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "WACPreviewService::Creating WAC url failed, url:{0}", "<PII endpoint>");
			throw new RemotePreviewServiceException(innerException);
		}
		ULS.SendTraceTag(5309269u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "WACPreviewService::Creating a request to WAC at:{0}", "<PII endpointUrl.AbsoluteUri>");
		return ReadWACResponseStream(endpointUrl, context, out contentLength, out mimeType);
	}

	internal static Stream ReadWACResponseStream(Uri endpointUrl, SPContext spContext, out int contentLength, out string mimeType)
	{
		WebRequest webRequest = SPWebRequest.SafeCreate(endpointUrl, spContext);
		webRequest.Headers["X-CorrelationId"] = ULS.CorrelationGet().ToString();
		webRequest.Timeout = 10000;
		ULS.SendTraceTag(4544023u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "WACPreviewService::Sending request to the WAC endpoint at {0}", "<PII request.RequestUri>");
		try
		{
			WebResponse response = webRequest.GetResponse();
			contentLength = (int)response.ContentLength;
			mimeType = response.ContentType;
			HttpWebResponse httpWebResponse = response as HttpWebResponse;
			CheckWACResponseStatus(httpWebResponse);
			return response.GetResponseStream();
		}
		catch (WebException ex)
		{
			ULS.SendTraceTag(6034114u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "WACPreviewService:: WACs message: {0}.\nWebException querying WAC: {1}.", (ex.Response != null && ex.Response.Headers != null) ? ex.Response.Headers["X-XLSMsgId"] : "<null>", ex.GetType());
			throw new RemotePreviewServiceException(ex);
		}
	}

	internal static void CheckWACResponseStatus(HttpWebResponse httpWebResponse)
	{
		if (httpWebResponse != null)
		{
			HttpStatusCode statusCode = httpWebResponse.StatusCode;
			ULS.SendTraceTag(7697305u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "WACPreviewService::WAC returned {0}.", statusCode);
			if (statusCode.Equals(HttpStatusCode.Accepted))
			{
				throw new RemotePreviewServiceBadGatewayException(new Exception("WAC returned 202"));
			}
		}
	}
}
