using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http.Controllers;
using System.Web.Http.Filters;
using System.Web.Http.Services;

namespace System.Web.Http.Tracing.Tracers;

internal class AuthorizationFilterAttributeTracer : AuthorizationFilterAttribute, IDecorator<AuthorizationFilterAttribute>
{
	private readonly AuthorizationFilterAttribute _innerFilter;

	private readonly ITraceWriter _traceStore;

	public AuthorizationFilterAttribute Inner => _innerFilter;

	public override bool AllowMultiple => _innerFilter.AllowMultiple;

	public override object TypeId => _innerFilter.TypeId;

	public AuthorizationFilterAttributeTracer(AuthorizationFilterAttribute innerFilter, ITraceWriter traceWriter)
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

	public override void OnAuthorization(HttpActionContext actionContext)
	{
	}

	public override Task OnAuthorizationAsync(HttpActionContext actionContext, CancellationToken cancellationToken)
	{
		return OnAuthorizationSyncCore(actionContext, cancellationToken, "OnAuthorizationAsync");
	}

	private Task OnAuthorizationSyncCore(HttpActionContext actionContext, CancellationToken cancellationToken, [CallerMemberName] string methodName = null)
	{
		return _traceStore.TraceBeginEndAsync(actionContext.ControllerContext.Request, TraceCategories.FiltersCategory, TraceLevel.Info, _innerFilter.GetType().Name, methodName, delegate(TraceRecord tr)
		{
			HttpResponseMessage response = actionContext.Response;
			if (response != null)
			{
				tr.Status = response.StatusCode;
			}
		}, async delegate
		{
			await _innerFilter.OnAuthorizationAsync(actionContext, cancellationToken);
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
