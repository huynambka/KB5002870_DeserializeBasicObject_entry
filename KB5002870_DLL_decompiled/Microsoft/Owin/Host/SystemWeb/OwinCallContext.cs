using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Security.Principal;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using System.Web.Routing;
using System.Web.WebSockets;
using Microsoft.Owin.Host.SystemWeb.CallEnvironment;
using Microsoft.Owin.Host.SystemWeb.CallHeaders;
using Microsoft.Owin.Host.SystemWeb.CallStreams;
using Microsoft.Owin.Host.SystemWeb.Infrastructure;
using Microsoft.Owin.Host.SystemWeb.IntegratedPipeline;
using Microsoft.Owin.Host.SystemWeb.WebSockets;

namespace Microsoft.Owin.Host.SystemWeb;

internal class OwinCallContext : AspNetDictionary.IPropertySource, IDisposable
{
	private delegate void RemoveHeaderDel(HttpWorkerRequest workerRequest);

	private const string IIS7WorkerRequestTypeName = "System.Web.Hosting.IIS7WorkerRequest";

	private const string TraceName = "Microsoft.Owin.Host.SystemWeb.OwinCallContext";

	private Func<IDictionary<string, object>, Task> _webSocketFunc;

	private static readonly Lazy<RemoveHeaderDel> IIS7RemoveHeader = new Lazy<RemoveHeaderDel>(GetRemoveHeaderDelegate);

	private bool _compressionDisabled;

	private static readonly ITrace Trace = TraceFactory.Create("Microsoft.Owin.Host.SystemWeb.OwinCallContext");

	private static readonly MethodInfo OnSendingHeadersRegister = typeof(HttpResponseBase).GetMethod("AddOnSendingHeaders");

	private static readonly PropertyInfo HeadersWrittenProperty = typeof(HttpResponseBase).GetProperty("HeadersWritten");

	private static readonly MethodInfo CheckHeadersWritten = ((HeadersWrittenProperty != null) ? HeadersWrittenProperty.GetMethod : null);

	private static readonly MethodInfo PushPromiseMethod = typeof(HttpResponseBase).GetMethods().FirstOrDefault((MethodInfo info) => info.Name.Equals("PushPromise"));

	private readonly SendingHeadersEvent _sendingHeadersEvent = new SendingHeadersEvent();

	private readonly OwinAppContext _appContext;

	private readonly RequestContext _requestContext;

	private readonly string _requestPathBase;

	private readonly string _requestPath;

	private readonly HttpContextBase _httpContext;

	private readonly HttpRequestBase _httpRequest;

	private readonly HttpResponseBase _httpResponse;

	private int _completedSynchronouslyThreadId;

	private AspNetDictionary _env;

	private DisconnectWatcher _disconnectWatcher;

	private Exception _startException;

	private bool _startCalled;

	private object _startLock = new object();

	private bool _headersSent;

	internal AspNetDictionary Environment => _env;

	internal CallContextAsyncResult AsyncResult { get; private set; }

	public void CreateEnvironment()
	{
		if (_httpContext.Items.Contains(HttpContextItemKeys.OwinEnvironmentKey))
		{
			_env = _httpContext.Items[HttpContextItemKeys.OwinEnvironmentKey] as AspNetDictionary;
			return;
		}
		_env = new AspNetDictionary(this);
		_env.OwinVersion = "1.0";
		_env.RequestPathBase = _requestPathBase;
		_env.RequestPath = _requestPath;
		_env.RequestMethod = _httpRequest.HttpMethod;
		_env.RequestHeaders = new AspNetRequestHeaders(_httpRequest);
		_env.ResponseHeaders = new AspNetResponseHeaders(_httpResponse);
		_env.OnSendingHeaders = _sendingHeadersEvent.Register;
		_env.HostTraceOutput = TraceTextWriter.Instance;
		_env.HostAppName = _appContext.AppName;
		_env.DisableResponseCompression = DisableResponseCompression;
		_env.ServerCapabilities = _appContext.Capabilities;
		_env.RequestContext = _requestContext;
		_env.HttpContextBase = _httpContext;
		_httpContext.Items[HttpContextItemKeys.OwinEnvironmentKey] = _env;
	}

	CancellationToken AspNetDictionary.IPropertySource.GetOnAppDisposing()
	{
		return OwinApplication.ShutdownToken;
	}

	IPrincipal AspNetDictionary.IPropertySource.GetServerUser()
	{
		return _httpContext.User;
	}

	void AspNetDictionary.IPropertySource.SetServerUser(IPrincipal value)
	{
		_httpContext.User = value;
		Thread.CurrentPrincipal = value;
	}

	CancellationToken AspNetDictionary.IPropertySource.GetCallCancelled()
	{
		return _disconnectWatcher.BindDisconnectNotification();
	}

	string AspNetDictionary.IPropertySource.GetRequestProtocol()
	{
		return _httpRequest.ServerVariables["SERVER_PROTOCOL"];
	}

	string AspNetDictionary.IPropertySource.GetRequestScheme()
	{
		if (!_httpRequest.IsSecureConnection)
		{
			return Uri.UriSchemeHttp;
		}
		return Uri.UriSchemeHttps;
	}

	string AspNetDictionary.IPropertySource.GetRequestQueryString()
	{
		string result = string.Empty;
		Uri url = _httpRequest.Url;
		if (url != null)
		{
			string text = url.Query + url.Fragment;
			if (text.Length > 1)
			{
				result = text.Substring(1);
			}
		}
		return result;
	}

	Stream AspNetDictionary.IPropertySource.GetRequestBody()
	{
		return new InputStream(_httpRequest);
	}

	bool AspNetDictionary.IPropertySource.TryGetDisableRequestBuffering(ref Action action)
	{
		if (Environment.RequestBody is InputStream inputStream)
		{
			action = inputStream.DisableBuffering;
			return true;
		}
		action = null;
		return false;
	}

	int AspNetDictionary.IPropertySource.GetResponseStatusCode()
	{
		return _httpResponse.StatusCode;
	}

	void AspNetDictionary.IPropertySource.SetResponseStatusCode(int value)
	{
		_httpResponse.StatusCode = value;
		if (value >= 400)
		{
			_httpResponse.TrySkipIisCustomErrors = true;
		}
	}

	string AspNetDictionary.IPropertySource.GetResponseReasonPhrase()
	{
		return _httpResponse.StatusDescription;
	}

	void AspNetDictionary.IPropertySource.SetResponseReasonPhrase(string value)
	{
		_httpResponse.StatusDescription = value;
	}

	Stream AspNetDictionary.IPropertySource.GetResponseBody()
	{
		return new OutputStream(_httpResponse, _httpResponse.OutputStream, OnStart, _disconnectWatcher.OnFaulted);
	}

	Action AspNetDictionary.IPropertySource.GetDisableResponseBuffering()
	{
		return delegate
		{
			_httpResponse.BufferOutput = false;
		};
	}

	Func<string, long, long?, CancellationToken, Task> AspNetDictionary.IPropertySource.GetSendFileAsync()
	{
		return SendFileAsync;
	}

	bool AspNetDictionary.IPropertySource.TryGetHostAppMode(ref string value)
	{
		if (_httpContext.IsDebuggingEnabled)
		{
			value = "development";
			return true;
		}
		return false;
	}

	string AspNetDictionary.IPropertySource.GetServerRemoteIpAddress()
	{
		return _httpRequest.ServerVariables["REMOTE_ADDR"];
	}

	string AspNetDictionary.IPropertySource.GetServerRemotePort()
	{
		return _httpRequest.ServerVariables["REMOTE_PORT"];
	}

	string AspNetDictionary.IPropertySource.GetServerLocalIpAddress()
	{
		return _httpRequest.ServerVariables["LOCAL_ADDR"];
	}

	string AspNetDictionary.IPropertySource.GetServerLocalPort()
	{
		return _httpRequest.ServerVariables["SERVER_PORT"];
	}

	bool AspNetDictionary.IPropertySource.GetServerIsLocal()
	{
		return _httpRequest.IsLocal;
	}

	bool AspNetDictionary.IPropertySource.TryGetClientCert(ref X509Certificate value)
	{
		value = LoadClientCert();
		return value != null;
	}

	bool AspNetDictionary.IPropertySource.TryGetLoadClientCert(ref Func<Task> value)
	{
		if (_httpContext.Request.IsSecureConnection)
		{
			value = LoadClientCertAsync;
			return true;
		}
		return false;
	}

	string AspNetDictionary.IPropertySource.GetRequestId()
	{
		return ((HttpWorkerRequest)_httpContext.GetService(typeof(HttpWorkerRequest)))?.RequestTraceIdentifier.ToString();
	}

	bool AspNetDictionary.IPropertySource.TryGetWebSocketAccept(ref Action<IDictionary<string, object>, Func<IDictionary<string, object>, Task>> value)
	{
		if (_appContext.WebSocketSupport && _httpContext.IsWebSocketRequest)
		{
			value = DoWebSocketUpgrade;
			return true;
		}
		return false;
	}

	private void DoWebSocketUpgrade(IDictionary<string, object> acceptOptions, Func<IDictionary<string, object>, Task> webSocketFunc)
	{
		if (webSocketFunc == null)
		{
			throw new ArgumentNullException("webSocketFunc");
		}
		_env.ResponseStatusCode = 101;
		_webSocketFunc = webSocketFunc;
		AspNetWebSocketOptions aspNetWebSocketOptions = new AspNetWebSocketOptions();
		aspNetWebSocketOptions.SubProtocol = GetWebSocketSubProtocol(_env, acceptOptions);
		OnStart();
		_httpContext.AcceptWebSocketRequest(AcceptCallback, aspNetWebSocketOptions);
	}

	private async Task AcceptCallback(AspNetWebSocketContext webSocketContext)
	{
		OwinWebSocketWrapper wrapper = null;
		try
		{
			wrapper = new OwinWebSocketWrapper(webSocketContext);
			await _webSocketFunc(wrapper.Environment);
			wrapper.Dispose();
		}
		catch (Exception error)
		{
			if (wrapper != null)
			{
				wrapper.Cancel();
				wrapper.Dispose();
			}
			Trace.WriteWarning(Resources.Trace_WebSocketException, error);
			throw;
		}
	}

	private static string GetWebSocketSubProtocol(AspNetDictionary env, IDictionary<string, object> accpetOptions)
	{
		IDictionary<string, string[]> responseHeaders = env.ResponseHeaders;
		string result = null;
		if (responseHeaders.TryGetValue("Sec-WebSocket-Protocol", out var value) && value.Length > 0)
		{
			result = value[0];
			responseHeaders.Remove("Sec-WebSocket-Protocol");
		}
		if (accpetOptions != null && accpetOptions.ContainsKey("websocket.SubProtocol"))
		{
			result = accpetOptions.Get<string>("websocket.SubProtocol");
		}
		return result;
	}

	private void DisableResponseCompression()
	{
		if (!_compressionDisabled)
		{
			RemoveAcceptEncoding();
			_httpResponse.CacheControl = "no-cache";
			_httpResponse.AddHeader("Connection", "keep-alive");
			_compressionDisabled = true;
		}
	}

	private void RemoveAcceptEncoding()
	{
		try
		{
			HttpWorkerRequest workerRequest = (HttpWorkerRequest)_httpContext.GetService(typeof(HttpWorkerRequest));
			if (HttpRuntime.UsingIntegratedPipeline && IIS7RemoveHeader.Value != null)
			{
				IIS7RemoveHeader.Value(workerRequest);
				return;
			}
			try
			{
				_httpRequest.Headers.Remove("Accept-Encoding");
			}
			catch (PlatformNotSupportedException)
			{
			}
		}
		catch (NotImplementedException)
		{
		}
	}

	private static RemoveHeaderDel GetRemoveHeaderDelegate()
	{
		try
		{
			Type type = typeof(HttpContext).Assembly.GetType("System.Web.Hosting.IIS7WorkerRequest");
			MethodInfo method = type.GetMethod("SetKnownRequestHeader", BindingFlags.Instance | BindingFlags.NonPublic);
			ParameterExpression parameterExpression = Expression.Parameter(typeof(HttpWorkerRequest));
			UnaryExpression instance = Expression.Convert(parameterExpression, type);
			MethodCallExpression body = Expression.Call(instance, method, Expression.Constant(22), Expression.Constant(null, typeof(string)), Expression.Constant(false));
			return Expression.Lambda<RemoveHeaderDel>(body, new ParameterExpression[1] { parameterExpression }).Compile();
		}
		catch (Exception)
		{
			return null;
		}
	}

	internal OwinCallContext(OwinAppContext appContext, RequestContext requestContext, string requestPathBase, string requestPath, AsyncCallback cb, object extraData)
	{
		_appContext = appContext;
		_requestContext = requestContext;
		_requestPathBase = requestPathBase;
		_requestPath = requestPath;
		AsyncResult = new CallContextAsyncResult(this, cb, extraData);
		_httpContext = _requestContext.HttpContext;
		_httpRequest = _httpContext.Request;
		_httpResponse = _httpContext.Response;
		_disconnectWatcher = new DisconnectWatcher(_httpResponse);
		RegisterForOnSendingHeaders();
	}

	internal void Execute()
	{
		CreateEnvironment();
		_completedSynchronouslyThreadId = Thread.CurrentThread.ManagedThreadId;
		try
		{
			_appContext.AppFunc(_env).ContinueWith(delegate(Task appTask)
			{
				if (appTask.IsFaulted)
				{
					if (!TryRelayExceptionToIntegratedPipeline(sync: false, appTask.Exception))
					{
						Complete(ErrorState.Capture(appTask.Exception));
					}
				}
				else if (appTask.IsCanceled)
				{
					Exception ex2 = new TaskCanceledException(appTask);
					if (!TryRelayExceptionToIntegratedPipeline(sync: false, ex2))
					{
						Complete(ErrorState.Capture(ex2));
					}
				}
				else
				{
					OnEnd();
				}
			});
		}
		catch (Exception)
		{
			throw;
		}
		finally
		{
			_completedSynchronouslyThreadId = int.MinValue;
		}
	}

	internal bool TryRelayExceptionToIntegratedPipeline(bool sync, Exception ex)
	{
		if (Environment.TryGetValue("integratedpipeline.Context", out var value) && value is IntegratedPipelineContext integratedPipelineContext)
		{
			TaskCompletionSource<object> taskCompletionSource = integratedPipelineContext.TakeLastCompletionSource();
			taskCompletionSource.TrySetException(ex);
			AsyncResult.Complete(sync, null);
			return true;
		}
		return false;
	}

	private X509Certificate LoadClientCert()
	{
		if (_httpContext.Request.IsSecureConnection)
		{
			try
			{
				if (_httpContext.Request.ClientCertificate != null && _httpContext.Request.ClientCertificate.IsPresent)
				{
					return new X509Certificate2(_httpContext.Request.ClientCertificate.Certificate);
				}
			}
			catch (CryptographicException error)
			{
				Trace.WriteError(Resources.Trace_ClientCertException, error);
			}
		}
		return null;
	}

	private Task LoadClientCertAsync()
	{
		try
		{
			if (_httpContext.Request.ClientCertificate != null && _httpContext.Request.ClientCertificate.IsPresent)
			{
				_env.ClientCert = new X509Certificate2(_httpContext.Request.ClientCertificate.Certificate);
			}
		}
		catch (CryptographicException error)
		{
			Trace.WriteError(Resources.Trace_ClientCertException, error);
		}
		return Utils.CompletedTask;
	}

	private Task SendFileAsync(string name, long offset, long? count, CancellationToken cancel)
	{
		if (cancel.IsCancellationRequested)
		{
			return Utils.CancelledTask;
		}
		try
		{
			OnStart();
			_httpContext.Response.TransmitFile(name, offset, count ?? (-1));
			return Utils.CompletedTask;
		}
		catch (Exception ex)
		{
			return Utils.CreateFaultedTask(ex);
		}
	}

	private void RegisterForOnSendingHeaders()
	{
		if (!(OnSendingHeadersRegister != null) || !(PushPromiseMethod != null))
		{
			return;
		}
		try
		{
			OnSendingHeadersRegister.Invoke(_httpResponse, new object[1] { (Action<HttpContextBase>)delegate
			{
				OnStart();
			} });
		}
		catch (TargetInvocationException)
		{
		}
	}

	public void OnStart()
	{
		Exception ex = LazyInitializer.EnsureInitialized(ref _startException, ref _startCalled, ref _startLock, StartOnce);
		if (ex != null)
		{
			throw new InvalidOperationException(string.Empty, ex);
		}
	}

	private Exception StartOnce()
	{
		try
		{
			_sendingHeadersEvent.Fire();
			_headersSent = true;
		}
		catch (Exception result)
		{
			return result;
		}
		return null;
	}

	public void OnEnd()
	{
		try
		{
			OnStart();
		}
		catch (Exception exception)
		{
			Complete(ErrorState.Capture(exception));
			return;
		}
		Complete();
	}

	private void Complete()
	{
		AsyncResult.Complete(_completedSynchronouslyThreadId == Thread.CurrentThread.ManagedThreadId, null);
	}

	private void Complete(ErrorState errorState)
	{
		Complete(_completedSynchronouslyThreadId == Thread.CurrentThread.ManagedThreadId, errorState);
	}

	internal void Complete(bool sync, ErrorState errorState)
	{
		AbortIfHeaderSent();
		AsyncResult.Complete(sync, errorState);
	}

	internal void AbortIfHeaderSent()
	{
		if (CheckHeadersWritten != null)
		{
			try
			{
				if ((bool)CheckHeadersWritten.Invoke(_httpResponse, null))
				{
					_httpRequest.Abort();
				}
				return;
			}
			catch (TargetInvocationException)
			{
			}
		}
		if (_headersSent)
		{
			_httpRequest.Abort();
		}
	}

	public void Dispose()
	{
		Dispose(disposing: true);
	}

	protected virtual void Dispose(bool disposing)
	{
		if (disposing)
		{
			_disconnectWatcher.Dispose();
		}
	}
}
