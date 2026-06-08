using System.Threading;
using System.Threading.Tasks;
using System.Web.Http.Filters;
using System.Web.Http.Services;

namespace System.Web.Http.Tracing.Tracers;

internal class ExceptionFilterTracer : FilterTracer, IExceptionFilter, IFilter, IDecorator<IExceptionFilter>
{
	private const string ExecuteExceptionFilterAsyncMethodName = "ExecuteExceptionFilterAsync";

	public new IExceptionFilter Inner => InnerExceptionFilter;

	public IExceptionFilter InnerExceptionFilter => base.InnerFilter as IExceptionFilter;

	public ExceptionFilterTracer(IExceptionFilter innerFilter, ITraceWriter traceWriter)
		: base(innerFilter, traceWriter)
	{
	}

	public Task ExecuteExceptionFilterAsync(HttpActionExecutedContext actionExecutedContext, CancellationToken cancellationToken)
	{
		return base.TraceWriter.TraceBeginEndAsync(actionExecutedContext.Request, TraceCategories.FiltersCategory, TraceLevel.Info, InnerExceptionFilter.GetType().Name, "ExecuteExceptionFilterAsync", delegate(TraceRecord tr)
		{
			tr.Exception = actionExecutedContext.Exception;
		}, () => InnerExceptionFilter.ExecuteExceptionFilterAsync(actionExecutedContext, cancellationToken), delegate(TraceRecord tr)
		{
			tr.Exception = actionExecutedContext.Exception;
		}, null);
	}
}
