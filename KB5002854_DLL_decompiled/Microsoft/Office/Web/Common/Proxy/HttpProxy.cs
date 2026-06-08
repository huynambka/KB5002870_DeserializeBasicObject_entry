using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.IO;
using System.Net;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using Microsoft.Office.Web.Common.HttpUtils;
using Microsoft.Office.Web.Common.Util;

namespace Microsoft.Office.Web.Common.Proxy;

public class HttpProxy : IHttpProxy
{
	private readonly Func<IEnumerable<Tuple<string, string>>> _additionalOutgoingHeaders;

	private readonly Func<Uri> _createOutgoingUri;

	private readonly bool _useResponseFlush;

	private readonly Action<HttpResponseBase, IHttpWebResponse> _additionalResponseHandling;

	private readonly Action<IHttpWebRequest> _additionalRequestHandling;

	public HttpProxy(Func<IEnumerable<Tuple<string, string>>> additionalOutgoingHeaders, Func<Uri> createOutgoingUri, bool useResponseFlush, Action<IHttpWebRequest> additionalRequestHandling, Action<HttpResponseBase, IHttpWebResponse> additionalResponseHandling)
	{
		_additionalOutgoingHeaders = additionalOutgoingHeaders;
		_createOutgoingUri = createOutgoingUri;
		_useResponseFlush = useResponseFlush;
		_additionalRequestHandling = additionalRequestHandling;
		_additionalResponseHandling = additionalResponseHandling;
	}

	public async Task ProcessRequestAsync(HttpContextBase httpContext)
	{
		HttpRequestBase request = httpContext.Request;
		HttpResponseBase incomingResponse = httpContext.Response;
		try
		{
			if (_useResponseFlush)
			{
				request.Headers.Remove("Accept-Encoding");
			}
			Uri outgoingUri = _createOutgoingUri();
			Log.TraceTag(17856717u, (LogCategory)478, Log.Level.Verbose, "Processing http request");
			int timeout = checked(Config.GetValue("RtcProxyTimeoutInSeconds", 120) * 1000);
			using CancellationTokenSource cts = new CancellationTokenSource();
			IProgress<bool> progress = TaskHelper.CancelIfNoProgress(cts, timeout);
			await CopyResponseAndAddRtcProxyHeader(await ReceiveResponse(await SendRequest(request, outgoingUri, _additionalOutgoingHeaders(), _additionalRequestHandling, cts.Token, progress), progress), incomingResponse, _useResponseFlush ? new Func<Task>(incomingResponse.FlushAsync) : ((Func<Task>)(() => TaskHelper.CompletedTask)), _additionalResponseHandling, cts.Token, progress);
		}
		catch (Exception ex)
		{
			ExceptionReporting.ReportExceptionTag(4474145u, (LogCategory)478, ex, "Exception while proxying regular http request");
			if (ex.IsFatal())
			{
				throw;
			}
			try
			{
				httpContext.Response.Clear();
				httpContext.Response.StatusCode = 500;
			}
			catch (HttpException arg)
			{
				if (ex.IsFatal())
				{
					throw;
				}
				Log.TraceTag(17856718u, (LogCategory)478, Log.Level.Info, $"Exception while clearing response [{arg}]. Ignoring.");
			}
		}
	}

	public static Task<IHttpWebRequest> SendRequest(HttpRequestBase incomingRequest, Uri outgoingUri, IEnumerable<Tuple<string, string>> additionalRequestHeaders, CancellationToken token, IProgress<bool> progress, string methodOverride = null, bool allowWriteStreamBuffering = true)
	{
		return SendRequest(incomingRequest, outgoingUri, additionalRequestHeaders, delegate
		{
		}, token, progress, methodOverride, allowWriteStreamBuffering);
	}

	private static async Task<IHttpWebRequest> SendRequest(HttpRequestBase incomingRequest, Uri outgoingUri, IEnumerable<Tuple<string, string>> additionalRequestHeaders, Action<IHttpWebRequest> additionalRequestHandling, CancellationToken token, IProgress<bool> progress, string methodOverride = null, bool allowWriteStreamBuffering = true)
	{
		string httpMethod = incomingRequest.HttpMethod;
		if (Config.GetValue("WordEditorIncreaseGzipCompressionLevelForAdditionalResourcesIsEnabled", defaultValue: false) || ConfigSettingsUtil.IsDynamicGzipEnabledInExcel(incomingRequest.Headers))
		{
			List<Tuple<string, string>> list = new List<Tuple<string, string>>(additionalRequestHeaders);
			list.Add(Tuple.Create<string, string>("Accept-Encoding", null));
			list.Add(Tuple.Create<string, string>("X-Frontdoor-Accept-Encoding", null));
			additionalRequestHeaders = list;
		}
		if (httpMethod != "GET" && httpMethod != "POST")
		{
			throw new ArgumentException($"Unsupported http method: {httpMethod}");
		}
		IHttpWebRequest outgoingRequest = CreateWebRequestWrapper(outgoingUri);
		outgoingRequest.Method = methodOverride ?? httpMethod;
		additionalRequestHandling(outgoingRequest);
		outgoingRequest.ServicePoint.Expect100Continue = false;
		CopyRequestHeaders(incomingRequest, outgoingRequest, additionalRequestHeaders);
		await CopyRequestStream(incomingRequest.InputStream, outgoingRequest, token, progress, allowWriteStreamBuffering).ConfigureAwait(continueOnCapturedContext: false);
		return outgoingRequest;
	}

	private static async Task CopyRequestStream(Stream incomingRequestStream, IHttpWebRequest outgoingRequest, CancellationToken token, IProgress<bool> progress, bool allowWriteStreamBuffering)
	{
		if (outgoingRequest.Method == "POST")
		{
			outgoingRequest.SendChunked = true;
			outgoingRequest.AllowWriteStreamBuffering = allowWriteStreamBuffering;
			progress.Report(value: true);
			using Stream requestStream = await outgoingRequest.GetRequestStreamAsync().ConfigureAwait(continueOnCapturedContext: false);
			progress.Report(value: true);
			await ProxyUtils.CopyStreamAsync(incomingRequestStream, requestStream, null, token, progress).ConfigureAwait(continueOnCapturedContext: false);
		}
	}

	public static async Task<IHttpWebResponse> ReceiveResponse(IHttpWebRequest outgoingRequest, IProgress<bool> progress)
	{
		progress.Report(value: true);
		try
		{
			return (IHttpWebResponse)(await outgoingRequest.GetResponseAsync());
		}
		catch (WebException ex)
		{
			HttpWebResponse obj = ex.Response as HttpWebResponse;
			if (obj == null)
			{
				throw;
			}
			return new HttpWebResponseWrapper(obj);
		}
	}

	internal static Task CopyResponseAndAddRtcProxyHeader(IHttpWebResponse response, HttpResponseBase incomingResponse, Func<Task> flush, Action<HttpResponseBase, IHttpWebResponse> additionalResponseHandling, CancellationToken token, IProgress<bool> progress)
	{
		return CopyResponse(response, incomingResponse, flush, token, progress, CopyResponseHeadersAndAddRtcProxyHeader, additionalResponseHandling);
	}

	public static Task CopyResponse(IHttpWebResponse response, HttpResponseBase incomingResponse, Func<Task> flush, CancellationToken token, IProgress<bool> progress)
	{
		return CopyResponse(response, incomingResponse, flush, token, progress, CopyResponseHeaders, delegate
		{
		});
	}

	internal static async Task CopyResponse(IHttpWebResponse response, HttpResponseBase incomingResponse, Func<Task> flush, CancellationToken token, IProgress<bool> progress, Action<HttpResponseBase, IHttpWebResponse> copyResponseHeadersDelegate, Action<HttpResponseBase, IHttpWebResponse> additionalResponseHandling)
	{
		copyResponseHeadersDelegate(incomingResponse, response);
		additionalResponseHandling(incomingResponse, response);
		progress.Report(value: true);
		using Stream responseStream = response.GetResponseStream();
		await ProxyUtils.CopyStreamAsync(responseStream, incomingResponse.OutputStream, flush, token, progress);
	}

	protected static IHttpWebRequest CreateWebRequestWrapper(Uri uri)
	{
		return new HttpWebRequestWrapper((HttpWebRequest)WebRequest.Create(uri));
	}

	internal static void CopyRequestHeaders(HttpRequestBase incomingRequest, IHttpWebRequest outgoingRequest, IEnumerable<Tuple<string, string>> additionalOutgoingHeaders)
	{
		CopyHeaders(incomingRequest.Headers, outgoingRequest.Headers);
		if (!string.IsNullOrEmpty(incomingRequest.Headers["Accept"]))
		{
			outgoingRequest.Accept = incomingRequest.Headers["Accept"];
		}
		outgoingRequest.ContentType = incomingRequest.ContentType;
		string text = incomingRequest.Headers["Expect"];
		if (!string.IsNullOrEmpty(text))
		{
			if (text.ToUpperInvariant().IndexOf("100-CONTINUE", StringComparison.Ordinal) != -1)
			{
				outgoingRequest.ServicePoint.Expect100Continue = true;
			}
			else
			{
				outgoingRequest.Expect = text;
			}
		}
		if (incomingRequest.UrlReferrer != null)
		{
			outgoingRequest.Referer = incomingRequest.UrlReferrer.AbsoluteUri;
		}
		outgoingRequest.UserAgent = incomingRequest.UserAgent;
		foreach (Tuple<string, string> additionalOutgoingHeader in additionalOutgoingHeaders)
		{
			if (additionalOutgoingHeader.Item2 != null)
			{
				outgoingRequest.Headers[additionalOutgoingHeader.Item1] = additionalOutgoingHeader.Item2;
			}
			else
			{
				outgoingRequest.Headers.Remove(additionalOutgoingHeader.Item1);
			}
		}
	}

	internal static void CopyResponseHeaders(HttpResponseBase incomingResponse, IHttpWebResponse response)
	{
		incomingResponse.StatusCode = (int)response.StatusCode;
		incomingResponse.StatusDescription = response.StatusDescription;
		CopyHeaders(response.Headers, incomingResponse.Headers);
		incomingResponse.ContentType = response.ContentType;
	}

	internal static void CopyResponseHeadersAndAddRtcProxyHeader(HttpResponseBase incomingResponse, IHttpWebResponse response)
	{
		CopyResponseHeaders(incomingResponse, response);
		if (!string.IsNullOrEmpty(ServiceInstanceFinder.MachineId))
		{
			incomingResponse.Headers["X-OfficeRtcProxy"] = ServiceInstanceFinder.MachineId;
		}
	}

	internal static void CopyHeaders(NameValueCollection incomingHeaders, NameValueCollection outgoingHeaders)
	{
		foreach (string item in ProxyUtils.CopyableHeaders(incomingHeaders))
		{
			outgoingHeaders[item] = incomingHeaders[item];
		}
	}
}
