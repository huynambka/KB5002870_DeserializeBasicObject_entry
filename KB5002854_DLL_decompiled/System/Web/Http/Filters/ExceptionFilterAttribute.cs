using System.Threading;
using System.Threading.Tasks;

namespace System.Web.Http.Filters;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = true, AllowMultiple = true)]
public abstract class ExceptionFilterAttribute : FilterAttribute, IExceptionFilter, IFilter
{
	public virtual void OnException(HttpActionExecutedContext actionExecutedContext)
	{
	}

	public virtual Task OnExceptionAsync(HttpActionExecutedContext actionExecutedContext, CancellationToken cancellationToken)
	{
		try
		{
			OnException(actionExecutedContext);
		}
		catch (Exception exception)
		{
			return TaskHelpers.FromError(exception);
		}
		return TaskHelpers.Completed();
	}

	Task IExceptionFilter.ExecuteExceptionFilterAsync(HttpActionExecutedContext actionExecutedContext, CancellationToken cancellationToken)
	{
		if (actionExecutedContext == null)
		{
			throw Error.ArgumentNull("actionExecutedContext");
		}
		return ExecuteExceptionFilterAsyncCore(actionExecutedContext, cancellationToken);
	}

	private async Task ExecuteExceptionFilterAsyncCore(HttpActionExecutedContext actionExecutedContext, CancellationToken cancellationToken)
	{
		await OnExceptionAsync(actionExecutedContext, cancellationToken);
	}
}
