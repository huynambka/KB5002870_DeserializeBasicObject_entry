using System.Net.Http;
using System.Runtime.ExceptionServices;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http.ExceptionHandling;
using System.Web.Http.Hosting;

namespace System.Web.Http.Batch;

public abstract class HttpBatchHandler : HttpMessageHandler
{
	private readonly HttpServer _server;

	public HttpMessageInvoker Invoker { get; private set; }

	internal IExceptionLogger ExceptionLogger
	{
		get
		{
			return _server.ExceptionLogger;
		}
		set
		{
			_server.ExceptionLogger = value;
		}
	}

	internal IExceptionHandler ExceptionHandler
	{
		get
		{
			return _server.ExceptionHandler;
		}
		set
		{
			_server.ExceptionHandler = value;
		}
	}

	protected HttpBatchHandler(HttpServer httpServer)
	{
		if (httpServer == null)
		{
			throw Error.ArgumentNull("httpServer");
		}
		_server = httpServer;
		Invoker = new HttpMessageInvoker(httpServer);
	}

	protected sealed override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
	{
		if (request == null)
		{
			throw Error.ArgumentNull("request");
		}
		request.Properties[HttpPropertyKeys.IsBatchRequest] = true;
		ExceptionDispatchInfo exceptionInfo;
		try
		{
			return await ProcessBatchAsync(request, cancellationToken);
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
		ExceptionContext exceptionContext = new ExceptionContext(exceptionInfo.SourceException, ExceptionCatchBlocks.HttpBatchHandler, request);
		await ExceptionLogger.LogAsync(exceptionContext, cancellationToken);
		HttpResponseMessage response = await ExceptionHandler.HandleAsync(exceptionContext, cancellationToken);
		if (response == null)
		{
			exceptionInfo.Throw();
		}
		return response;
	}

	public abstract Task<HttpResponseMessage> ProcessBatchAsync(HttpRequestMessage request, CancellationToken cancellationToken);
}
