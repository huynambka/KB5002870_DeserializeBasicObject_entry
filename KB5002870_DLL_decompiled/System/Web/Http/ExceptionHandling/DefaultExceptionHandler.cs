using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http.Properties;
using System.Web.Http.Results;

namespace System.Web.Http.ExceptionHandling;

internal class DefaultExceptionHandler : IExceptionHandler
{
	public Task HandleAsync(ExceptionHandlerContext context, CancellationToken cancellationToken)
	{
		Handle(context);
		return TaskHelpers.Completed();
	}

	private static void Handle(ExceptionHandlerContext context)
	{
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		ExceptionContext exceptionContext = context.ExceptionContext;
		Exception exception = exceptionContext.Exception;
		HttpRequestMessage request = exceptionContext.Request;
		if (request == null)
		{
			throw new ArgumentException(Error.Format(SRResources.TypePropertyMustNotBeNull, typeof(ExceptionContext).Name, "Request"), "context");
		}
		if (exceptionContext.CatchBlock != ExceptionCatchBlocks.IExceptionFilter)
		{
			context.Result = new ResponseMessageResult(request.CreateErrorResponse(HttpStatusCode.InternalServerError, exception));
		}
	}
}
