using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Runtime.ExceptionServices;
using System.Security.Principal;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http.Controllers;
using System.Web.Http.Dispatcher;
using System.Web.Http.ExceptionHandling;
using System.Web.Http.Properties;

namespace System.Web.Http;

public class HttpServer : DelegatingHandler
{
	private static readonly IPrincipal _anonymousPrincipal = new GenericPrincipal(new GenericIdentity(string.Empty), new string[0]);

	private readonly HttpConfiguration _configuration;

	private readonly HttpMessageHandler _dispatcher;

	private IExceptionLogger _exceptionLogger;

	private IExceptionHandler _exceptionHandler;

	private bool _disposed;

	private bool _initialized;

	private object _initializationLock = new object();

	private object _initializationTarget;

	public HttpMessageHandler Dispatcher => _dispatcher;

	public HttpConfiguration Configuration => _configuration;

	internal IExceptionLogger ExceptionLogger
	{
		get
		{
			if (_exceptionLogger == null)
			{
				_exceptionLogger = ExceptionServices.GetLogger(_configuration);
			}
			return _exceptionLogger;
		}
		set
		{
			_exceptionLogger = value;
		}
	}

	internal IExceptionHandler ExceptionHandler
	{
		get
		{
			if (_exceptionHandler == null)
			{
				_exceptionHandler = ExceptionServices.GetHandler(_configuration);
			}
			return _exceptionHandler;
		}
		set
		{
			_exceptionHandler = value;
		}
	}

	public HttpServer()
		: this(new HttpConfiguration())
	{
	}

	public HttpServer(HttpConfiguration configuration)
		: this(configuration, new HttpRoutingDispatcher(configuration))
	{
	}

	public HttpServer(HttpMessageHandler dispatcher)
		: this(new HttpConfiguration(), dispatcher)
	{
	}

	public HttpServer(HttpConfiguration configuration, HttpMessageHandler dispatcher)
	{
		if (configuration == null)
		{
			throw Error.ArgumentNull("configuration");
		}
		if (dispatcher == null)
		{
			throw Error.ArgumentNull("dispatcher");
		}
		_ = Thread.CurrentPrincipal;
		_dispatcher = dispatcher;
		_configuration = configuration;
	}

	protected override void Dispose(bool disposing)
	{
		if (!_disposed)
		{
			_disposed = true;
			if (disposing)
			{
				_configuration.Dispose();
			}
		}
		base.Dispose(disposing);
	}

	protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
	{
		if (request == null)
		{
			throw Error.ArgumentNull("request");
		}
		if (_disposed)
		{
			return request.CreateErrorResponse(HttpStatusCode.ServiceUnavailable, SRResources.HttpServerDisposed);
		}
		EnsureInitialized();
		SynchronizationContext context = SynchronizationContext.Current;
		if (context != null)
		{
			request.SetSynchronizationContext(context);
		}
		request.SetConfiguration(_configuration);
		IPrincipal originalPrincipal = Thread.CurrentPrincipal;
		if (originalPrincipal == null)
		{
			Thread.CurrentPrincipal = _anonymousPrincipal;
		}
		HttpRequestContext requestContext = request.GetRequestContext();
		if (requestContext == null)
		{
			requestContext = new RequestBackedHttpRequestContext(request);
			request.SetRequestContext(requestContext);
		}
		try
		{
			ExceptionDispatchInfo exceptionInfo;
			try
			{
				return await base.SendAsync(request, cancellationToken);
			}
			catch (OperationCanceledException)
			{
				throw;
			}
			catch (HttpResponseException ex2)
			{
				return ex2.Response;
			}
			catch (Exception source)
			{
				exceptionInfo = ExceptionDispatchInfo.Capture(source);
			}
			ExceptionContext exceptionContext = new ExceptionContext(exceptionInfo.SourceException, ExceptionCatchBlocks.HttpServer, request);
			await ExceptionLogger.LogAsync(exceptionContext, cancellationToken);
			HttpResponseMessage response = await ExceptionHandler.HandleAsync(exceptionContext, cancellationToken);
			if (response == null)
			{
				exceptionInfo.Throw();
			}
			return response;
		}
		finally
		{
			Thread.CurrentPrincipal = originalPrincipal;
		}
	}

	private void EnsureInitialized()
	{
		LazyInitializer.EnsureInitialized(ref _initializationTarget, ref _initialized, ref _initializationLock, delegate
		{
			Initialize();
			return (object)null;
		});
	}

	protected virtual void Initialize()
	{
		_configuration.EnsureInitialized();
		base.InnerHandler = HttpClientFactory.CreatePipeline(_dispatcher, (IEnumerable<DelegatingHandler>)_configuration.MessageHandlers);
	}

	private static HttpConfiguration EnsureNonNull(HttpConfiguration configuration)
	{
		if (configuration == null)
		{
			throw new ArgumentNullException("configuration");
		}
		return configuration;
	}
}
