using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http.Controllers;
using System.Web.Http.Filters;
using System.Web.Http.Services;

namespace System.Web.Http.Tracing.Tracers;

internal class ActionFilterTracer : FilterTracer, IActionFilter, IFilter, IDecorator<IActionFilter>
{
	private const string ExecuteActionFilterAsyncMethodName = "ExecuteActionFilterAsync";

	public new IActionFilter Inner => InnerActionFilter;

	private IActionFilter InnerActionFilter => base.InnerFilter as IActionFilter;

	public ActionFilterTracer(IActionFilter innerFilter, ITraceWriter traceWriter)
		: base(innerFilter, traceWriter)
	{
	}

	Task<HttpResponseMessage> IActionFilter.ExecuteActionFilterAsync(HttpActionContext actionContext, CancellationToken cancellationToken, Func<Task<HttpResponseMessage>> continuation)
	{
		return base.TraceWriter.TraceBeginEndAsync(actionContext.Request, TraceCategories.FiltersCategory, TraceLevel.Info, InnerActionFilter.GetType().Name, "ExecuteActionFilterAsync", null, () => InnerActionFilter.ExecuteActionFilterAsync(actionContext, cancellationToken, continuation), delegate(TraceRecord tr, HttpResponseMessage response)
		{
			if (response != null)
			{
				tr.Status = response.StatusCode;
			}
		}, null);
	}
}
