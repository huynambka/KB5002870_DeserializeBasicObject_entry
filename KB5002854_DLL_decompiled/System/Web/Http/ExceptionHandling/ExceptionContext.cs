using System.Net.Http;
using System.Web.Http.Controllers;
using System.Web.Http.Properties;

namespace System.Web.Http.ExceptionHandling;

public class ExceptionContext
{
	public Exception Exception { get; private set; }

	public ExceptionContextCatchBlock CatchBlock { get; private set; }

	public HttpRequestMessage Request { get; set; }

	public HttpRequestContext RequestContext { get; set; }

	public HttpControllerContext ControllerContext { get; set; }

	public HttpActionContext ActionContext { get; set; }

	public HttpResponseMessage Response { get; set; }

	public ExceptionContext(Exception exception, ExceptionContextCatchBlock catchBlock)
	{
		if (exception == null)
		{
			throw new ArgumentNullException("exception");
		}
		Exception = exception;
		if (catchBlock == null)
		{
			throw new ArgumentNullException("catchBlock");
		}
		CatchBlock = catchBlock;
	}

	public ExceptionContext(Exception exception, ExceptionContextCatchBlock catchBlock, HttpActionContext actionContext)
		: this(exception, catchBlock)
	{
		if (actionContext == null)
		{
			throw new ArgumentNullException("actionContext");
		}
		ActionContext = actionContext;
		HttpControllerContext controllerContext = actionContext.ControllerContext;
		if (controllerContext == null)
		{
			throw new ArgumentException(Error.Format(SRResources.TypePropertyMustNotBeNull, typeof(HttpActionContext).Name, "ControllerContext"), "actionContext");
		}
		ControllerContext = controllerContext;
		HttpRequestContext requestContext = controllerContext.RequestContext;
		RequestContext = requestContext;
		HttpRequestMessage request = controllerContext.Request;
		if (request == null)
		{
			throw new ArgumentException(Error.Format(SRResources.TypePropertyMustNotBeNull, typeof(HttpControllerContext).Name, "Request"), "actionContext");
		}
		Request = request;
	}

	public ExceptionContext(Exception exception, ExceptionContextCatchBlock catchBlock, HttpRequestMessage request)
		: this(exception, catchBlock)
	{
		if (request == null)
		{
			throw new ArgumentNullException("request");
		}
		Request = request;
		RequestContext = request.GetRequestContext();
	}

	public ExceptionContext(Exception exception, ExceptionContextCatchBlock catchBlock, HttpRequestMessage request, HttpResponseMessage response)
		: this(exception, catchBlock)
	{
		if (request == null)
		{
			throw new ArgumentNullException("request");
		}
		Request = request;
		RequestContext = request.GetRequestContext();
		if (response == null)
		{
			throw new ArgumentNullException("response");
		}
		Response = response;
	}
}
