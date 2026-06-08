using System.Net.Http;
using System.Web.Http.Controllers;

namespace System.Web.Http.Filters;

public class HttpAuthenticationChallengeContext
{
	private IHttpActionResult _result;

	public HttpActionContext ActionContext { get; private set; }

	public IHttpActionResult Result
	{
		get
		{
			return _result;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			_result = value;
		}
	}

	public HttpRequestMessage Request => ActionContext.Request;

	public HttpAuthenticationChallengeContext(HttpActionContext actionContext, IHttpActionResult result)
	{
		if (actionContext == null)
		{
			throw new ArgumentNullException("actionContext");
		}
		if (result == null)
		{
			throw new ArgumentNullException("result");
		}
		ActionContext = actionContext;
		Result = result;
	}
}
