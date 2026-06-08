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

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000B11 RID: 2833
	internal static class SPRoutingReverseProxy
	{
		// Token: 0x17002380 RID: 9088
		// (get) Token: 0x060079CB RID: 31179 RVA: 0x00383388 File Offset: 0x00381588
		private static WebHeaderCollection RestrictedRequestHeaders
		{
			get
			{
				if (SPRoutingReverseProxy.s_RestrictedRequestHeaders == null)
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
					SPRoutingReverseProxy.s_RestrictedRequestHeaders = webHeaderCollection;
				}
				return SPRoutingReverseProxy.s_RestrictedRequestHeaders;
			}
		}

		// Token: 0x17002381 RID: 9089
		// (get) Token: 0x060079CC RID: 31180 RVA: 0x0038348C File Offset: 0x0038168C
		private static WebHeaderCollection RestrictedResponseHeaders
		{
			get
			{
				if (SPRoutingReverseProxy.s_RestrictedResponseHeaders == null)
				{
					WebHeaderCollection webHeaderCollection = new WebHeaderCollection();
					webHeaderCollection[HttpResponseHeader.TransferEncoding] = "true";
					webHeaderCollection[HttpResponseHeader.Server] = "true";
					webHeaderCollection["X-Powered-By"] = "true";
					SPRoutingReverseProxy.s_RestrictedResponseHeaders = webHeaderCollection;
				}
				return SPRoutingReverseProxy.s_RestrictedResponseHeaders;
			}
		}

		// Token: 0x060079CD RID: 31181 RVA: 0x003834DC File Offset: 0x003816DC
		internal static bool IsAlreadyRouted(HttpRequest request)
		{
			bool flag = false;
			if (request.Headers[SPRoutingReverseProxy.GetRoutedHeaderString()] != null)
			{
				flag = true;
			}
			return flag;
		}

		// Token: 0x060079CE RID: 31182 RVA: 0x00383500 File Offset: 0x00381700
		internal static void SetRoutedHeader(HttpWebRequest request)
		{
			request.Headers[SPRoutingReverseProxy.GetRoutedHeaderString()] = SPServer.LocalOrThrow.Address;
		}

		// Token: 0x060079CF RID: 31183 RVA: 0x0038351C File Offset: 0x0038171C
		internal static void SetOutgoingCorrelation(HttpWebRequest request)
		{
			Guid guid = ULS.CorrelationGetVisibleID();
			if (guid != Guid.Empty)
			{
				ULS.SendTraceTag(1622680U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Verbose, "Existing correlation ID found '{0}', adding header to outgoing request", new object[] { guid });
				request.Headers["SPRequestManagementGuid"] = guid.ToString();
			}
		}

		// Token: 0x060079D0 RID: 31184 RVA: 0x00383580 File Offset: 0x00381780
		internal static SPRoutingReverseProxyState Execute(SPRequestManagementSettings settings, HttpContext context, SPRoutingMachineInfo finalTarget, string connectionId)
		{
			HttpRequest request = context.Request;
			HttpResponse response = context.Response;
			string mappedUriString = SPRoutingReverseProxy.GetMappedUriString(request.Url, finalTarget, true, settings.MapQueryParameters);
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
			SPRoutingReverseProxy.CopyRequestHeaders(finalTarget, request, httpWebRequest);
			SPRoutingReverseProxy.SetRoutedHeader(httpWebRequest);
			SPRoutingReverseProxy.SetOutgoingCorrelation(httpWebRequest);
			if (settings.DisableDynamicCompression)
			{
				context.Request.ServerVariables["IIS_EnableDynamicCompression"] = "0";
			}
			SPRoutingReverseProxyState sproutingReverseProxyState = new SPRoutingReverseProxyState
			{
				Settings = settings,
				Machine = finalTarget,
				Context = context,
				ConnectionId = connectionId,
				ProxyRequest = httpWebRequest,
				ProxyResponseDuration = new Stopwatch(),
				ProxyUploadDuration = new Stopwatch(),
				ProxyDownloadDuration = new Stopwatch()
			};
			sproutingReverseProxyState.HttpWorkerRequest = (HttpWorkerRequest)((IServiceProvider)context).GetService(typeof(HttpWorkerRequest));
			sproutingReverseProxyState.ProxyUploadDuration.Start();
			SPRoutingReverseProxy.CopyRequestData(sproutingReverseProxyState);
			sproutingReverseProxyState.ProxyUploadDuration.Stop();
			sproutingReverseProxyState.ProxyResponseDuration.Start();
			try
			{
				using (SPMonitoredScope spmonitoredScope = new SPMonitoredScope("SPRoutingReverseProxy Get Response"))
				{
					httpWebRequest.Headers["SPParentScopeId"] = spmonitoredScope.ScopeId.ToString(CultureInfo.InvariantCulture);
					IAsyncResult asyncResult = httpWebRequest.BeginGetResponse(null, sproutingReverseProxyState);
					if (!asyncResult.AsyncWaitHandle.WaitOne((int)sproutingReverseProxyState.Settings.RequestTimeout.TotalMilliseconds))
					{
						throw new TimeoutException("Request timed out while getting response");
					}
					sproutingReverseProxyState.ProxyResponse = SPRoutingReverseProxy.GetProxyResponse(asyncResult);
				}
			}
			catch (WebException ex)
			{
				sproutingReverseProxyState.ProxyResponse = ex.Response as HttpWebResponse;
				if (sproutingReverseProxyState.ProxyResponse != null && sproutingReverseProxyState.ProxyResponse.StatusCode == HttpStatusCode.Unauthorized)
				{
					ULS.SendTraceTag(2101469U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Verbose, "Server challenged request: '{0}'", new object[] { ex.Message });
				}
				else if (sproutingReverseProxyState.ProxyResponse != null && sproutingReverseProxyState.ProxyResponse.StatusCode == HttpStatusCode.NotFound)
				{
					ULS.SendTraceTag(2101470U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Verbose, "Not found returned from server: '{0}'", new object[] { ex.Message });
				}
			}
			sproutingReverseProxyState.ProxyResponseDuration.Stop();
			using (sproutingReverseProxyState.ProxyResponse)
			{
				SPRoutingReverseProxy.CopyProxyData(sproutingReverseProxyState);
			}
			return sproutingReverseProxyState;
		}

		// Token: 0x060079D1 RID: 31185 RVA: 0x00383864 File Offset: 0x00381A64
		private static void CopyProxyData(SPRoutingReverseProxyState state)
		{
			long num = -1L;
			long num2 = -1L;
			if (state.ProxyResponseDuration != null)
			{
				num = state.ProxyResponseDuration.ElapsedMilliseconds;
			}
			if (state.ProxyResponse != null && !string.IsNullOrEmpty(state.ProxyResponse.Headers["SPRequestDuration"]) && !long.TryParse(state.ProxyResponse.Headers["SPRequestDuration"], out num2))
			{
				num2 = -1L;
			}
			ULS.SendTraceTag(1914889U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Verbose, "Proxy response duration: WFE '{0}', RM '{1}'", new object[]
			{
				(num2 == -1L) ? "N/A" : num2.ToString(CultureInfo.InvariantCulture),
				(num == -1L) ? "N/A" : num.ToString(CultureInfo.InvariantCulture)
			});
			if (state.ProxyResponse != null)
			{
				SPRoutingReverseProxy.CopyResponseHeaders(state.ProxyResponse, state.Context.Response, state.Context.Request);
				SPRoutingReverseProxy.FixResponseHeaders(state.ProxyResponse, state.ProxyRequest, state.Context.Request, state.Context.Response, state.Machine);
				state.ProxyDownloadDuration.Start();
				SPRoutingReverseProxy.CopyResponseData(state.Settings, state.Context.Response, state.ProxyResponse);
				state.ProxyDownloadDuration.Stop();
				if (!string.IsNullOrEmpty(state.ConnectionId))
				{
					SPRoutingAffinity.EnsureConnectionAffinity(state.ConnectionId, state.ProxyRequest.ServicePoint);
					SPRoutingMachineInfo sproutingMachineInfo = null;
					if (SPRoutingAffinity.IsAffinityMachineRequired(state.Context.Response))
					{
						sproutingMachineInfo = state.Machine;
					}
					SPRoutingAffinity.EnsureRequiredAuthAffinityMachine(state.Context.Request, sproutingMachineInfo);
					SPRoutingAffinity.EnsureAffinityMachineName(state.Context.Request, sproutingMachineInfo);
					SPRoutingAffinity.EnsureAffinityIdentifier(state.Context.Request, state.ConnectionId);
				}
				if (!string.IsNullOrEmpty(state.Context.Response.Headers["X-SharePointHealthScore"]))
				{
					int num3 = 0;
					if (int.TryParse(state.Context.Response.Headers["X-SharePointHealthScore"], out num3))
					{
						state.Settings.RoutingMachineHealth.SetHealthForMachine(state.Machine, num3);
					}
				}
			}
		}

		// Token: 0x060079D2 RID: 31186 RVA: 0x00383A88 File Offset: 0x00381C88
		private static HttpWebResponse GetProxyResponse(IAsyncResult asyncResult)
		{
			SPRoutingReverseProxyState sproutingReverseProxyState;
			if (asyncResult == null || (sproutingReverseProxyState = asyncResult.AsyncState as SPRoutingReverseProxyState) == null)
			{
				ULS.SendTraceTag(1914888U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Unexpected, "Async response callback does not contain valid result.");
				return null;
			}
			HttpWebRequest proxyRequest = sproutingReverseProxyState.ProxyRequest;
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
					ULS.SendTraceTag(873754U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Verbose, "Server challenged request: '{0}'", new object[] { ex.Message });
				}
				else if (httpWebResponse != null && httpWebResponse.StatusCode == HttpStatusCode.NotFound)
				{
					ULS.SendTraceTag(873755U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Verbose, "Not found returned from server: '{0}'", new object[] { ex.Message });
				}
				else
				{
					ULS.SendTraceTag(106507U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.High, "Proxy response returned error: '{0}'", new object[] { ex.Message });
				}
			}
			if (httpWebResponse == null)
			{
				ULS.SendTraceTag(532620U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Unexpected, "Proxy request does not contain a response");
			}
			return httpWebResponse;
		}

		// Token: 0x060079D3 RID: 31187 RVA: 0x00383BB8 File Offset: 0x00381DB8
		private static string StringReplaceIgnoreCase(string source, string oldValue, string newValue)
		{
			int num = 0;
			string text = source;
			int num2;
			while ((num2 = text.IndexOf(oldValue, num, StringComparison.OrdinalIgnoreCase)) >= 0)
			{
				text = text.Replace(text.Substring(num2, oldValue.Length), newValue);
				num = num2 + newValue.Length;
			}
			return text;
		}

		// Token: 0x060079D4 RID: 31188 RVA: 0x00383BF8 File Offset: 0x00381DF8
		internal static string GetMappedUriString(Uri uriBeforeMapping, SPRoutingMachineInfo machine, bool shouldLog, bool mapQueryParameters)
		{
			string leftPart = uriBeforeMapping.GetLeftPart(UriPartial.Path);
			string leftPart2 = uriBeforeMapping.GetLeftPart(UriPartial.Authority);
			string text = string.Empty;
			if (machine.OutgoingScheme == SPRoutingOutgoingScheme.Http)
			{
				text = Uri.UriSchemeHttp + Uri.SchemeDelimiter;
			}
			else if (machine.OutgoingScheme == SPRoutingOutgoingScheme.Https)
			{
				text = Uri.UriSchemeHttps + Uri.SchemeDelimiter;
			}
			else
			{
				text = uriBeforeMapping.GetLeftPart(UriPartial.Scheme);
			}
			text += machine.Name;
			int num = uriBeforeMapping.Port;
			if (machine.OutgoingPort != null)
			{
				num = machine.OutgoingPort.Value;
			}
			if (num != 80 && num != 443)
			{
				text = text + ":" + num.ToString(CultureInfo.InvariantCulture);
			}
			string text2 = text + leftPart.Substring(leftPart2.Length);
			if (!string.IsNullOrEmpty(uriBeforeMapping.Query))
			{
				if (mapQueryParameters)
				{
					string query = uriBeforeMapping.Query;
					string text3 = SPEncode.UrlDecodeAsUrl(query);
					text2 += SPEncode.UrlEncodeAsUrl(SPRoutingReverseProxy.StringReplaceIgnoreCase(text3, leftPart2, text));
				}
				else
				{
					text2 += uriBeforeMapping.Query;
				}
			}
			if (!string.IsNullOrEmpty(uriBeforeMapping.Fragment))
			{
				text2 += uriBeforeMapping.Fragment;
			}
			if (shouldLog)
			{
				ULS.SendTraceTag(796756U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Medium, "Mapping URI from '{0}' to '{1}'", new object[] { uriBeforeMapping.OriginalString, text2 });
			}
			return text2;
		}

		// Token: 0x060079D5 RID: 31189 RVA: 0x00383D64 File Offset: 0x00381F64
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
				string text4 = SPEncode.UrlDecodeAsUrl(query);
				string text5 = SPEncode.UrlEncodeAsUrl(SPRoutingReverseProxy.StringReplaceIgnoreCase(text4, leftPart2, text));
				text3 += text5;
				text2 += text5;
			}
			if (!string.IsNullOrEmpty(uriBeforeMapping.Fragment))
			{
				text3 += uriBeforeMapping.Fragment;
				text2 += uriBeforeMapping.Fragment;
			}
			ULS.SendTraceTag(796757U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Medium, "Reverse mapping URI from '{0}' to '{1}'", new object[] { uriBeforeMapping.OriginalString, text3 });
			if (relative)
			{
				ULS.SendTraceTag(1583044U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Medium, "Reverse mapping relative URI to '{0}'", new object[] { text2 });
			}
			if (!relative)
			{
				return text3;
			}
			return text2;
		}

		// Token: 0x060079D6 RID: 31190 RVA: 0x00383EC4 File Offset: 0x003820C4
		private static void CopyResponseData(SPRequestManagementSettings settings, HttpResponse outgoing, HttpWebResponse proxyResponse)
		{
			outgoing.Flush();
			using (new SPMonitoredScope("RequestManagement Response Copy", 250U, new ISPScopedPerformanceMonitor[0]))
			{
				using (Stream responseStream = proxyResponse.GetResponseStream())
				{
					SPRoutingReverseProxy.CopyStreamToStream(responseStream, outgoing.OutputStream, settings);
				}
			}
		}

		// Token: 0x060079D7 RID: 31191 RVA: 0x00383F38 File Offset: 0x00382138
		private static void CopyRequestData(SPRoutingReverseProxyState state)
		{
			HttpWebRequest proxyRequest = state.ProxyRequest;
			HttpRequest request = state.Context.Request;
			SPRequestManagementSettings settings = state.Settings;
			ULS.SendTraceTag(106506U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Verbose, "Attempting to send data with method '{0}' to server", new object[] { proxyRequest.Method });
			using (new SPMonitoredScope("RequestManagement Request Upload", 250U, new ISPScopedPerformanceMonitor[0]))
			{
				int totalEntityBodyLength = state.HttpWorkerRequest.GetTotalEntityBodyLength();
				bool flag = !string.IsNullOrEmpty(request.Headers["Expect"]) && string.Equals(request.Headers["Expect"], "100-continue", StringComparison.OrdinalIgnoreCase);
				if (totalEntityBodyLength == 0 && !flag)
				{
					ULS.SendTraceTag(1053570U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Verbose, "No data was found on the incoming client request");
					proxyRequest.ContentLength = (long)totalEntityBodyLength;
				}
				else
				{
					if (totalEntityBodyLength == -1 || (flag && totalEntityBodyLength == 0))
					{
						proxyRequest.SendChunked = true;
					}
					else
					{
						proxyRequest.ContentLength = (long)totalEntityBodyLength;
					}
					ULS.SendTraceTag(873756U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Verbose, "Size of data: '{0}' bytes", new object[] { totalEntityBodyLength });
					IAsyncResult asyncResult = proxyRequest.BeginGetRequestStream(null, null);
					if (!asyncResult.AsyncWaitHandle.WaitOne(settings.RequestTimeout))
					{
						throw new TimeoutException("Request timed out while getting request stream");
					}
					using (Stream stream = proxyRequest.EndGetRequestStream(asyncResult))
					{
						SPRoutingReverseProxy.CopyRequestStream(state.HttpWorkerRequest, stream, settings);
					}
				}
			}
		}

		// Token: 0x060079D8 RID: 31192 RVA: 0x003840E8 File Offset: 0x003822E8
		private static void CopyRequestStream(HttpWorkerRequest workerRequest, Stream copyTo, SPRequestManagementSettings settings)
		{
			byte[] array = null;
			SPRoutingReverseProxy.s_WriterBlobs.TryDequeue(out array);
			if (array == null)
			{
				array = new byte[settings.RequestBufferLength];
			}
			try
			{
				byte[] preloadedEntityBody = workerRequest.GetPreloadedEntityBody();
				if (preloadedEntityBody != null)
				{
					copyTo.Write(preloadedEntityBody, 0, preloadedEntityBody.Length);
				}
				int num;
				while ((num = workerRequest.ReadEntityBody(array, array.Length)) > 0)
				{
					copyTo.Write(array, 0, num);
				}
			}
			finally
			{
				if (SPRoutingReverseProxy.s_WriterBlobs.Count < settings.MaxRequestBufferCount)
				{
					SPRoutingReverseProxy.s_WriterBlobs.Enqueue(array);
				}
			}
		}

		// Token: 0x060079D9 RID: 31193 RVA: 0x00384174 File Offset: 0x00382374
		private static void CopyStreamToStream(Stream copyFrom, Stream copyTo, SPRequestManagementSettings settings)
		{
			byte[] array = null;
			SPRoutingReverseProxy.s_WriterBlobs.TryDequeue(out array);
			if (array == null)
			{
				array = new byte[settings.RequestBufferLength];
			}
			try
			{
				int num;
				while ((num = copyFrom.Read(array, 0, array.Length)) > 0)
				{
					copyTo.Write(array, 0, num);
				}
			}
			finally
			{
				if (SPRoutingReverseProxy.s_WriterBlobs.Count < settings.MaxRequestBufferCount)
				{
					SPRoutingReverseProxy.s_WriterBlobs.Enqueue(array);
				}
			}
		}

		// Token: 0x060079DA RID: 31194 RVA: 0x003841EC File Offset: 0x003823EC
		private static string GetRoutedHeaderString()
		{
			return "SPRouted_" + SPFarm.LocalOrThrow.Id.ToString();
		}

		// Token: 0x060079DB RID: 31195 RVA: 0x0038421C File Offset: 0x0038241C
		private static void CopyRequestHeaders(SPRoutingMachineInfo target, HttpRequest from, HttpWebRequest to)
		{
			ULS.SendTraceTag(106504U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Verbose, "Copying incoming headers to outgoing request");
			WebHeaderCollection webHeaderFromNameValue = SPRequestManagementUtility.GetWebHeaderFromNameValue(from.Headers);
			foreach (string text in webHeaderFromNameValue.AllKeys)
			{
				if (SPRoutingReverseProxy.RestrictedRequestHeaders[text] != null)
				{
					ULS.SendTraceTag(796758U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.VerboseEx, "Copy request restricted header '{0}' found, cannot append but manual copy may occur.", new object[] { text });
				}
				else
				{
					string text2 = webHeaderFromNameValue[text];
					ULS.SendTraceTag(796759U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.VerboseEx, "Copying request header '{0}' with value '{1}'", new object[] { text, text2 });
					to.Headers[text] = text2;
				}
			}
			SPRoutingReverseProxy.CopyRequestHeaderConnection(webHeaderFromNameValue, to);
			SPRoutingReverseProxy.CopyRequestHeaderFrontEndHttps(from, to);
			SPRoutingReverseProxy.CopyRequestHeaderIfModifiedSince(webHeaderFromNameValue, to);
			SPRoutingReverseProxy.CopyRequestHeaderRange(webHeaderFromNameValue, to);
			SPRoutingReverseProxy.CopyRequestHeaderXForwarded(from, webHeaderFromNameValue, to);
			SPRoutingReverseProxy.CopyRequestHeaderXFdClientIp(from, webHeaderFromNameValue, to);
			if (!string.IsNullOrEmpty(from.ContentType) && !SPRequestManagementUtility.ContainsBadHeaderCharacters(from.ContentType))
			{
				ULS.SendTraceTag(796760U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.VerboseEx, "Setting request ContentType to '{0}'", new object[] { from.ContentType });
				to.ContentType = from.ContentType;
			}
			if (from.AcceptTypes != null && from.AcceptTypes.Length > 0)
			{
				string text3 = string.Join(", ", from.AcceptTypes);
				if (!SPRequestManagementUtility.ContainsBadHeaderCharacters(text3))
				{
					ULS.SendTraceTag(796761U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.VerboseEx, "Setting request Accept to '{0}'", new object[] { text3 });
					to.Accept = text3;
				}
			}
			if (from.UrlReferrer != null)
			{
				string originalString = from.UrlReferrer.OriginalString;
				if (!SPRequestManagementUtility.ContainsBadHeaderCharacters(originalString))
				{
					ULS.SendTraceTag(796762U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.VerboseEx, "Setting request Referrer to '{0}'", new object[] { originalString });
					to.Referer = originalString;
				}
			}
			if (!string.IsNullOrEmpty(target.OutgoingHost))
			{
				to.Host = target.OutgoingHost;
			}
			else if (!string.IsNullOrEmpty(webHeaderFromNameValue[HttpRequestHeader.Host]) && !SPRequestManagementUtility.ContainsBadHeaderCharacters(webHeaderFromNameValue[HttpRequestHeader.Host]))
			{
				ULS.SendTraceTag(796767U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.VerboseEx, "Setting request Host to '{0}'", new object[] { webHeaderFromNameValue[HttpRequestHeader.Host] });
				to.Host = webHeaderFromNameValue[HttpRequestHeader.Host];
			}
			if (!string.IsNullOrEmpty(webHeaderFromNameValue[HttpRequestHeader.Expect]) && !string.Equals(webHeaderFromNameValue[HttpRequestHeader.Expect], "100-continue", StringComparison.OrdinalIgnoreCase))
			{
				ULS.SendTraceTag(1053571U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.VerboseEx, "Setting request Expect to '{0}'", new object[] { webHeaderFromNameValue[HttpRequestHeader.Expect] });
				to.Expect = webHeaderFromNameValue[HttpRequestHeader.Expect];
			}
			DateTime dateTime;
			if (!string.IsNullOrEmpty(webHeaderFromNameValue[HttpRequestHeader.Date]) && DateTime.TryParse(webHeaderFromNameValue[HttpRequestHeader.Date], out dateTime))
			{
				ULS.SendTraceTag(1443849U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.VerboseEx, "Setting request Date to '{0}'", new object[] { webHeaderFromNameValue[HttpRequestHeader.Date] });
				to.Date = dateTime;
			}
			if (!SPRequestManagementUtility.ContainsBadHeaderCharacters(from.UserAgent))
			{
				ULS.SendTraceTag(796768U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.VerboseEx, "Setting request UserAgent to '{0}'", new object[] { from.UserAgent });
				to.UserAgent = from.UserAgent;
			}
			if (!SPRequestManagementUtility.ContainsBadHeaderCharacters(from.HttpMethod))
			{
				ULS.SendTraceTag(796769U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.VerboseEx, "Setting request Method to '{0}'", new object[] { from.HttpMethod });
				to.Method = from.HttpMethod;
			}
			if (!SPRequestManagementUtility.ContainsBadHeaderCharacters(from.ContentType))
			{
				ULS.SendTraceTag(2377569U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.VerboseEx, "Setting request ContentType to '{0}'", new object[] { from.HttpMethod });
				to.ContentType = from.ContentType;
			}
		}

		// Token: 0x060079DC RID: 31196 RVA: 0x00384618 File Offset: 0x00382818
		private static void CopyRequestHeaderConnection(WebHeaderCollection fromCollection, HttpWebRequest to)
		{
			if (!string.IsNullOrEmpty(fromCollection[HttpRequestHeader.Connection]))
			{
				string text = fromCollection[HttpRequestHeader.Connection];
				bool flag = text.IndexOf("Keep-Alive", StringComparison.OrdinalIgnoreCase) != -1;
				bool flag2 = text.IndexOf("Close", StringComparison.OrdinalIgnoreCase) != -1;
				if (flag)
				{
					ULS.SendTraceTag(796764U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.VerboseEx, "Setting request KeepAlive to '{0}'", new object[] { "true" });
					to.KeepAlive = true;
					return;
				}
				if (flag2)
				{
					ULS.SendTraceTag(796765U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.VerboseEx, "Setting request KeepAlive to '{0}'", new object[] { "false" });
					to.KeepAlive = false;
					return;
				}
				if (!flag && !flag2 && !SPRequestManagementUtility.ContainsBadHeaderCharacters(text))
				{
					ULS.SendTraceTag(796766U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.VerboseEx, "Setting request Connection to '{0}'", new object[] { text });
					to.Connection = text;
				}
			}
		}

		// Token: 0x060079DD RID: 31197 RVA: 0x0038470C File Offset: 0x0038290C
		private static void CopyRequestHeaderFrontEndHttps(HttpRequest from, HttpWebRequest to)
		{
			bool flag = from.Url.Scheme == Uri.UriSchemeHttps && to.RequestUri.Scheme != Uri.UriSchemeHttps;
			if (flag)
			{
				to.Headers.Set("FRONT-END-HTTPS", "on");
			}
		}

		// Token: 0x060079DE RID: 31198 RVA: 0x00384764 File Offset: 0x00382964
		private static void CopyRequestHeaderIfModifiedSince(WebHeaderCollection fromCollection, HttpWebRequest to)
		{
			if (!string.IsNullOrEmpty(fromCollection["If-Modified-Since"]))
			{
				string[] values = fromCollection.GetValues("If-Modified-Since");
				DateTime now = DateTime.Now;
				bool flag = false;
				foreach (string text in values)
				{
					if (DateTime.TryParse(text, out now))
					{
						flag = true;
						break;
					}
				}
				if (flag)
				{
					ULS.SendTraceTag(796763U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.VerboseEx, "Setting request IfModifiedSince to '{0}'", new object[] { now });
					to.IfModifiedSince = now;
				}
			}
		}

		// Token: 0x060079DF RID: 31199 RVA: 0x003847F8 File Offset: 0x003829F8
		private static void CopyRequestHeaderRange(WebHeaderCollection fromCollection, HttpWebRequest to)
		{
			if (!string.IsNullOrEmpty(fromCollection["Range"]))
			{
				string[] values = fromCollection.GetValues("Range");
				foreach (SPRangeHeaderValue sprangeHeaderValue in SPRequestManagementUtility.ParseRangeHeader(values))
				{
					if (sprangeHeaderValue.Start != null && sprangeHeaderValue.End != null)
					{
						to.AddRange(sprangeHeaderValue.Unit, sprangeHeaderValue.Start.Value, sprangeHeaderValue.End.Value);
					}
					else if (sprangeHeaderValue.Start != null && sprangeHeaderValue.End == null)
					{
						to.AddRange(sprangeHeaderValue.Unit, sprangeHeaderValue.Start.Value);
					}
					else if (sprangeHeaderValue.Start == null && sprangeHeaderValue.End != null)
					{
						to.AddRange(sprangeHeaderValue.Unit, -sprangeHeaderValue.End.Value);
					}
				}
			}
		}

		// Token: 0x060079E0 RID: 31200 RVA: 0x00384930 File Offset: 0x00382B30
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
				ULS.SendTraceTag(6411682U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Verbose, "Header '{0}' contains invalid character with value '{1}'", new object[] { "X-FD-ClientIP", text });
				return;
			}
			to.Headers["X-FD-ClientIP"] = text;
		}

		// Token: 0x060079E1 RID: 31201 RVA: 0x003849CC File Offset: 0x00382BCC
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
				text = string.Format(CultureInfo.InvariantCulture, "{0}, {1}", new object[] { text2, text });
			}
			if (SPRequestManagementUtility.ContainsBadHeaderCharacters(text))
			{
				ULS.SendTraceTag(2176157U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Verbose, "Header '{0}' contains invalid character with value '{1}'", new object[] { "X-Forwarded-For", text });
				return;
			}
			to.Headers["X-Forwarded-For"] = text;
		}

		// Token: 0x060079E2 RID: 31202 RVA: 0x00384A98 File Offset: 0x00382C98
		private static void CopyResponseHeaders(HttpWebResponse from, HttpResponse to, HttpRequest request)
		{
			ULS.SendTraceTag(1914891U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Verbose, "Copying proxy response headers to client response");
			HttpHeaderOverrideHelper.ClearAllOverrideHeaders(request);
			WebHeaderCollection webHeaderFromNameValue = SPRequestManagementUtility.GetWebHeaderFromNameValue(from.Headers);
			for (int i = 0; i < webHeaderFromNameValue.Count; i++)
			{
				string key = webHeaderFromNameValue.GetKey(i);
				if (SPRoutingReverseProxy.RestrictedResponseHeaders[key] != null)
				{
					ULS.SendTraceTag(796770U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.VerboseEx, "Copy response restricted header '{0}' found, cannot append", new object[] { key });
				}
				else
				{
					foreach (string text in webHeaderFromNameValue.GetValues(i))
					{
						ULS.SendTraceTag(796771U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.VerboseEx, "Copying response header '{0}' with value '{1}'", new object[] { key, text });
						HttpHeaderOverrideHelper.AddHeaderValue(request, key, text);
						to.AppendHeader(key, text);
					}
				}
			}
			string text2 = webHeaderFromNameValue[HttpResponseHeader.CacheControl];
			if (!string.IsNullOrEmpty(text2))
			{
				ULS.SendTraceTag(796800U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.VerboseEx, "Setting response CacheControl to '{0}'", new object[] { text2 });
				to.Headers["Cache-Control"] = text2;
			}
			ULS.SendTraceTag(796803U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.VerboseEx, "Setting response StatusCode to '{0}'", new object[] { from.StatusCode });
			to.StatusCode = (int)from.StatusCode;
			ULS.SendTraceTag(796804U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.VerboseEx, "Setting response StatusDescription to '{0}'", new object[] { from.StatusDescription });
			to.StatusDescription = from.StatusDescription;
		}

		// Token: 0x060079E3 RID: 31203 RVA: 0x00384C48 File Offset: 0x00382E48
		private static void FixResponseHeaders(HttpWebResponse proxyResponse, HttpWebRequest proxyRequest, HttpRequest incoming, HttpResponse outgoing, SPRoutingMachineInfo finalTarget)
		{
			if (proxyResponse.Headers[HttpResponseHeader.ContentLocation] != null)
			{
				Uri uri = null;
				bool flag = false;
				bool flag2 = false;
				if (Uri.TryCreate(proxyResponse.Headers[HttpResponseHeader.ContentLocation], UriKind.Absolute, out uri))
				{
					ULS.SendTraceTag(1583045U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.VerboseEx, "Found Absolute Header URI '{0}'", new object[] { proxyResponse.Headers[HttpResponseHeader.ContentLocation] });
					flag = true;
				}
				else if (Uri.TryCreate(proxyRequest.RequestUri, proxyResponse.Headers[HttpResponseHeader.ContentLocation], out uri))
				{
					ULS.SendTraceTag(1583046U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.VerboseEx, "Found Relative Header URI '{0}'", new object[] { proxyResponse.Headers[HttpResponseHeader.ContentLocation] });
					flag2 = true;
					flag = true;
				}
				if (flag)
				{
					outgoing.Headers["Content-Location"] = SPRoutingReverseProxy.GetReverseMappedUriString(uri, incoming.Url, finalTarget, flag2);
					ULS.SendTraceTag(796754U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Verbose, "Content-Location header changed from '{0}' to '{1}'", new object[]
					{
						proxyResponse.Headers[HttpResponseHeader.ContentLocation],
						outgoing.Headers["Content-Location"]
					});
				}
			}
			if (proxyResponse.Headers[HttpResponseHeader.Location] != null)
			{
				Uri uri2 = null;
				bool flag3 = false;
				bool flag4 = false;
				if (Uri.TryCreate(proxyResponse.Headers[HttpResponseHeader.Location], UriKind.Absolute, out uri2))
				{
					ULS.SendTraceTag(1583047U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.VerboseEx, "Found Absolute Header URI '{0}'", new object[] { proxyResponse.Headers[HttpResponseHeader.Location] });
					flag3 = true;
				}
				else if (Uri.TryCreate(proxyRequest.RequestUri, proxyResponse.Headers[HttpResponseHeader.Location], out uri2))
				{
					ULS.SendTraceTag(1583048U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.VerboseEx, "Found Relative Header URI '{0}'", new object[] { proxyResponse.Headers[HttpResponseHeader.Location] });
					flag4 = true;
					flag3 = true;
				}
				if (flag3)
				{
					outgoing.RedirectLocation = SPRoutingReverseProxy.GetReverseMappedUriString(uri2, incoming.Url, finalTarget, flag4);
					ULS.SendTraceTag(796755U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Verbose, "Location header changed from '{0}' to '{1}'", new object[]
					{
						proxyResponse.Headers[HttpResponseHeader.Location],
						outgoing.RedirectLocation
					});
				}
			}
		}

		// Token: 0x04004526 RID: 17702
		private const string c_SharePointRoutedHeaderPrefix = "SPRouted_";

		// Token: 0x04004527 RID: 17703
		private const string c_DisableDynamicCompression = "IIS_EnableDynamicCompression";

		// Token: 0x04004528 RID: 17704
		private const int c_DefaultHttpPort = 80;

		// Token: 0x04004529 RID: 17705
		private const int c_DefaultHttpsPort = 443;

		// Token: 0x0400452A RID: 17706
		private const string c_ConnectionHeaderValue = "Connection";

		// Token: 0x0400452B RID: 17707
		private const string c_ExpectHeaderValue = "Expect";

		// Token: 0x0400452C RID: 17708
		private const string c_ExpectHeader100ContinueValue = "100-continue";

		// Token: 0x0400452D RID: 17709
		private const string c_ConnectionKeepAliveHeaderValue = "Keep-Alive";

		// Token: 0x0400452E RID: 17710
		private const string c_ConnectionCloseHeaderValue = "Close";

		// Token: 0x0400452F RID: 17711
		private const string c_FrontEndHttpsHeaderOnValue = "on";

		// Token: 0x04004530 RID: 17712
		private const string c_CacheControlHeaderKey = "Cache-Control";

		// Token: 0x04004531 RID: 17713
		private const string c_ProxyConnectionHeaderKey = "Proxy-Connection";

		// Token: 0x04004532 RID: 17714
		private const string c_XPoweredByHeaderKey = "X-Powered-By";

		// Token: 0x04004533 RID: 17715
		private const string c_XForwardedForHeaderKey = "X-Forwarded-For";

		// Token: 0x04004534 RID: 17716
		private const string c_ContentLocationHeaderKey = "Content-Location";

		// Token: 0x04004535 RID: 17717
		private const string c_IfModifiedSinceHeaderKey = "If-Modified-Since";

		// Token: 0x04004536 RID: 17718
		private const string c_SetCookieHeaderKey = "Set-Cookie";

		// Token: 0x04004537 RID: 17719
		private const string c_FrontEndHttpsHeaderKey = "FRONT-END-HTTPS";

		// Token: 0x04004538 RID: 17720
		private const string c_RangeHeaderKey = "Range";

		// Token: 0x04004539 RID: 17721
		private const string c_XFdClientIpHeaderKey = "X-FD-ClientIP";

		// Token: 0x0400453A RID: 17722
		internal const string c_WwwAuthenticateHeaderKey = "WWW-Authenticate";

		// Token: 0x0400453B RID: 17723
		private static WebHeaderCollection s_RestrictedRequestHeaders;

		// Token: 0x0400453C RID: 17724
		private static WebHeaderCollection s_RestrictedResponseHeaders;

		// Token: 0x0400453D RID: 17725
		private static ConcurrentQueue<byte[]> s_WriterBlobs = new ConcurrentQueue<byte[]>();
	}
}
