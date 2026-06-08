using System.Net.Http;
using System.Web.Http.Controllers;

namespace System.Web.Http.ExceptionHandling;

public class ExceptionHandlerContext
{
	private readonly ExceptionContext _exceptionContext;

	public ExceptionContext ExceptionContext => _exceptionContext;

	public IHttpActionResult Result { get; set; }

	public Exception Exception => _exceptionContext.Exception;

	public ExceptionContextCatchBlock CatchBlock => _exceptionContext.CatchBlock;

	public HttpRequestMessage Request => _exceptionContext.Request;

	public HttpRequestContext RequestContext => _exceptionContext.RequestContext;

	public ExceptionHandlerContext(ExceptionContext exceptionContext)
	{
		if (exceptionContext == null)
		{
			throw new ArgumentNullException("exceptionContext");
		}
		_exceptionContext = exceptionContext;
	}
}
