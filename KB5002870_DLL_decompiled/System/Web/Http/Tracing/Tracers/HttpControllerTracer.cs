using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http.Controllers;
using System.Web.Http.Hosting;
using System.Web.Http.Services;

namespace System.Web.Http.Tracing.Tracers;

internal class HttpControllerTracer : IHttpController, IDisposable, IDecorator<IHttpController>
{
	private const string DisposeMethodName = "Dispose";

	private const string ExecuteAsyncMethodName = "ExecuteAsync";

	private readonly IHttpController _innerController;

	private readonly HttpRequestMessage _request;

	private readonly ITraceWriter _traceWriter;

	public IHttpController Inner => _innerController;

	public HttpControllerTracer(HttpRequestMessage request, IHttpController innerController, ITraceWriter traceWriter)
	{
		_innerController = innerController;
		_request = request;
		_traceWriter = traceWriter;
	}

	void IDisposable.Dispose()
	{
		if (_innerController is IDisposable disposable)
		{
			_traceWriter.TraceBeginEnd(_request, TraceCategories.ControllersCategory, TraceLevel.Info, _innerController.GetType().Name, "Dispose", null, disposable.Dispose, null, null);
		}
	}

	Task<HttpResponseMessage> IHttpController.ExecuteAsync(HttpControllerContext controllerContext, CancellationToken cancellationToken)
	{
		return _traceWriter.TraceBeginEndAsync(controllerContext.Request, TraceCategories.ControllersCategory, TraceLevel.Info, _innerController.GetType().Name, "ExecuteAsync", null, delegate
		{
			controllerContext.Controller = ActualController(controllerContext.Controller);
			return ExecuteAsyncCore(controllerContext, cancellationToken);
		}, delegate(TraceRecord tr, HttpResponseMessage response)
		{
			if (response != null)
			{
				tr.Status = response.StatusCode;
			}
		}, null);
	}

	private async Task<HttpResponseMessage> ExecuteAsyncCore(HttpControllerContext controllerContext, CancellationToken cancellationToken)
	{
		int num = default(int);
		_ = num;
		_ = 0;
		try
		{
			return await _innerController.ExecuteAsync(controllerContext, cancellationToken);
		}
		finally
		{
			if (_innerController is IDisposable item && _request.Properties.TryGetValue<IList<IDisposable>>(HttpPropertyKeys.DisposableRequestResourcesKey, out var value))
			{
				value.Remove(item);
				value.Add(this);
			}
		}
	}

	public static IHttpController ActualController(IHttpController controller)
	{
		if (controller is HttpControllerTracer httpControllerTracer)
		{
			return httpControllerTracer._innerController;
		}
		return controller;
	}

	public static Type ActualControllerType(IHttpController controller)
	{
		return ActualController(controller).GetType();
	}
}
