using System.Net.Http;
using System.Runtime.ExceptionServices;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http.ExceptionHandling;
using System.Web.Http.Filters;

namespace System.Web.Http.Controllers;

internal class ExceptionFilterResult : IHttpActionResult
{
	private readonly HttpActionContext _context;

	private readonly IExceptionFilter[] _filters;

	private readonly IExceptionLogger _exceptionLogger;

	private readonly IExceptionHandler _exceptionHandler;

	private readonly IHttpActionResult _innerResult;

	public ExceptionFilterResult(HttpActionContext context, IExceptionFilter[] filters, IExceptionLogger exceptionLogger, IExceptionHandler exceptionHandler, IHttpActionResult innerResult)
	{
		_context = context;
		_filters = filters;
		_exceptionLogger = exceptionLogger;
		_exceptionHandler = exceptionHandler;
		_innerResult = innerResult;
	}

	public async Task<HttpResponseMessage> ExecuteAsync(CancellationToken cancellationToken)
	{
		ExceptionDispatchInfo exceptionInfo;
		try
		{
			return await _innerResult.ExecuteAsync(cancellationToken);
		}
		catch (Exception source)
		{
			exceptionInfo = ExceptionDispatchInfo.Capture(source);
		}
		Exception exception = exceptionInfo.SourceException;
		bool isCancellationException = exception is OperationCanceledException;
		ExceptionContext exceptionContext = new ExceptionContext(exception, ExceptionCatchBlocks.IExceptionFilter, _context);
		if (!isCancellationException)
		{
			await _exceptionLogger.LogAsync(exceptionContext, cancellationToken);
		}
		HttpActionExecutedContext executedContext = new HttpActionExecutedContext(_context, exception);
		for (int i = _filters.Length - 1; i >= 0; i--)
		{
			IExceptionFilter exceptionFilter = _filters[i];
			await exceptionFilter.ExecuteExceptionFilterAsync(executedContext, cancellationToken);
		}
		if (executedContext.Response == null && !isCancellationException)
		{
			executedContext.Response = await _exceptionHandler.HandleAsync(exceptionContext, cancellationToken);
		}
		if (executedContext.Response != null)
		{
			return executedContext.Response;
		}
		if (exception == executedContext.Exception)
		{
			exceptionInfo.Throw();
		}
		throw executedContext.Exception;
	}
}
