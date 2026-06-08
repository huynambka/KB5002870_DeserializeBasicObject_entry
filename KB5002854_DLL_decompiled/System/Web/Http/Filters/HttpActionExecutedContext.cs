using System.Net.Http;
using System.Web.Http.Controllers;

namespace System.Web.Http.Filters;

public class HttpActionExecutedContext
{
	private HttpActionContext _actionContext;

	public HttpActionContext ActionContext
	{
		get
		{
			return _actionContext;
		}
		set
		{
			if (value == null)
			{
				throw Error.PropertyNull();
			}
			_actionContext = value;
		}
	}

	public Exception Exception { get; set; }

	public HttpResponseMessage Response
	{
		get
		{
			if (ActionContext == null)
			{
				return null;
			}
			return ActionContext.Response;
		}
		set
		{
			ActionContext.Response = value;
		}
	}

	public HttpRequestMessage Request
	{
		get
		{
			if (ActionContext == null || ActionContext.ControllerContext == null)
			{
				return null;
			}
			return ActionContext.ControllerContext.Request;
		}
	}

	public HttpActionExecutedContext(HttpActionContext actionContext, Exception exception)
	{
		if (actionContext == null)
		{
			throw Error.ArgumentNull("actionContext");
		}
		Exception = exception;
		_actionContext = actionContext;
	}

	public HttpActionExecutedContext()
	{
	}
}
