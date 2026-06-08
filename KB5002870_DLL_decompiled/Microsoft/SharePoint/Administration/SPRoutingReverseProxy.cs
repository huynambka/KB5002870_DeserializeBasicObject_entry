using System;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.Security;
using System.Web;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

internal static class SPRoutingReverseProxy
{
	private const string c_SharePointRoutedHeaderPrefix = "SPRouted_";

	private const string c_DisableDynamicCompression = "IIS_EnableDynamicCompression";

	private const int c_DefaultHttpPort = 80;

	private const int c_DefaultHttpsPort = 443;

	private const string c_ConnectionHeaderValue = "Connection";

	private const string c_ExpectHeaderValue = "Expect";

	private const string c_ExpectHeader100ContinueValue = "100-continue";

	private const string c_ConnectionKeepAliveHeaderValue = "Keep-Alive";

	private const string c_ConnectionCloseHeaderValue = "Close";

	private const string c_FrontEndHttpsHeaderOnValue = "on";

	private const string c_CacheControlHeaderKey = "Cache-Control";

	private const string c_ProxyConnectionHeaderKey = "Proxy-Connection";

	private const string c_XPoweredByHeaderKey = "X-Powered-By";

	private const string c_XForwardedForHeaderKey = "X-Forwarded-For";

	private const string c_ContentLocationHeaderKey = "Content-Location";

	private const string c_IfModifiedSinceHeaderKey = "If-Modified-Since";

	private const string c_SetCookieHeaderKey = "Set-Cookie";

	private const string c_FrontEndHttpsHeaderKey = "FRONT-END-HTTPS";

	private const string c_RangeHeaderKey = "Range";

	private const string c_XFdClientIpHeaderKey = "X-FD-ClientIP";

	internal const string c_WwwAuthenticateHeaderKey = "WWW-Authenticate";

	private static WebHeaderCollection s_RestrictedRequestHeaders;

	private static WebHeaderCollection s_RestrictedResponseHeaders;

	private static ConcurrentQueue<byte[]> s_WriterBlobs = new ConcurrentQueue<byte[]>();

	private static WebHeaderCollection RestrictedRequestHeaders
	{
		get
		{
			if (s_RestrictedRequestHeaders == null)
			{
				WebHeaderCollection webHeaderCollection = new WebHeaderCollection();
				webHeaderCollection[HttpRequestHeader.Accept] = "true";
				webHeaderCollection[HttpRequestHeader.Connection] = "true";
				webHeaderCollection[HttpRequestHeader.ContentLength] = "true";
				webHeaderCollection[HttpRequestHeader.ContentType] = "true";
				webHeaderCollection[HttpRequestHeader.Date] = "true";
				webHeaderCollection[HttpRequestHeader.Expect] = "true";
				webHeaderCollection[HttpRequestHeader.Host] = "true";
				webHeaderCollection[HttpRequestHeader.IfModifiedSince] = "true";
				webHeaderCollection[HttpRequestHeader.Range] = "true";
				webHeaderCollection[HttpRequestHeader.Referer] = "true";
				webHeaderCollection[HttpRequestHeader.TransferEncoding] = "true";
				webHeaderCollection[HttpRequestHeader.UserAgent] = "true";
				webHeaderCollection["Proxy-Connection"] = "true";
				webHeaderCollection["X-Powered-By"] = "true";
				webHeaderCollection["X-Forwarded-For"] = "true";
				webHeaderCollection["X-FD-ClientIP"] = "true";
				s_RestrictedRequestHeaders = webHeaderCollection;
			}
			return s_RestrictedRequestHeaders;
		}
	}

	private static WebHeaderCollection RestrictedResponseHeaders
	{
		get
		{
			if (s_RestrictedResponseHeaders == null)
			{
				WebHeaderCollection webHeaderCollection = new WebHeaderCollection();
				webHeaderCollection[HttpResponseHeader.TransferEncoding] = "true";
				webHeaderCollection[HttpResponseHeader.Server] = "true";
				webHeaderCollection["X-Powered-By"] = "true";
				s_RestrictedResponseHeaders = webHeaderCollection;
			}
			return s_RestrictedResponseHeaders;
		}
	}

	internal static bool IsAlreadyRouted(HttpRequest request)
	{
		bool result = false;
		if (request.Headers[GetRoutedHeaderString()] != null)
		{
			result = true;
		}
		return result;
	}

	internal static void SetRoutedHeader(HttpWebRequest request)
	{
		request.Headers[GetRoutedHeaderString()] = SPServer.LocalOrThrow.Address;
	}

	internal static void SetOutgoingCorrelation(HttpWebRequest request)
	{
		Guid guid = ULS.CorrelationGetVisibleID();
		if (guid != Guid.Empty)
		{
			ULS.SendTraceTag(1622680u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Verbose, "Existing correlation ID found '{0}', adding header to outgoing request", guid);
			request.Headers["SPRequestManagementGuid"] = guid.ToString();
		}
	}

	internal static SPRoutingReverseProxyState Execute(SPRequestManagementSettings settings, HttpContext context, SPRoutingMachineInfo finalTarget, string connectionId)
	{
		HttpRequest request = context.Request;
		HttpResponse response = context.Response;
		string mappedUriString = GetMappedUriString(request.Url, finalTarget, shouldLog: true, settings.MapQueryParameters);
		SPCertificateValidator.SetServicePointManagerCertificateValidationPolicy();
		HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(mappedUriString);
		if (!string.IsNullOrEmpty(connectionId))
		{
			httpWebRequest.ConnectionGroupName = connectionId;
		}
		httpWebRequest.MaximumResponseHeadersLength = -1;
		httpWebRequest.AllowAutoRedirect = false;
		httpWebRequest.AutomaticDecompression = DecompressionMethods.None;
		httpWebRequest.AllowWriteStreamBuffering = false;
		response.BufferOutput = false;
		response.ClearContent();
		httpWebRequest.Proxy = null;
		httpWebRequest.AuthenticationLevel = AuthenticationLevel.None;
		CopyRequestHeaders(finalTarget, request, httpWebRequest);
		SetRoutedHeader(httpWebRequest);
		SetOutgoingCorrelation(httpWebRequest);
		if (settings.DisableDynamicCompression)
		{
			context.Request.ServerVariables["IIS_EnableDynamicCompression"] = "0";
		}
		SPRoutingReverseProxyState sPRoutingReverseProxyState = new SPRoutingReverseProxyState();
		sPRoutingReverseProxyState.Settings = settings;
		sPRoutingReverseProxyState.Machine = finalTarget;
		sPRoutingReverseProxyState.Context = context;
		sPRoutingReverseProxyState.ConnectionId = connectionId;
		sPRoutingReverseProxyState.ProxyRequest = httpWebRequest;
		sPRoutingReverseProxyState.ProxyResponseDuration = new Stopwatch();
		sPRoutingReverseProxyState.ProxyUploadDuration = new Stopwatch();
		sPRoutingReverseProxyState.ProxyDownloadDuration = new Stopwatch();
		SPRoutingReverseProxyState sPRoutingReverseProxyState2 = sPRoutingReverseProxyState;
		sPRoutingReverseProxyState2.HttpWorkerRequest = (HttpWorkerRequest)((IServiceProvider)context).GetService(typeof(HttpWorkerRequest));
		sPRoutingReverseProxyState2.ProxyUploadDuration.Start();
		CopyRequestData(sPRoutingReverseProxyState2);
		sPRoutingReverseProxyState2.ProxyUploadDuration.Stop();
		sPRoutingReverseProxyState2.ProxyResponseDuration.Start();
		try
		{
			using SPMonitoredScope sPMonitoredScope = new SPMonitoredScope("SPRoutingReverseProxy Get Response");
			httpWebRequest.Headers["SPParentScopeId"] = sPMonitoredScope.ScopeId.ToString(CultureInfo.InvariantCulture);
			IAsyncResult asyncResult = httpWebRequest.BeginGetResponse(null, sPRoutingReverseProxyState2);
			if (!asyncResult.AsyncWaitHandle.WaitOne((int)sPRoutingReverseProxyState2.Settings.RequestTimeout.TotalMilliseconds))
			{
				throw new TimeoutException("Request timed out while getting response");
			}
			sPRoutingReverseProxyState2.ProxyResponse = GetProxyResponse(asyncResult);
		}
		catch (WebException ex)
		{
			sPRoutingReverseProxyState2.ProxyResponse = ex.Response as HttpWebResponse;
			if (sPRoutingReverseProxyState2.ProxyResponse != null && sPRoutingReverseProxyState2.ProxyResponse.StatusCode == HttpStatusCode.Unauthorized)
			{
				ULS.SendTraceTag(2101469u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Verbose, "Server challenged request: '{0}'", ex.Message);
			}
			else if (sPRoutingReverseProxyState2.ProxyResponse != null && sPRoutingReverseProxyState2.ProxyResponse.StatusCode == HttpStatusCode.NotFound)
			{
				ULS.SendTraceTag(2101470u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Verbose, "Not found returned from server: '{0}'", ex.Message);
			}
		}
		sPRoutingReverseProxyState2.ProxyResponseDuration.Stop();
		using (sPRoutingReverseProxyState2.ProxyResponse)
		{
			CopyProxyData(sPRoutingReverseProxyState2);
			return sPRoutingReverseProxyState2;
		}
	}

	private static void CopyProxyData(SPRoutingReverseProxyState state)
	{
		long num = -1L;
		long result = -1L;
		if (state.ProxyResponseDuration != null)
		{
			num = state.ProxyResponseDuration.ElapsedMilliseconds;
		}
		if (state.ProxyResponse != null && !string.IsNullOrEmpty(state.ProxyResponse.Headers["SPRequestDuration"]) && !long.TryParse(state.ProxyResponse.Headers["SPRequestDuration"], out result))
		{
			result = -1L;
		}
		ULS.SendTraceTag(1914889u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Verbose, "Proxy response duration: WFE '{0}', RM '{1}'", (result == -1) ? "N/A" : result.ToString(CultureInfo.InvariantCulture), (num == -1) ? "N/A" : num.ToString(CultureInfo.InvariantCulture));
		if (state.ProxyResponse == null)
		{
			return;
		}
		CopyResponseHeaders(state.ProxyResponse, state.Context.Response, state.Context.Request);
		FixResponseHeaders(state.ProxyResponse, state.ProxyRequest, state.Context.Request, state.Context.Response, state.Machine);
		state.ProxyDownloadDuration.Start();
		CopyResponseData(state.Settings, state.Context.Response, state.ProxyResponse);
		state.ProxyDownloadDuration.Stop();
		if (!string.IsNullOrEmpty(state.ConnectionId))
		{
			SPRoutingAffinity.EnsureConnectionAffinity(state.ConnectionId, state.ProxyRequest.ServicePoint);
			SPRoutingMachineInfo machine = null;
			if (SPRoutingAffinity.IsAffinityMachineRequired(state.Context.Response))
			{
				machine = state.Machine;
			}
			SPRoutingAffinity.EnsureRequiredAuthAffinityMachine(state.Context.Request, machine);
			SPRoutingAffinity.EnsureAffinityMachineName(state.Context.Request, machine);
			SPRoutingAffinity.EnsureAffinityIdentifier(state.Context.Request, state.ConnectionId);
		}
		if (!string.IsNullOrEmpty(state.Context.Response.Headers["X-SharePointHealthScore"]))
		{
			int result2 = 0;
			if (int.TryParse(state.Context.Response.Headers["X-SharePointHealthScore"], out result2))
			{
				state.Settings.RoutingMachineHealth.SetHealthForMachine(state.Machine, result2);
			}
		}
	}

	private static HttpWebResponse GetProxyResponse(IAsyncResult asyncResult)
	{
		SPRoutingReverseProxyState sPRoutingReverseProxyState = null;
		if (asyncResult == null || !(asyncResult.AsyncState is SPRoutingReverseProxyState { ProxyRequest: var proxyRequest }))
		{
			ULS.SendTraceTag(1914888u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Unexpected, "Async response callback does not contain valid result.");
			return null;
		}
		HttpWebResponse httpWebResponse = null;
		try
		{
			httpWebResponse = proxyRequest.EndGetResponse(asyncResult) as HttpWebResponse;
		}
		catch (WebException ex)
		{
			httpWebResponse = ex.Response as HttpWebResponse;
			if (httpWebResponse != null && httpWebResponse.StatusCode == HttpStatusCode.Unauthorized)
			{
				ULS.SendTraceTag(873754u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Verbose, "Server challenged request: '{0}'", ex.Message);
			}
			else if (httpWebResponse != null && httpWebResponse.StatusCode == HttpStatusCode.NotFound)
			{
				ULS.SendTraceTag(873755u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Verbose, "Not found returned from server: '{0}'", ex.Message);
			}
			else
			{
				ULS.SendTraceTag(106507u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.High, "Proxy response returned error: '{0}'", ex.Message);
			}
		}
		if (httpWebResponse == null)
		{
			ULS.SendTraceTag(532620u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Unexpected, "Proxy request does not contain a response");
		}
		return httpWebResponse;
	}

	private static string StringReplaceIgnoreCase(string source, string oldValue, string newValue)
	{
		int startIndex = 0;
		string text = source;
		int num;
		while ((num = text.IndexOf(oldValue, startIndex, StringComparison.OrdinalIgnoreCase)) >= 0)
		{
			text = text.Replace(text.Substring(num, oldValue.Length), newValue);
			startIndex = num + newValue.Length;
		}
		return text;
	}

	internal static string GetMappedUriString(Uri uriBeforeMapping, SPRoutingMachineInfo machine, bool shouldLog, bool mapQueryParameters)
	{
		string leftPart = uriBeforeMapping.GetLeftPart(UriPartial.Path);
		string leftPart2 = uriBeforeMapping.GetLeftPart(UriPartial.Authority);
		string empty = string.Empty;
		empty = ((machine.OutgoingScheme == SPRoutingOutgoingScheme.Http) ? (Uri.UriSchemeHttp + Uri.SchemeDelimiter) : ((machine.OutgoingScheme != SPRoutingOutgoingScheme.Https) ? uriBeforeMapping.GetLeftPart(UriPartial.Scheme) : (Uri.UriSchemeHttps + Uri.SchemeDelimiter)));
		empty += machine.Name;
		int num = uriBeforeMapping.Port;
		if (machine.OutgoingPort.HasValue)
		{
			num = machine.OutgoingPort.Value;
		}
		if (num != 80 && num != 443)
		{
			empty = empty + ":" + num.ToString(CultureInfo.InvariantCulture);
		}
		string text = empty + leftPart.Substring(leftPart2.Length);
		if (!string.IsNullOrEmpty(uriBeforeMapping.Query))
		{
			if (mapQueryParameters)
			{
				string query = uriBeforeMapping.Query;
				string source = SPEncode.UrlDecodeAsUrl(query);
				text += SPEncode.UrlEncodeAsUrl(StringReplaceIgnoreCase(source, leftPart2, empty));
			}
			else
			{
				text += uriBeforeMapping.Query;
			}
		}
		if (!string.IsNullOrEmpty(uriBeforeMapping.Fragment))
		{
			text += uriBeforeMapping.Fragment;
		}
		if (shouldLog)
		{
			ULS.SendTraceTag(796756u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Medium, "Mapping URI from '{0}' to '{1}'", uriBeforeMapping.OriginalString, text);
		}
		return text;
	}

	internal static string GetReverseMappedUriString(Uri uriBeforeMapping, Uri originalUri, SPRoutingMachineInfo machine, bool relative)
	{
		string leftPart = uriBeforeMapping.GetLeftPart(UriPartial.Path);
		string leftPart2 = uriBeforeMapping.GetLeftPart(UriPartial.Authority);
		string text = leftPart2;
		if (string.Equals(uriBeforeMapping.Host, machine.Name, StringComparison.OrdinalIgnoreCase))
		{
			text = originalUri.GetLeftPart(UriPartial.Scheme) + originalUri.Host;
			if (originalUri.Port != 80 && originalUri.Port != 443)
			{
				text = text + ":" + originalUri.Port.ToString(CultureInfo.InvariantCulture);
			}
		}
		string text2 = leftPart.Substring(leftPart2.Length);
		string text3 = text + text2;
		if (!string.IsNullOrEmpty(uriBeforeMapping.Query))
		{
			string query = uriBeforeMapping.Query;
			string source = SPEncode.UrlDecodeAsUrl(query);
			string text4 = SPEncode.UrlEncodeAsUrl(StringReplaceIgnoreCase(source, leftPart2, text));
			text3 += text4;
			text2 += text4;
		}
		if (!string.IsNullOrEmpty(uriBeforeMapping.Fragment))
		{
			text3 += uriBeforeMapping.Fragment;
			text2 += uriBeforeMapping.Fragment;
		}
		ULS.SendTraceTag(796757u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Medium, "Reverse mapping URI from '{0}' to '{1}'", uriBeforeMapping.OriginalString, text3);
		if (relative)
		{
			ULS.SendTraceTag(1583044u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Medium, "Reverse mapping relative URI to '{0}'", text2);
		}
		if (!relative)
		{
			return text3;
		}
		return text2;
	}

	private static void CopyResponseData(SPRequestManagementSettings settings, HttpResponse outgoing, HttpWebResponse proxyResponse)
	{
		outgoing.Flush();
		using (new SPMonitoredScope("RequestManagement Response Copy", 250u))
		{
			using Stream copyFrom = proxyResponse.GetResponseStream();
			CopyStreamToStream(copyFrom, outgoing.OutputStream, settings);
		}
	}

	private static void CopyRequestData(SPRoutingReverseProxyState state)
	{
		HttpWebRequest proxyRequest = state.ProxyRequest;
		HttpRequest request = state.Context.Request;
		SPRequestManagementSettings settings = state.Settings;
		ULS.SendTraceTag(106506u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Verbose, "Attempting to send data with method '{0}' to server", proxyRequest.Method);
		using (new SPMonitoredScope("RequestManagement Request Upload", 250u))
		{
			int totalEntityBodyLength = state.HttpWorkerRequest.GetTotalEntityBodyLength();
			bool flag = !string.IsNullOrEmpty(request.Headers["Expect"]) && string.Equals(request.Headers["Expect"], "100-continue", StringComparison.OrdinalIgnoreCase);
			if (totalEntityBodyLength == 0 && !flag)
			{
				ULS.SendTraceTag(1053570u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Verbose, "No data was found on the incoming client request");
				proxyRequest.ContentLength = totalEntityBodyLength;
				return;
			}
			if (totalEntityBodyLength == -1 || (flag && totalEntityBodyLength == 0))
			{
				proxyRequest.SendChunked = true;
			}
			else
			{
				proxyRequest.ContentLength = totalEntityBodyLength;
			}
			ULS.SendTraceTag(873756u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Verbose, "Size of data: '{0}' bytes", totalEntityBodyLength);
			IAsyncResult asyncResult = proxyRequest.BeginGetRequestStream(null, null);
			if (!asyncResult.AsyncWaitHandle.WaitOne(settings.RequestTimeout))
			{
				throw new TimeoutException("Request timed out while getting request stream");
			}
			using Stream copyTo = proxyRequest.EndGetRequestStream(asyncResult);
			CopyRequestStream(state.HttpWorkerRequest, copyTo, settings);
		}
	}

	private static void CopyRequestStream(HttpWorkerRequest workerRequest, Stream copyTo, SPRequestManagementSettings settings)
	{
		int num = 0;
		byte[] result = null;
		s_WriterBlobs.TryDequeue(out result);
		if (result == null)
		{
			result = new byte[settings.RequestBufferLength];
		}
		try
		{
			byte[] preloadedEntityBody = workerRequest.GetPreloadedEntityBody();
			if (preloadedEntityBody != null)
			{
				copyTo.Write(preloadedEntityBody, 0, preloadedEntityBody.Length);
			}
			while ((num = workerRequest.ReadEntityBody(result, result.Length)) > 0)
			{
				copyTo.Write(result, 0, num);
			}
		}
		finally
		{
			if (s_WriterBlobs.Count < settings.MaxRequestBufferCount)
			{
				s_WriterBlobs.Enqueue(result);
			}
		}
	}

	private static void CopyStreamToStream(Stream copyFrom, Stream copyTo, SPRequestManagementSettings settings)
	{
		int num = 0;
		byte[] result = null;
		s_WriterBlobs.TryDequeue(out result);
		if (result == null)
		{
			result = new byte[settings.RequestBufferLength];
		}
		try
		{
			while ((num = copyFrom.Read(result, 0, result.Length)) > 0)
			{
				copyTo.Write(result, 0, num);
			}
		}
		finally
		{
			if (s_WriterBlobs.Count < settings.MaxRequestBufferCount)
			{
				s_WriterBlobs.Enqueue(result);
			}
		}
	}

	private static string GetRoutedHeaderString()
	{
		return "SPRouted_" + SPFarm.LocalOrThrow.Id.ToString();
	}

	private static void CopyRequestHeaders(SPRoutingMachineInfo target, HttpRequest from, HttpWebRequest to)
	{
		ULS.SendTraceTag(106504u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Verbose, "Copying incoming headers to outgoing request");
		WebHeaderCollection webHeaderFromNameValue = SPRequestManagementUtility.GetWebHeaderFromNameValue(from.Headers);
		string[] allKeys = webHeaderFromNameValue.AllKeys;
		foreach (string text in allKeys)
		{
			if (RestrictedRequestHeaders[text] != null)
			{
				ULS.SendTraceTag(796758u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.VerboseEx, "Copy request restricted header '{0}' found, cannot append but manual copy may occur.", text);
				continue;
			}
			string text2 = webHeaderFromNameValue[text];
			ULS.SendTraceTag(796759u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.VerboseEx, "Copying request header '{0}' with value '{1}'", text, text2);
			to.Headers[text] = text2;
		}
		CopyRequestHeaderConnection(webHeaderFromNameValue, to);
		CopyRequestHeaderFrontEndHttps(from, to);
		CopyRequestHeaderIfModifiedSince(webHeaderFromNameValue, to);
		CopyRequestHeaderRange(webHeaderFromNameValue, to);
		CopyRequestHeaderXForwarded(from, webHeaderFromNameValue, to);
		CopyRequestHeaderXFdClientIp(from, webHeaderFromNameValue, to);
		if (!string.IsNullOrEmpty(from.ContentType) && !SPRequestManagementUtility.ContainsBadHeaderCharacters(from.ContentType))
		{
			ULS.SendTraceTag(796760u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.VerboseEx, "Setting request ContentType to '{0}'", from.ContentType);
			to.ContentType = from.ContentType;
		}
		if (from.AcceptTypes != null && from.AcceptTypes.Length > 0)
		{
			string text3 = string.Join(", ", from.AcceptTypes);
			if (!SPRequestManagementUtility.ContainsBadHeaderCharacters(text3))
			{
				ULS.SendTraceTag(796761u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.VerboseEx, "Setting request Accept to '{0}'", text3);
				to.Accept = text3;
			}
		}
		if (from.UrlReferrer != null)
		{
			string originalString = from.UrlReferrer.OriginalString;
			if (!SPRequestManagementUtility.ContainsBadHeaderCharacters(originalString))
			{
				ULS.SendTraceTag(796762u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.VerboseEx, "Setting request Referrer to '{0}'", originalString);
				to.Referer = originalString;
			}
		}
		if (!string.IsNullOrEmpty(target.OutgoingHost))
		{
			to.Host = target.OutgoingHost;
		}
		else if (!string.IsNullOrEmpty(webHeaderFromNameValue[HttpRequestHeader.Host]) && !SPRequestManagementUtility.ContainsBadHeaderCharacters(webHeaderFromNameValue[HttpRequestHeader.Host]))
		{
			ULS.SendTraceTag(796767u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.VerboseEx, "Setting request Host to '{0}'", webHeaderFromNameValue[HttpRequestHeader.Host]);
			to.Host = webHeaderFromNameValue[HttpRequestHeader.Host];
		}
		if (!string.IsNullOrEmpty(webHeaderFromNameValue[HttpRequestHeader.Expect]) && !string.Equals(webHeaderFromNameValue[HttpRequestHeader.Expect], "100-continue", StringComparison.OrdinalIgnoreCase))
		{
			ULS.SendTraceTag(1053571u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.VerboseEx, "Setting request Expect to '{0}'", webHeaderFromNameValue[HttpRequestHeader.Expect]);
			to.Expect = webHeaderFromNameValue[HttpRequestHeader.Expect];
		}
		if (!string.IsNullOrEmpty(webHeaderFromNameValue[HttpRequestHeader.Date]) && DateTime.TryParse(webHeaderFromNameValue[HttpRequestHeader.Date], out var result))
		{
			ULS.SendTraceTag(1443849u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.VerboseEx, "Setting request Date to '{0}'", webHeaderFromNameValue[HttpRequestHeader.Date]);
			to.Date = result;
		}
		if (!SPRequestManagementUtility.ContainsBadHeaderCharacters(from.UserAgent))
		{
			ULS.SendTraceTag(796768u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.VerboseEx, "Setting request UserAgent to '{0}'", from.UserAgent);
			to.UserAgent = from.UserAgent;
		}
		if (!SPRequestManagementUtility.ContainsBadHeaderCharacters(from.HttpMethod))
		{
			ULS.SendTraceTag(796769u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.VerboseEx, "Setting request Method to '{0}'", from.HttpMethod);
			to.Method = from.HttpMethod;
		}
		if (!SPRequestManagementUtility.ContainsBadHeaderCharacters(from.ContentType))
		{
			ULS.SendTraceTag(2377569u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.VerboseEx, "Setting request ContentType to '{0}'", from.HttpMethod);
			to.ContentType = from.ContentType;
		}
	}

	private static void CopyRequestHeaderConnection(WebHeaderCollection fromCollection, HttpWebRequest to)
	{
		if (!string.IsNullOrEmpty(fromCollection[HttpRequestHeader.Connection]))
		{
			string text = fromCollection[HttpRequestHeader.Connection];
			bool flag = text.IndexOf("Keep-Alive", StringComparison.OrdinalIgnoreCase) != -1;
			bool flag2 = text.IndexOf("Close", StringComparison.OrdinalIgnoreCase) != -1;
			if (flag)
			{
				ULS.SendTraceTag(796764u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.VerboseEx, "Setting request KeepAlive to '{0}'", "true");
				to.KeepAlive = true;
			}
			else if (flag2)
			{
				ULS.SendTraceTag(796765u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.VerboseEx, "Setting request KeepAlive to '{0}'", "false");
				to.KeepAlive = false;
			}
			else if (!flag && !flag2 && !SPRequestManagementUtility.ContainsBadHeaderCharacters(text))
			{
				ULS.SendTraceTag(796766u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.VerboseEx, "Setting request Connection to '{0}'", text);
				to.Connection = text;
			}
		}
	}

	private static void CopyRequestHeaderFrontEndHttps(HttpRequest from, HttpWebRequest to)
	{
		if (from.Url.Scheme == Uri.UriSchemeHttps && to.RequestUri.Scheme != Uri.UriSchemeHttps)
		{
			to.Headers.Set("FRONT-END-HTTPS", "on");
		}
	}

	private static void CopyRequestHeaderIfModifiedSince(WebHeaderCollection fromCollection, HttpWebRequest to)
	{
		if (string.IsNullOrEmpty(fromCollection["If-Modified-Since"]))
		{
			return;
		}
		string[] values = fromCollection.GetValues("If-Modified-Since");
		DateTime result = DateTime.Now;
		bool flag = false;
		string[] array = values;
		foreach (string s in array)
		{
			if (DateTime.TryParse(s, out result))
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			ULS.SendTraceTag(796763u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.VerboseEx, "Setting request IfModifiedSince to '{0}'", result);
			to.IfModifiedSince = result;
		}
	}

	private static void CopyRequestHeaderRange(WebHeaderCollection fromCollection, HttpWebRequest to)
	{
		if (string.IsNullOrEmpty(fromCollection["Range"]))
		{
			return;
		}
		string[] values = fromCollection.GetValues("Range");
		foreach (SPRangeHeaderValue item in SPRequestManagementUtility.ParseRangeHeader(values))
		{
			if (item.Start.HasValue && item.End.HasValue)
			{
				to.AddRange(item.Unit, item.Start.Value, item.End.Value);
			}
			else if (item.Start.HasValue && !item.End.HasValue)
			{
				to.AddRange(item.Unit, item.Start.Value);
			}
			else if (!item.Start.HasValue && item.End.HasValue)
			{
				to.AddRange(item.Unit, -item.End.Value);
			}
		}
	}

	private static void CopyRequestHeaderXFdClientIp(HttpRequest from, WebHeaderCollection fromCollection, HttpWebRequest to)
	{
		string text = null;
		if (!string.IsNullOrEmpty(from.ServerVariables["X-FD-ClientIP"]))
		{
			text = from.ServerVariables["X-FD-ClientIP"];
		}
		else if (!string.IsNullOrEmpty(fromCollection["X-FD-ClientIP"]))
		{
			text = fromCollection["X-FD-ClientIP"];
		}
		if (SPRequestManagementUtility.ContainsBadHeaderCharacters(text))
		{
			ULS.SendTraceTag(6411682u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Verbose, "Header '{0}' contains invalid character with value '{1}'", "X-FD-ClientIP", text);
		}
		else
		{
			to.Headers["X-FD-ClientIP"] = text;
		}
	}

	private static void CopyRequestHeaderXForwarded(HttpRequest from, WebHeaderCollection fromCollection, HttpWebRequest to)
	{
		string text = from.UserHostAddress;
		string text2 = null;
		if (!string.IsNullOrEmpty(from.ServerVariables["HTTP_X_FORWARDED_FOR"]))
		{
			text2 = from.ServerVariables["HTTP_X_FORWARDED_FOR"];
		}
		else if (!string.IsNullOrEmpty(fromCollection["X-Forwarded-For"]))
		{
			text2 = fromCollection["X-Forwarded-For"];
		}
		if (!string.IsNullOrEmpty(text2))
		{
			text = string.Format(CultureInfo.InvariantCulture, "{0}, {1}", new object[2] { text2, text });
		}
		if (SPRequestManagementUtility.ContainsBadHeaderCharacters(text))
		{
			ULS.SendTraceTag(2176157u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Verbose, "Header '{0}' contains invalid character with value '{1}'", "X-Forwarded-For", text);
		}
		else
		{
			to.Headers["X-Forwarded-For"] = text;
		}
	}

	private static void CopyResponseHeaders(HttpWebResponse from, HttpResponse to, HttpRequest request)
	{
		ULS.SendTraceTag(1914891u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Verbose, "Copying proxy response headers to client response");
		HttpHeaderOverrideHelper.ClearAllOverrideHeaders(request);
		WebHeaderCollection webHeaderFromNameValue = SPRequestManagementUtility.GetWebHeaderFromNameValue(from.Headers);
		for (int i = 0; i < webHeaderFromNameValue.Count; i++)
		{
			string key = webHeaderFromNameValue.GetKey(i);
			if (RestrictedResponseHeaders[key] != null)
			{
				ULS.SendTraceTag(796770u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.VerboseEx, "Copy response restricted header '{0}' found, cannot append", key);
				continue;
			}
			string[] values = webHeaderFromNameValue.GetValues(i);
			foreach (string text in values)
			{
				ULS.SendTraceTag(796771u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.VerboseEx, "Copying response header '{0}' with value '{1}'", key, text);
				HttpHeaderOverrideHelper.AddHeaderValue(request, key, text);
				to.AppendHeader(key, text);
			}
		}
		string text2 = webHeaderFromNameValue[HttpResponseHeader.CacheControl];
		if (!string.IsNullOrEmpty(text2))
		{
			ULS.SendTraceTag(796800u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.VerboseEx, "Setting response CacheControl to '{0}'", text2);
			to.Headers["Cache-Control"] = text2;
		}
		ULS.SendTraceTag(796803u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.VerboseEx, "Setting response StatusCode to '{0}'", from.StatusCode);
		to.StatusCode = (int)from.StatusCode;
		ULS.SendTraceTag(796804u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.VerboseEx, "Setting response StatusDescription to '{0}'", from.StatusDescription);
		to.StatusDescription = from.StatusDescription;
	}

	private static void FixResponseHeaders(HttpWebResponse proxyResponse, HttpWebRequest proxyRequest, HttpRequest incoming, HttpResponse outgoing, SPRoutingMachineInfo finalTarget)
	{
		if (proxyResponse.Headers[HttpResponseHeader.ContentLocation] != null)
		{
			Uri result = null;
			bool flag = false;
			bool relative = false;
			if (Uri.TryCreate(proxyResponse.Headers[HttpResponseHeader.ContentLocation], UriKind.Absolute, out result))
			{
				ULS.SendTraceTag(1583045u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.VerboseEx, "Found Absolute Header URI '{0}'", proxyResponse.Headers[HttpResponseHeader.ContentLocation]);
				flag = true;
			}
			else if (Uri.TryCreate(proxyRequest.RequestUri, proxyResponse.Headers[HttpResponseHeader.ContentLocation], out result))
			{
				ULS.SendTraceTag(1583046u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.VerboseEx, "Found Relative Header URI '{0}'", proxyResponse.Headers[HttpResponseHeader.ContentLocation]);
				relative = true;
				flag = true;
			}
			if (flag)
			{
				outgoing.Headers["Content-Location"] = GetReverseMappedUriString(result, incoming.Url, finalTarget, relative);
				ULS.SendTraceTag(796754u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Verbose, "Content-Location header changed from '{0}' to '{1}'", proxyResponse.Headers[HttpResponseHeader.ContentLocation], outgoing.Headers["Content-Location"]);
			}
		}
		if (proxyResponse.Headers[HttpResponseHeader.Location] != null)
		{
			Uri result2 = null;
			bool flag2 = false;
			bool relative2 = false;
			if (Uri.TryCreate(proxyResponse.Headers[HttpResponseHeader.Location], UriKind.Absolute, out result2))
			{
				ULS.SendTraceTag(1583047u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.VerboseEx, "Found Absolute Header URI '{0}'", proxyResponse.Headers[HttpResponseHeader.Location]);
				flag2 = true;
			}
			else if (Uri.TryCreate(proxyRequest.RequestUri, proxyResponse.Headers[HttpResponseHeader.Location], out result2))
			{
				ULS.SendTraceTag(1583048u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.VerboseEx, "Found Relative Header URI '{0}'", proxyResponse.Headers[HttpResponseHeader.Location]);
				relative2 = true;
				flag2 = true;
			}
			if (flag2)
			{
				outgoing.RedirectLocation = GetReverseMappedUriString(result2, incoming.Url, finalTarget, relative2);
				ULS.SendTraceTag(796755u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Verbose, "Location header changed from '{0}' to '{1}'", proxyResponse.Headers[HttpResponseHeader.Location], outgoing.RedirectLocation);
			}
		}
	}
}
