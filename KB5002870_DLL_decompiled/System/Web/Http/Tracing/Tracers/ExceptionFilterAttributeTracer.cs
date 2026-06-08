using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http.Filters;
using System.Web.Http.Services;

namespace System.Web.Http.Tracing.Tracers;

internal class ExceptionFilterAttributeTracer : ExceptionFilterAttribute, IDecorator<ExceptionFilterAttribute>
{
	private readonly ExceptionFilterAttribute _innerFilter;

	private readonly ITraceWriter _traceStore;

	public ExceptionFilterAttribute Inner => _innerFilter;

	public override bool AllowMultiple => _innerFilter.AllowMultiple;

	public override object TypeId => _innerFilter.TypeId;

	public ExceptionFilterAttributeTracer(ExceptionFilterAttribute innerFilter, ITraceWriter traceWriter)
	{
		_innerFilter = innerFilter;
		_traceStore = traceWriter;
	}

	public override bool Equals(object obj)
	{
		return _innerFilter.Equals(obj);
	}

	public override int GetHashCode()
	{
		return _innerFilter.GetHashCode();
	}

	public override bool IsDefaultAttribute()
	{
		return _innerFilter.IsDefaultAttribute();
	}

	public override bool Match(object obj)
	{
		return _innerFilter.Match(obj);
	}

	public override void OnException(HttpActionExecutedContext actionExecutedContext)
	{
	}

	public override Task OnExceptionAsync(HttpActionExecutedContext actionExecutedContext, CancellationToken cancellationToken)
	{
		return OnExceptionAsyncCore(actionExecutedContext, cancellationToken, "OnExceptionAsync");
	}

	private Task OnExceptionAsyncCore(HttpActionExecutedContext actionExecutedContext, CancellationToken cancellationToken, [CallerMemberName] string methodName = null)
	{
		return _traceStore.TraceBeginEndAsync(actionExecutedContext.Request, TraceCategories.FiltersCategory, TraceLevel.Info, _innerFilter.GetType().Name, methodName, delegate(TraceRecord tr)
		{
			HttpResponseMessage response = actionExecutedContext.Response;
			if (response != null)
			{
				tr.Status = response.StatusCode;
			}
		}, async delegate
		{
			await _innerFilter.OnExceptionAsync(actionExecutedContext, cancellationToken);
		}, delegate(TraceRecord tr)
		{
			Exception exception = actionExecutedContext.Exception;
			tr.Level = ((exception == null) ? TraceLevel.Info : TraceLevel.Error);
			tr.Exception = exception;
			HttpResponseMessage response = actionExecutedContext.Response;
			if (response != null)
			{
				tr.Status = response.StatusCode;
			}
		}, delegate(TraceRecord tr)
		{
			HttpResponseMessage response = actionExecutedContext.Response;
			if (response != null)
			{
				tr.Status = response.StatusCode;
			}
		});
	}
}
