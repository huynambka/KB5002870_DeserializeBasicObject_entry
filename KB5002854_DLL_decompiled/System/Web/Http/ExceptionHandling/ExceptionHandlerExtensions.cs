using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http.Properties;

namespace System.Web.Http.ExceptionHandling;

public static class ExceptionHandlerExtensions
{
	public static Task<HttpResponseMessage> HandleAsync(this IExceptionHandler handler, ExceptionContext context, CancellationToken cancellationToken)
	{
		if (handler == null)
		{
			throw new ArgumentNullException("handler");
		}
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		ExceptionHandlerContext context2 = new ExceptionHandlerContext(context);
		return HandleAsyncCore(handler, context2, cancellationToken);
	}

	private static async Task<HttpResponseMessage> HandleAsyncCore(IExceptionHandler handler, ExceptionHandlerContext context, CancellationToken cancellationToken)
	{
		await handler.HandleAsync(context, cancellationToken);
		IHttpActionResult result = context.Result;
		if (result == null)
		{
			return null;
		}
		HttpResponseMessage response = await result.ExecuteAsync(cancellationToken);
		if (response == null)
		{
			throw new InvalidOperationException(Error.Format(SRResources.TypeMethodMustNotReturnNull, typeof(IHttpActionResult).Name, "ExecuteAsync"));
		}
		return response;
	}
}
