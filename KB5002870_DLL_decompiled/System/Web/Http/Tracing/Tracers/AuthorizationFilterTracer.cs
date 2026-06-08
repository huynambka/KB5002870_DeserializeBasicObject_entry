using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http.Controllers;
using System.Web.Http.Filters;
using System.Web.Http.Services;

namespace System.Web.Http.Tracing.Tracers;

internal class AuthorizationFilterTracer : FilterTracer, IAuthorizationFilter, IFilter, IDecorator<IAuthorizationFilter>
{
	private const string ExecuteAuthorizationFilterAsyncMethodName = "ExecuteAuthorizationFilterAsync";

	public new IAuthorizationFilter Inner => InnerAuthorizationFilter;

	private IAuthorizationFilter InnerAuthorizationFilter => base.InnerFilter as IAuthorizationFilter;

	public AuthorizationFilterTracer(IAuthorizationFilter innerFilter, ITraceWriter traceWriter)
		: base(innerFilter, traceWriter)
	{
	}

	public Task<HttpResponseMessage> ExecuteAuthorizationFilterAsync(HttpActionContext actionContext, CancellationToken cancellationToken, Func<Task<HttpResponseMessage>> continuation)
	{
		return base.TraceWriter.TraceBeginEndAsync(actionContext.Request, TraceCategories.FiltersCategory, TraceLevel.Info, InnerAuthorizationFilter.GetType().Name, "ExecuteAuthorizationFilterAsync", null, () => InnerAuthorizationFilter.ExecuteAuthorizationFilterAsync(actionContext, cancellationToken, continuation), delegate(TraceRecord tr, HttpResponseMessage response)
		{
			if (response != null)
			{
				tr.Status = response.StatusCode;
			}
		}, null);
	}
}
