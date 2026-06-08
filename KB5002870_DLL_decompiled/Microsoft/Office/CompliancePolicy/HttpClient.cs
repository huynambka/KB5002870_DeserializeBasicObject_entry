using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net;
using System.Security;
using System.Text;
using System.Threading;

namespace Microsoft.Office.CompliancePolicy;

internal class HttpClient : IDisposable
{
	private delegate IAsyncResult AsyncRequest(object state, AsyncCallback callback, params object[] args);

	private delegate Exception AsyncCallbackAction(IAsyncResult asyncResult);

	private enum Breadcrumbs
	{
		EnterBeginDownload = 1,
		EnterEndDownload = 2,
		EnterResponseCallback = 3,
		EnterReadCallback = 4,
		EnterWriteCallback = 5,
		EnterTimeoutCallback = 6,
		EnterTryClose = 7,
		EnterRequestCallback = 8,
		LeaveBeginDownload = 10,
		LeaveEndDownload = 11,
		LeaveResponseCallback = 12,
		LeaveReadCallback = 13,
		LeaveWriteCallback = 14,
		LeaveTimeoutCallback = 15,
		LeaveTryClose = 16,
		LeaveRequestCallback = 17,
		CrashOnAnotherThread = 20
	}

	public const string BPropPatchMethod = "BPROPPATCH";

	public const string DeleteMethod = "DELETE";

	public const string LockMethod = "LOCK";

	public const string MoveMethod = "MOVE";

	public const string PropFindMethod = "PROPFIND";

	public const string PropPatchMethod = "PROPPATCH";

	public const string SearchMethod = "SEARCH";

	public const string UnLockMethod = "UNLOCK";

	private const string Seperator = " ";

	private const string OperationCompleted = "Operation Completed";

	private const string ClientDisposed = "Client Disposed";

	private const string IfHeader = "If";

	private const int BufferSize = 4096;

	private const int NumberOfBreadcrumbs = 64;

	private static List<string> verbsWithBody = new List<string>(12) { "BPROPPATCH", "LOCK", "MKCOL", "POST", "PROPFIND", "PROPPATCH", "PUT", "SEARCH", "UNLOCK" };

	private readonly ExecutionLog protocolLog;

	private readonly AsyncCallback responseCallBack;

	private readonly AsyncCallback requestCallBack;

	private readonly AsyncCallback readResponseCallBack;

	private readonly AsyncCallback writeResponseCallBack;

	private readonly AsyncCallback readRequestCallBack;

	private readonly AsyncCallback writeRequestCallBack;

	private object syncRoot = new object();

	private bool sessionClosing;

	private bool completedSynchronously;

	private HttpWebRequest httpWebRequest;

	private Stream httpResponseStream;

	private Stream responseStream;

	private Stream httpRequestStream;

	private Stream requestStream;

	private byte[] buffer;

	private Breadcrumbs<Breadcrumbs> breadcrumbs;

	private long httpWebResponseContentLength;

	private DateTime? lastModified;

	private string eTag;

	private long bytesReceived;

	private long bytesUploaded;

	private Timer timeoutTimer;

	private IAsyncResult pendingAsyncResult;

	private DateTime requestTimeout;

	private Uri responseUri;

	private Uri lastKnownRequestedUri;

	private HttpStatusCode statusCode;

	private WebHeaderCollection responseHeaders;

	private CookieCollection cookies;

	private HttpSessionConfig sessionConfig;

	private int urlRedirections;

	private bool doesRequestContainsBody;

	private volatile bool disposed;

	public Uri LastKnownRequestedUri
	{
		get
		{
			CheckDisposed();
			return lastKnownRequestedUri;
		}
	}

	internal bool CompletedSynchronously
	{
		get
		{
			CheckDisposed();
			return completedSynchronously;
		}
	}

	private byte[] Buffer
	{
		get
		{
			if (buffer == null)
			{
				buffer = new byte[4096];
			}
			return buffer;
		}
	}

	public event EventHandler<HttpWebRequestEventArgs> SendingRequest;

	public event EventHandler<HttpWebResponseEventArgs> ResponseReceived;

	public event EventHandler<DownloadCompleteEventArgs> DownloadCompleted;

	public HttpClient(ExecutionLog protocolLog = null)
	{
		responseCallBack = WrapCallbackWithUnhandledExceptionRedirect(ResponseCallBack);
		requestCallBack = WrapCallbackWithUnhandledExceptionRedirect(RequestCallBack);
		readResponseCallBack = WrapCallbackWithUnhandledExceptionRedirect(ReadResponseCallBack);
		writeRequestCallBack = WrapCallbackWithUnhandledExceptionRedirect(WriteRequestCallBack);
		writeResponseCallBack = WriteResponseCallBack;
		readRequestCallBack = ReadRequestCallBack;
		breadcrumbs = new Breadcrumbs<Breadcrumbs>(64);
		timeoutTimer = new Timer(TimeoutCallback, null, -1, -1);
		this.protocolLog = protocolLog;
	}

	~HttpClient()
	{
		Dispose(disposing: false);
	}

	public ICancelableAsyncResult BeginDownload(Uri url, AsyncCallback requestCallback, object state)
	{
		return BeginDownload(url, new HttpSessionConfig(), requestCallback, state);
	}

	public ICancelableAsyncResult BeginDownload(Uri url, int timeoutInterval, AsyncCallback requestCallback, object state)
	{
		return BeginDownload(url, new HttpSessionConfig(timeoutInterval), requestCallback, state);
	}

	public ICancelableAsyncResult BeginDownload(Uri url, HttpSessionConfig sessionConfig, AsyncCallback requestCallback, object state)
	{
		CheckDisposed();
		breadcrumbs.Drop(Breadcrumbs.EnterBeginDownload);
		InitializeState(sessionConfig);
		Exception ex = null;
		CancelableHttpAsyncResult cancelableHttpAsyncResult = new CancelableHttpAsyncResult(requestCallback, state, this);
		lastKnownRequestedUri = url;
		try
		{
			ex = BeginDownloadAction(url, cancelableHttpAsyncResult);
		}
		catch (WebException ex2)
		{
			ex = ex2;
		}
		catch (SecurityException ex3)
		{
			ex = ex3;
		}
		catch (IOException ex4)
		{
			ex = ex4;
		}
		catch (HttpWebRequestException ex5)
		{
			ex = ex5;
		}
		HandleException(cancelableHttpAsyncResult, ex);
		breadcrumbs.Drop(Breadcrumbs.LeaveBeginDownload);
		return cancelableHttpAsyncResult;
	}

	public DownloadResult EndDownload(ICancelableAsyncResult asyncResult)
	{
		CheckDisposed();
		breadcrumbs.Drop(Breadcrumbs.EnterEndDownload);
		CancelableHttpAsyncResult cancelableHttpAsyncResult = (CancelableHttpAsyncResult)asyncResult;
		SetEndCalled(cancelableHttpAsyncResult);
		if (!cancelableHttpAsyncResult.IsCompleted)
		{
			cancelableHttpAsyncResult.AsyncWaitHandle.WaitOne();
		}
		if (this.DownloadCompleted != null)
		{
			this.DownloadCompleted(this, new DownloadCompleteEventArgs(bytesReceived, bytesUploaded));
		}
		DownloadResult downloadResult = new DownloadResult(cancelableHttpAsyncResult.Exception);
		if (downloadResult.IsSucceeded || sessionConfig.ReadWebExceptionResponseStream)
		{
			if (responseStream != null)
			{
				responseStream.Seek(0L, SeekOrigin.Begin);
				downloadResult.ResponseStream = responseStream;
				responseStream = null;
			}
			downloadResult.LastModified = lastModified;
			downloadResult.ETag = eTag;
			downloadResult.BytesDownloaded = bytesReceived;
			downloadResult.ResponseUri = responseUri;
			downloadResult.StatusCode = statusCode;
			downloadResult.ResponseHeaders = responseHeaders;
			downloadResult.Cookies = cookies;
		}
		downloadResult.LastKnownRequestedUri = lastKnownRequestedUri;
		breadcrumbs.Drop(Breadcrumbs.LeaveEndDownload);
		LogDebug("Download IsSucceeded {0}", downloadResult.IsSucceeded);
		return downloadResult;
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	internal static string GetDisconnectReason(Exception exception)
	{
		if (exception == null)
		{
			return "Operation Completed";
		}
		return string.Format(CultureInfo.InvariantCulture, "Download Failure: {0},{1}", new object[2]
		{
			exception.GetType(),
			exception.Message
		});
	}

	internal bool TryClose(string reason)
	{
		CheckDisposed();
		breadcrumbs.Drop(Breadcrumbs.EnterTryClose);
		lock (syncRoot)
		{
			if (sessionClosing)
			{
				LogDebug("Session Close already initiated ...");
				return false;
			}
			sessionClosing = true;
			if (httpWebRequest != null)
			{
				httpWebRequest.Abort();
				httpWebRequest = null;
			}
			if (httpRequestStream != null)
			{
				try
				{
					httpRequestStream.Flush();
					httpRequestStream.Dispose();
					httpRequestStream = null;
				}
				catch (WebException ex)
				{
					httpRequestStream = null;
					LogError("this.httpRequestStream.Dispose() hit exception: {0}", ex);
				}
			}
			requestStream = null;
			if (httpResponseStream != null)
			{
				httpResponseStream.Flush();
				httpResponseStream.Dispose();
				httpResponseStream = null;
				LogDebug("HttpResponseStream is Closed");
			}
			if (!string.Equals(reason, "Operation Completed", StringComparison.OrdinalIgnoreCase) && responseStream != null)
			{
				responseStream.Flush();
				responseStream.Dispose();
				responseStream = null;
				LogDebug("ResponseStream is Closed");
			}
			UnRegisterTimeout();
			LogDisconnect(reason);
		}
		LogDebug("Session Closed Successfully");
		breadcrumbs.Drop(Breadcrumbs.LeaveTryClose);
		return true;
	}

	internal string GetBreadcrumbsSnapshot()
	{
		CheckDisposed();
		return breadcrumbs.ToString();
	}

	protected virtual void Dispose(bool disposing)
	{
		if (disposed)
		{
			return;
		}
		lock (syncRoot)
		{
			if (disposing)
			{
				TryClose("Client Disposed");
				timeoutTimer.Dispose();
				timeoutTimer = null;
			}
			disposed = true;
		}
	}

	protected virtual IAsyncResult BeginGetResponse(object state, AsyncCallback callback, params object[] args)
	{
		return httpWebRequest.BeginGetResponse(callback, state);
	}

	protected virtual IAsyncResult BeginGetRequestStream(object state, AsyncCallback callback, params object[] args)
	{
		return httpWebRequest.BeginGetRequestStream(callback, state);
	}

	protected void CheckDisposed()
	{
		if (disposed)
		{
			throw new ObjectDisposedException(GetType().ToString());
		}
	}

	private static void SetEndCalled(CancelableHttpAsyncResult asyncResult)
	{
		if (asyncResult.EndCalled)
		{
			throw new InvalidOperationException("The End function can only be called once for each asynchronous operation.");
		}
		asyncResult.EndCalled = true;
	}

	private static byte[] GetHeadersByteArray(WebHeaderCollection headerCollection)
	{
		if (headerCollection != null)
		{
			string s = headerCollection.ToString().Replace(Environment.NewLine, " ");
			return Encoding.ASCII.GetBytes(s);
		}
		return null;
	}

	private static bool IsRedirect(HttpStatusCode statusCode)
	{
		if (statusCode != HttpStatusCode.Found && statusCode != HttpStatusCode.MovedPermanently && statusCode != HttpStatusCode.MultipleChoices && statusCode != HttpStatusCode.TemporaryRedirect)
		{
			return statusCode == HttpStatusCode.SeeOther;
		}
		return true;
	}

	private void InitializeState(HttpSessionConfig sessionConfig)
	{
		urlRedirections = 0;
		bytesReceived = 0L;
		bytesUploaded = 0L;
		completedSynchronously = true;
		eTag = string.Empty;
		httpResponseStream = null;
		httpRequestStream = null;
		httpWebRequest = null;
		lastModified = null;
		responseStream = null;
		requestStream = null;
		sessionClosing = false;
		httpWebResponseContentLength = -1L;
		this.sessionConfig = sessionConfig;
		doesRequestContainsBody = string.Equals(this.sessionConfig.Method, "POST", StringComparison.OrdinalIgnoreCase) || IsaMethodWithBody();
	}

	private bool IsaMethodWithBody()
	{
		foreach (string item in verbsWithBody)
		{
			if (string.Compare(item, sessionConfig.Method, StringComparison.OrdinalIgnoreCase) == 0)
			{
				return true;
			}
		}
		return false;
	}

	private Exception BeginDownloadAction(Uri url, CancelableHttpAsyncResult cancelableAsyncResult)
	{
		Exception result = null;
		lock (syncRoot)
		{
			if (cancelableAsyncResult.IsCompleted)
			{
				return null;
			}
			if (sessionClosing)
			{
				return null;
			}
			if (!url.IsAbsoluteUri || (url.Scheme != Uri.UriSchemeHttp && url.Scheme != Uri.UriSchemeHttps))
			{
				result = new UnsupportedUriFormatException(url.ToString());
			}
			else
			{
				LogDebug("Download Start for: {0}", url.AbsoluteUri);
				httpWebRequest = (HttpWebRequest)WebRequest.Create(url);
				InitializeHttpSessionProperties();
				LogConnect(url.AbsoluteUri);
				LogSend(GetHeadersByteArray(httpWebRequest.Headers));
				if (doesRequestContainsBody && sessionConfig.RequestStream != null)
				{
					httpWebRequest.ContentType = sessionConfig.ContentType;
					httpWebRequest.ContentLength = sessionConfig.RequestStream.Length;
					requestStream = sessionConfig.RequestStream;
					BeginAsyncRequestWithTimeout(BeginGetRequestStreamAction, cancelableAsyncResult, requestCallBack);
				}
				else
				{
					BeginAsyncRequestWithTimeout(BeginGetResponseAction, cancelableAsyncResult, responseCallBack);
				}
			}
		}
		return result;
	}

	private void LogConnect(string context)
	{
		if (protocolLog != null)
		{
			protocolLog.LogOneEntry("HttpClient:Connect", null, ExecutionLog.EventType.Verbose, context, null);
		}
	}

	private void LogSend(byte[] data)
	{
		if (protocolLog != null)
		{
			protocolLog.LogOneEntry("HttpClient:Send", null, ExecutionLog.EventType.Information, Encoding.ASCII.GetString(data), null);
		}
	}

	private void LogReceive(byte[] data)
	{
		if (protocolLog != null)
		{
			protocolLog.LogOneEntry("HttpClient:Receive", null, ExecutionLog.EventType.Information, Encoding.ASCII.GetString(data), null);
		}
	}

	private void LogInformation(string informationString, bool isError = false)
	{
		if (protocolLog != null)
		{
			protocolLog.LogOneEntry("HttpClient", null, (!isError) ? ExecutionLog.EventType.Information : ExecutionLog.EventType.Error, informationString, null);
		}
	}

	private void LogDebug(string formatString, params object[] args)
	{
		string informationString = string.Format(CultureInfo.InvariantCulture, formatString, args);
		LogDebug(informationString);
	}

	private void LogDebug(string informationString)
	{
		LogInformation(informationString);
	}

	private void LogError(string formatString, params object[] args)
	{
		string errorString = string.Format(CultureInfo.InvariantCulture, formatString, args);
		LogError(errorString);
	}

	private void LogError(string errorString)
	{
		LogInformation(errorString, isError: true);
	}

	private void LogDisconnect(string reason)
	{
		if (protocolLog != null)
		{
			LogInformation("Bytes Downloaded: " + bytesReceived);
			protocolLog.LogOneEntry("HttpClient:Disconnect", null, ExecutionLog.EventType.Verbose, "Disconnect reason:" + reason, null);
		}
	}

	private void InitializeResponseStream()
	{
		responseStream = new MemoryStream();
	}

	private void InitializeHttpSessionProperties()
	{
		httpWebRequest.AllowAutoRedirect = !doesRequestContainsBody && sessionConfig.AllowAutoRedirect;
		httpWebRequest.AuthenticationLevel = sessionConfig.AuthenticationLevel;
		httpWebRequest.CachePolicy = sessionConfig.CachePolicy;
		httpWebRequest.Credentials = sessionConfig.Credentials;
		HttpWebRequest.DefaultMaximumErrorResponseLength = sessionConfig.DefaultMaximumErrorResponseLength;
		httpWebRequest.ImpersonationLevel = sessionConfig.ImpersonationLevel;
		httpWebRequest.KeepAlive = sessionConfig.KeepAlive;
		httpWebRequest.MaximumAutomaticRedirections = sessionConfig.MaximumAutomaticRedirections;
		httpWebRequest.MaximumResponseHeadersLength = sessionConfig.MaximumResponseHeadersLength;
		httpWebRequest.Method = sessionConfig.Method;
		httpWebRequest.Pipelined = sessionConfig.Pipelined;
		httpWebRequest.PreAuthenticate = sessionConfig.PreAuthenticate;
		httpWebRequest.ProtocolVersion = sessionConfig.ProtocolVersion;
		httpWebRequest.Proxy = sessionConfig.Proxy;
		httpWebRequest.UnsafeAuthenticatedConnectionSharing = sessionConfig.UnsafeAuthenticatedConnectionSharing;
		httpWebRequest.UserAgent = sessionConfig.UserAgent;
		if (!string.IsNullOrEmpty(sessionConfig.IfNoneMatch))
		{
			httpWebRequest.Headers.Add(HttpRequestHeader.IfNoneMatch, sessionConfig.IfNoneMatch);
		}
		if (sessionConfig.IfModifiedSince.HasValue)
		{
			httpWebRequest.IfModifiedSince = sessionConfig.IfModifiedSince.Value;
		}
		if (!string.IsNullOrEmpty(sessionConfig.IfHeader))
		{
			httpWebRequest.Headers.Add("If", sessionConfig.IfHeader);
		}
		if (sessionConfig.Headers != null)
		{
			httpWebRequest.Headers.Add(sessionConfig.Headers);
		}
		if (sessionConfig.ClientCertificates != null)
		{
			httpWebRequest.ClientCertificates = sessionConfig.ClientCertificates;
		}
		if (sessionConfig.CookieContainer != null)
		{
			httpWebRequest.CookieContainer = sessionConfig.CookieContainer;
		}
		if (sessionConfig.Rows.HasValue)
		{
			httpWebRequest.AddRange("rows", 0, sessionConfig.Rows.Value);
		}
		if (!string.IsNullOrEmpty(sessionConfig.Accept))
		{
			httpWebRequest.Accept = sessionConfig.Accept;
		}
		if (sessionConfig.Expect100Continue.HasValue)
		{
			httpWebRequest.ServicePoint.Expect100Continue = sessionConfig.Expect100Continue.Value;
		}
	}

	private void ResponseCallBack(object asyncResult)
	{
		breadcrumbs.Drop(Breadcrumbs.EnterResponseCallback);
		AsyncCallBack(ResponseCallBackAction, (IAsyncResult)asyncResult);
		breadcrumbs.Drop(Breadcrumbs.LeaveResponseCallback);
	}

	private Exception ResponseCallBackAction(IAsyncResult asyncResult)
	{
		Exception result = null;
		bool flag = false;
		bool flag2 = false;
		Uri url = null;
		CancelableHttpAsyncResult cancelableHttpAsyncResult = (CancelableHttpAsyncResult)asyncResult.AsyncState;
		lock (syncRoot)
		{
			if (cancelableHttpAsyncResult.IsCompleted)
			{
				return null;
			}
			if (sessionClosing)
			{
				return null;
			}
			UnRegisterTimeout();
			HttpWebResponse httpWebResponse = null;
			try
			{
				httpWebResponse = (HttpWebResponse)httpWebRequest.EndGetResponse(asyncResult);
			}
			catch (WebException ex)
			{
				if (!sessionConfig.ReadWebExceptionResponseStream || ex.Response == null)
				{
					throw;
				}
				httpWebResponse = (HttpWebResponse)ex.Response;
				cancelableHttpAsyncResult.Exception = ex;
			}
			LogDebug("Response Uri: {0}", httpWebResponse.ResponseUri);
			LogReceive(GetHeadersByteArray(httpWebResponse.Headers));
			this.ResponseReceived?.Invoke(this, new HttpWebResponseEventArgs(httpWebRequest, httpWebResponse));
			if (sessionConfig.AllowAutoRedirect && doesRequestContainsBody && IsRedirect(httpWebResponse.StatusCode))
			{
				LogDebug("Redirected to: {0}", httpWebResponse.Headers[HttpResponseHeader.Location]);
				if (urlRedirections < sessionConfig.MaximumAutomaticRedirections)
				{
					sessionConfig.RequestStream.Position = 0L;
					string text = httpWebResponse.Headers[HttpResponseHeader.Location];
					try
					{
						url = new Uri(text);
						urlRedirections++;
						lastKnownRequestedUri = url;
						flag2 = true;
					}
					catch (UriFormatException innerException)
					{
						result = new BadRedirectedUriException(text, innerException);
					}
				}
				else
				{
					result = new WebException("Too many automatic redirections were attempted.", null, WebExceptionStatus.ProtocolError, httpWebResponse);
				}
			}
			else
			{
				lastKnownRequestedUri = httpWebResponse.ResponseUri;
				if (sessionConfig.MaximumResponseBodyLength != -1 && sessionConfig.MaximumResponseBodyLength < httpWebResponse.ContentLength)
				{
					result = new DownloadLimitExceededException(sessionConfig.MaximumResponseBodyLength);
				}
				else
				{
					responseUri = httpWebResponse.ResponseUri;
					statusCode = httpWebResponse.StatusCode;
					responseHeaders = httpWebResponse.Headers;
					cookies = httpWebResponse.Cookies;
					httpWebResponseContentLength = httpWebResponse.ContentLength;
					string s = httpWebResponse.Headers[HttpResponseHeader.LastModified];
					if (DateTime.TryParse(s, out var result2))
					{
						lastModified = result2;
					}
					string text2 = httpWebResponse.Headers[HttpResponseHeader.ETag];
					if (!string.IsNullOrEmpty(text2) && text2.Length <= sessionConfig.MaxETagLength)
					{
						eTag = text2;
					}
					httpResponseStream = httpWebResponse.GetResponseStream();
					flag = true;
				}
			}
		}
		if (flag2)
		{
			result = BeginDownloadAction(url, cancelableHttpAsyncResult);
		}
		else if (flag)
		{
			BeginAsyncRequestWithTimeout(BeginRead, cancelableHttpAsyncResult, readResponseCallBack, httpResponseStream);
		}
		return result;
	}

	private void RequestCallBack(object asyncResult)
	{
		breadcrumbs.Drop(Breadcrumbs.EnterRequestCallback);
		AsyncCallBack(RequestCallBackAction, (IAsyncResult)asyncResult);
		breadcrumbs.Drop(Breadcrumbs.LeaveRequestCallback);
	}

	private Exception RequestCallBackAction(IAsyncResult asyncResult)
	{
		CancelableHttpAsyncResult cancelableHttpAsyncResult = (CancelableHttpAsyncResult)asyncResult.AsyncState;
		lock (syncRoot)
		{
			if (cancelableHttpAsyncResult.IsCompleted)
			{
				return null;
			}
			if (sessionClosing)
			{
				return null;
			}
			UnRegisterTimeout();
			httpRequestStream = httpWebRequest.EndGetRequestStream(asyncResult);
		}
		BeginAsyncRequestWithTimeout(BeginRead, cancelableHttpAsyncResult, readRequestCallBack, requestStream);
		return null;
	}

	private void ReadResponseCallBack(object asyncResult)
	{
		breadcrumbs.Drop(Breadcrumbs.EnterReadCallback);
		AsyncCallBack(ReadResponseCallBackAction, (IAsyncResult)asyncResult);
		breadcrumbs.Drop(Breadcrumbs.LeaveReadCallback);
	}

	private Exception ReadResponseCallBackAction(IAsyncResult asyncResult)
	{
		CancelableHttpAsyncResult cancelableHttpAsyncResult = (CancelableHttpAsyncResult)asyncResult.AsyncState;
		Exception result = null;
		bool flag = false;
		bool flag2 = false;
		int num = 0;
		lock (syncRoot)
		{
			if (cancelableHttpAsyncResult.IsCompleted)
			{
				return null;
			}
			if (sessionClosing)
			{
				return null;
			}
			UnRegisterTimeout();
			num = httpResponseStream.EndRead(asyncResult);
			if (num > 0)
			{
				bytesReceived += num;
				if (sessionConfig.MaximumResponseBodyLength != -1 && sessionConfig.MaximumResponseBodyLength < bytesReceived)
				{
					result = new DownloadLimitExceededException(sessionConfig.MaximumResponseBodyLength);
				}
				else if (httpWebResponseContentLength >= 0 && httpWebResponseContentLength < bytesReceived)
				{
					result = new ServerProtocolViolationException(httpWebResponseContentLength);
				}
				else
				{
					if (responseStream == null)
					{
						InitializeResponseStream();
					}
					flag2 = true;
				}
			}
			else
			{
				flag = TryClose("Operation Completed");
			}
		}
		if (flag2)
		{
			BeginAsyncRequestWithTimeout(BeginWrite, cancelableHttpAsyncResult, writeResponseCallBack, responseStream, num);
		}
		else if (flag)
		{
			LogDebug("Complete contents Downloaded");
			cancelableHttpAsyncResult.InvokeCompleted();
		}
		return result;
	}

	private void ReadRequestCallBack(IAsyncResult asyncResult)
	{
		breadcrumbs.Drop(Breadcrumbs.EnterReadCallback);
		AsyncCallBack(ReadRequestCallBackAction, asyncResult);
		breadcrumbs.Drop(Breadcrumbs.LeaveReadCallback);
	}

	private Exception ReadRequestCallBackAction(IAsyncResult asyncResult)
	{
		bool flag = false;
		bool flag2 = false;
		int num = 0;
		CancelableHttpAsyncResult cancelableHttpAsyncResult = (CancelableHttpAsyncResult)asyncResult.AsyncState;
		lock (syncRoot)
		{
			if (cancelableHttpAsyncResult.IsCompleted)
			{
				return null;
			}
			if (sessionClosing)
			{
				return null;
			}
			UnRegisterTimeout();
			bytesUploaded = requestStream.Position;
			num = requestStream.EndRead(asyncResult);
			if (num > 0)
			{
				flag2 = true;
			}
			else
			{
				httpRequestStream.Flush();
				httpRequestStream.Dispose();
				httpRequestStream = null;
				flag = true;
			}
		}
		if (flag2)
		{
			BeginAsyncRequestWithTimeout(BeginWrite, cancelableHttpAsyncResult, writeRequestCallBack, httpRequestStream, num);
		}
		else if (flag)
		{
			LogDebug("Complete request written");
			BeginAsyncRequestWithTimeout(BeginGetResponseAction, cancelableHttpAsyncResult, responseCallBack);
		}
		return null;
	}

	private void WriteResponseCallBack(IAsyncResult asyncResult)
	{
		breadcrumbs.Drop(Breadcrumbs.EnterWriteCallback);
		AsyncCallBack(WriteResponseCallBackAction, asyncResult);
		breadcrumbs.Drop(Breadcrumbs.LeaveWriteCallback);
	}

	private Exception WriteResponseCallBackAction(IAsyncResult asyncResult)
	{
		return WriteCallBackAction(asyncResult, responseStream, httpResponseStream, readResponseCallBack);
	}

	private void WriteRequestCallBack(object asyncResult)
	{
		breadcrumbs.Drop(Breadcrumbs.EnterWriteCallback);
		AsyncCallBack(WriteRequestCallBackAction, (IAsyncResult)asyncResult);
		breadcrumbs.Drop(Breadcrumbs.LeaveWriteCallback);
	}

	private AsyncCallback WrapCallbackWithUnhandledExceptionRedirect(WaitCallback callback)
	{
		return delegate(IAsyncResult asyncResult)
		{
			try
			{
				GrayException.MapAndReportGrayExceptions(delegate
				{
					callback(asyncResult);
				});
			}
			catch (GrayException)
			{
				breadcrumbs.Drop(Breadcrumbs.CrashOnAnotherThread);
			}
		};
	}

	private Exception WriteRequestCallBackAction(IAsyncResult asyncResult)
	{
		return WriteCallBackAction(asyncResult, httpRequestStream, requestStream, readRequestCallBack);
	}

	private Exception WriteCallBackAction(IAsyncResult asyncResult, Stream writeStream, Stream readStream, AsyncCallback readCallBack)
	{
		CancelableHttpAsyncResult cancelableHttpAsyncResult = (CancelableHttpAsyncResult)asyncResult.AsyncState;
		lock (syncRoot)
		{
			if (cancelableHttpAsyncResult.IsCompleted)
			{
				return null;
			}
			if (sessionClosing)
			{
				return null;
			}
			UnRegisterTimeout();
			writeStream.EndWrite(asyncResult);
		}
		BeginAsyncRequestWithTimeout(BeginRead, cancelableHttpAsyncResult, readCallBack, readStream);
		return null;
	}

	private void AsyncCallBack(AsyncCallbackAction callbackAction, IAsyncResult asyncResult)
	{
		Exception ex = null;
		try
		{
			ex = callbackAction(asyncResult);
		}
		catch (WebException ex2)
		{
			ex = ex2;
		}
		catch (IOException ex3)
		{
			ex = ex3;
		}
		catch (SecurityException ex4)
		{
			ex = ex4;
		}
		catch (HttpWebRequestException ex5)
		{
			ex = ex5;
		}
		HandleException((CancelableHttpAsyncResult)asyncResult.AsyncState, ex);
	}

	private void TimeoutCallback(object ignored)
	{
		breadcrumbs.Drop(Breadcrumbs.EnterTimeoutCallback);
		IAsyncResult asyncResult = null;
		bool flag = false;
		Exception ex = new DownloadTimeoutException();
		lock (syncRoot)
		{
			asyncResult = pendingAsyncResult;
			if (asyncResult == null || asyncResult.IsCompleted)
			{
				return;
			}
			CancelableHttpAsyncResult cancelableHttpAsyncResult = (CancelableHttpAsyncResult)asyncResult.AsyncState;
			if (cancelableHttpAsyncResult.IsCompleted || sessionClosing)
			{
				return;
			}
			DateTime utcNow = DateTime.UtcNow;
			if (utcNow.Ticks < requestTimeout.Ticks)
			{
				LogDebug("This request is not supposed to be timed-out yet. UtcNow:{0}, RequestTimeout: {1}.", utcNow.Ticks, requestTimeout.Ticks);
				return;
			}
			flag = TryClose(GetDisconnectReason(ex));
		}
		if (flag)
		{
			LogDebug("Timeout Occured");
			CancelableHttpAsyncResult cancelableHttpAsyncResult2 = (CancelableHttpAsyncResult)asyncResult.AsyncState;
			cancelableHttpAsyncResult2.InvokeCompleted(ex);
		}
		breadcrumbs.Drop(Breadcrumbs.LeaveTimeoutCallback);
	}

	private IAsyncResult IssueHttpWebRequest(AsyncRequest asyncRequest, object state, AsyncCallback callback, params object[] args)
	{
		IAsyncResult result = null;
		Exception ex = null;
		CancelableHttpAsyncResult state2 = state as CancelableHttpAsyncResult;
		bool flag = true;
		int num = 0;
		while (flag && num < 2)
		{
			if (num > 0)
			{
				Thread.Sleep(100);
			}
			flag = false;
			ex = null;
			try
			{
				result = asyncRequest(state2, callback, args);
			}
			catch (InvalidOperationException ex2)
			{
				ex = ex2;
				flag = true;
			}
			num++;
		}
		if (ex != null)
		{
			throw new HttpWebRequestException(ex);
		}
		return result;
	}

	private IAsyncResult BeginGetRequestStreamAction(object state, AsyncCallback callback, params object[] args)
	{
		this.SendingRequest?.Invoke(this, new HttpWebRequestEventArgs(httpWebRequest));
		return IssueHttpWebRequest(BeginGetRequestStream, state, callback, args);
	}

	private IAsyncResult BeginGetResponseAction(object state, AsyncCallback callback, params object[] args)
	{
		return IssueHttpWebRequest(BeginGetResponse, state, callback, args);
	}

	private IAsyncResult BeginRead(object state, AsyncCallback callback, params object[] args)
	{
		Stream stream = (Stream)args[0];
		return stream.BeginRead(Buffer, 0, 4096, callback, state);
	}

	private IAsyncResult BeginWrite(object state, AsyncCallback callback, params object[] args)
	{
		Stream stream = (Stream)args[0];
		int count = (int)args[1];
		return stream.BeginWrite(Buffer, 0, count, callback, state);
	}

	private void BeginAsyncRequestWithTimeout(AsyncRequest asyncRequest, CancelableHttpAsyncResult cancelableHttpAsyncResult, AsyncCallback callback, params object[] args)
	{
		lock (syncRoot)
		{
			if (!cancelableHttpAsyncResult.IsCompleted && !sessionClosing)
			{
				IAsyncResult asyncResult = asyncRequest(cancelableHttpAsyncResult, callback, args);
				if (!asyncResult.CompletedSynchronously)
				{
					completedSynchronously = false;
				}
				RegisterTimeout(asyncResult);
			}
		}
	}

	private void UnRegisterTimeout()
	{
		lock (syncRoot)
		{
			timeoutTimer.Change(-1, -1);
			pendingAsyncResult = null;
		}
	}

	private void RegisterTimeout(IAsyncResult asyncResult)
	{
		lock (syncRoot)
		{
			if (!sessionClosing && !asyncResult.IsCompleted)
			{
				requestTimeout = DateTime.UtcNow.AddMilliseconds(sessionConfig.Timeout - 1000);
				timeoutTimer.Change(sessionConfig.Timeout, -1);
				pendingAsyncResult = asyncResult;
			}
		}
	}

	private void HandleException(CancelableHttpAsyncResult cancelableAsyncResult, Exception exception)
	{
		if (exception != null)
		{
			string disconnectReason = GetDisconnectReason(exception);
			if (TryClose(disconnectReason))
			{
				LogError("Download Failed with Exception: {0}", exception);
				cancelableAsyncResult.InvokeCompleted(exception);
			}
		}
	}
}
