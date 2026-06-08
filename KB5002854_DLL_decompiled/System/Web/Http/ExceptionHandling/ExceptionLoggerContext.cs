using System.Net.Http;
using System.Web.Http.Controllers;

namespace System.Web.Http.ExceptionHandling;

public class ExceptionLoggerContext
{
	private readonly ExceptionContext _exceptionContext;

	public ExceptionContext ExceptionContext => _exceptionContext;

	public Exception Exception => _exceptionContext.Exception;

	public ExceptionContextCatchBlock CatchBlock => _exceptionContext.CatchBlock;

	public HttpRequestMessage Request => _exceptionContext.Request;

	public HttpRequestContext RequestContext => _exceptionContext.RequestContext;

	public bool CallsHandler
	{
		get
		{
			ExceptionContextCatchBlock catchBlock = _exceptionContext.CatchBlock;
			return catchBlock.CallsHandler;
		}
	}

	public ExceptionLoggerContext(ExceptionContext exceptionContext)
	{
		if (exceptionContext == null)
		{
			throw new ArgumentNullException("exceptionContext");
		}
		_exceptionContext = exceptionContext;
	}
}
