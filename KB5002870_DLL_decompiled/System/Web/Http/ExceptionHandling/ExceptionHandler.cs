using System.Threading;
using System.Threading.Tasks;

namespace System.Web.Http.ExceptionHandling;

public abstract class ExceptionHandler : IExceptionHandler
{
	Task IExceptionHandler.HandleAsync(ExceptionHandlerContext context, CancellationToken cancellationToken)
	{
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		_ = context.ExceptionContext;
		if (!ShouldHandle(context))
		{
			return TaskHelpers.Completed();
		}
		return HandleAsync(context, cancellationToken);
	}

	public virtual Task HandleAsync(ExceptionHandlerContext context, CancellationToken cancellationToken)
	{
		Handle(context);
		return TaskHelpers.Completed();
	}

	public virtual void Handle(ExceptionHandlerContext context)
	{
	}

	public virtual bool ShouldHandle(ExceptionHandlerContext context)
	{
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		ExceptionContext exceptionContext = context.ExceptionContext;
		ExceptionContextCatchBlock catchBlock = exceptionContext.CatchBlock;
		return catchBlock.IsTopLevel;
	}
}
