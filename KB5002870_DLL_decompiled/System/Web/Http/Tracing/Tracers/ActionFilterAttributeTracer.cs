using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http.Controllers;
using System.Web.Http.Filters;
using System.Web.Http.Properties;
using System.Web.Http.Services;

namespace System.Web.Http.Tracing.Tracers;

internal class ActionFilterAttributeTracer : ActionFilterAttribute, IDecorator<ActionFilterAttribute>
{
	private readonly ActionFilterAttribute _innerFilter;

	private readonly ITraceWriter _traceWriter;

	public ActionFilterAttribute Inner => _innerFilter;

	public override bool AllowMultiple => _innerFilter.AllowMultiple;

	public override object TypeId => _innerFilter.TypeId;

	public ActionFilterAttributeTracer(ActionFilterAttribute innerFilter, ITraceWriter traceWriter)
	{
		_innerFilter = innerFilter;
		_traceWriter = traceWriter;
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

	public override void OnActionExecuted(HttpActionExecutedContext actionExecutedContext)
	{
	}

	public override Task OnActionExecutedAsync(HttpActionExecutedContext actionExecutedContext, CancellationToken cancellationToken)
	{
		return OnActionExecutedAsyncCore(actionExecutedContext, cancellationToken, "OnActionExecutedAsync");
	}

	private Task OnActionExecutedAsyncCore(HttpActionExecutedContext actionExecutedContext, CancellationToken cancellationToken, [CallerMemberName] string methodName = null)
	{
		return _traceWriter.TraceBeginEndAsync(actionExecutedContext.Request, TraceCategories.FiltersCategory, TraceLevel.Info, _innerFilter.GetType().Name, methodName, delegate(TraceRecord tr)
		{
			tr.Message = Error.Format(SRResources.TraceActionFilterMessage, FormattingUtilities.ActionDescriptorToString(actionExecutedContext.ActionContext.ActionDescriptor));
			tr.Exception = actionExecutedContext.Exception;
			HttpResponseMessage response = actionExecutedContext.Response;
			if (response != null)
			{
				tr.Status = response.StatusCode;
			}
		}, async delegate
		{
			await _innerFilter.OnActionExecutedAsync(actionExecutedContext, cancellationToken);
		}, delegate(TraceRecord tr)
		{
			tr.Exception = actionExecutedContext.Exception;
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

	public override void OnActionExecuting(HttpActionContext actionContext)
	{
	}

	public override Task OnActionExecutingAsync(HttpActionContext actionContext, CancellationToken cancellationToken)
	{
		return OnActionExecutingAsyncCore(actionContext, cancellationToken, "OnActionExecutingAsync");
	}

	private Task OnActionExecutingAsyncCore(HttpActionContext actionContext, CancellationToken cancellationToken, [CallerMemberName] string methodName = null)
	{
		return _traceWriter.TraceBeginEndAsync(actionContext.Request, TraceCategories.FiltersCategory, TraceLevel.Info, _innerFilter.GetType().Name, methodName, delegate(TraceRecord tr)
		{
			tr.Message = Error.Format(SRResources.TraceActionFilterMessage, FormattingUtilities.ActionDescriptorToString(actionContext.ActionDescriptor));
			HttpResponseMessage response = actionContext.Response;
			if (response != null)
			{
				tr.Status = response.StatusCode;
			}
		}, async delegate
		{
			await _innerFilter.OnActionExecutingAsync(actionContext, cancellationToken);
		}, delegate(TraceRecord tr)
		{
			HttpResponseMessage response = actionContext.Response;
			if (response != null)
			{
				tr.Status = response.StatusCode;
			}
		}, delegate(TraceRecord tr)
		{
			HttpResponseMessage response = actionContext.Response;
			if (response != null)
			{
				tr.Status = response.StatusCode;
			}
		});
	}
}
