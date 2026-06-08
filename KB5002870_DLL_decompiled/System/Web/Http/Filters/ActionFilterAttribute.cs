using System.Net.Http;
using System.Runtime.ExceptionServices;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http.Controllers;
using System.Web.Http.Properties;

namespace System.Web.Http.Filters;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = true, AllowMultiple = true)]
public abstract class ActionFilterAttribute : FilterAttribute, IActionFilter, IFilter
{
	public virtual void OnActionExecuting(HttpActionContext actionContext)
	{
	}

	public virtual void OnActionExecuted(HttpActionExecutedContext actionExecutedContext)
	{
	}

	public virtual Task OnActionExecutingAsync(HttpActionContext actionContext, CancellationToken cancellationToken)
	{
		try
		{
			OnActionExecuting(actionContext);
		}
		catch (Exception exception)
		{
			return TaskHelpers.FromError(exception);
		}
		return TaskHelpers.Completed();
	}

	public virtual Task OnActionExecutedAsync(HttpActionExecutedContext actionExecutedContext, CancellationToken cancellationToken)
	{
		try
		{
			OnActionExecuted(actionExecutedContext);
		}
		catch (Exception exception)
		{
			return TaskHelpers.FromError(exception);
		}
		return TaskHelpers.Completed();
	}

	Task<HttpResponseMessage> IActionFilter.ExecuteActionFilterAsync(HttpActionContext actionContext, CancellationToken cancellationToken, Func<Task<HttpResponseMessage>> continuation)
	{
		if (actionContext == null)
		{
			throw Error.ArgumentNull("actionContext");
		}
		if (continuation == null)
		{
			throw Error.ArgumentNull("continuation");
		}
		return ExecuteActionFilterAsyncCore(actionContext, cancellationToken, continuation);
	}

	private async Task<HttpResponseMessage> ExecuteActionFilterAsyncCore(HttpActionContext actionContext, CancellationToken cancellationToken, Func<Task<HttpResponseMessage>> continuation)
	{
		await OnActionExecutingAsync(actionContext, cancellationToken);
		if (actionContext.Response != null)
		{
			return actionContext.Response;
		}
		return await CallOnActionExecutedAsync(actionContext, cancellationToken, continuation);
	}

	private async Task<HttpResponseMessage> CallOnActionExecutedAsync(HttpActionContext actionContext, CancellationToken cancellationToken, Func<Task<HttpResponseMessage>> continuation)
	{
		cancellationToken.ThrowIfCancellationRequested();
		HttpResponseMessage response = null;
		ExceptionDispatchInfo exceptionInfo = null;
		try
		{
			response = await continuation();
		}
		catch (Exception source)
		{
			exceptionInfo = ExceptionDispatchInfo.Capture(source);
		}
		Exception exception = exceptionInfo?.SourceException;
		HttpActionExecutedContext executedContext = new HttpActionExecutedContext(actionContext, exception)
		{
			Response = response
		};
		try
		{
			await OnActionExecutedAsync(executedContext, cancellationToken);
		}
		catch
		{
			actionContext.Response = null;
			throw;
		}
		if (executedContext.Response != null)
		{
			return executedContext.Response;
		}
		Exception newException = executedContext.Exception;
		if (newException != null)
		{
			if (newException != exception)
			{
				throw newException;
			}
			exceptionInfo.Throw();
		}
		throw Error.InvalidOperation(SRResources.ActionFilterAttribute_MustSupplyResponseOrException, GetType().Name);
	}
}
