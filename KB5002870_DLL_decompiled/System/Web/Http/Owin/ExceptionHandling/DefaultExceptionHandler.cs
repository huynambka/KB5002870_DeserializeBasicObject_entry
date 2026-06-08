using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http.ExceptionHandling;
using System.Web.Http.Owin.Properties;
using System.Web.Http.Results;

namespace System.Web.Http.Owin.ExceptionHandling;

internal class DefaultExceptionHandler : IExceptionHandler
{
	public Task HandleAsync(ExceptionHandlerContext context, CancellationToken cancellationToken)
	{
		Handle(context);
		return TaskHelpers.Completed();
	}

	private static void Handle(ExceptionHandlerContext context)
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Expected O, but got Unknown
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		ExceptionContext exceptionContext = context.ExceptionContext;
		HttpRequestMessage request = exceptionContext.Request;
		if (request == null)
		{
			throw new ArgumentException(Error.Format(OwinResources.TypePropertyMustNotBeNull, typeof(ExceptionContext).Name, "Request"), "context");
		}
		context.Result = (IHttpActionResult)new ResponseMessageResult(HttpRequestMessageExtensions.CreateErrorResponse(request, HttpStatusCode.InternalServerError, exceptionContext.Exception));
	}
}
