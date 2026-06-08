using System.Collections.Generic;
using System.Net.Http;
using System.Web.Http.ModelBinding;

namespace System.Web.Http.Controllers;

public class HttpActionContext
{
	private readonly ModelStateDictionary _modelState = new ModelStateDictionary();

	private readonly Dictionary<string, object> _operationArguments = new Dictionary<string, object>();

	private HttpActionDescriptor _actionDescriptor;

	private HttpControllerContext _controllerContext;

	public HttpControllerContext ControllerContext
	{
		get
		{
			return _controllerContext;
		}
		set
		{
			if (value == null)
			{
				throw Error.PropertyNull();
			}
			_controllerContext = value;
		}
	}

	public HttpActionDescriptor ActionDescriptor
	{
		get
		{
			return _actionDescriptor;
		}
		set
		{
			if (value == null)
			{
				throw Error.PropertyNull();
			}
			_actionDescriptor = value;
		}
	}

	public ModelStateDictionary ModelState => _modelState;

	public Dictionary<string, object> ActionArguments => _operationArguments;

	public HttpResponseMessage Response { get; set; }

	public HttpRequestMessage Request
	{
		get
		{
			if (_controllerContext == null)
			{
				return null;
			}
			return _controllerContext.Request;
		}
	}

	public HttpRequestContext RequestContext
	{
		get
		{
			if (_controllerContext == null)
			{
				return null;
			}
			return _controllerContext.RequestContext;
		}
	}

	public HttpActionContext(HttpControllerContext controllerContext, HttpActionDescriptor actionDescriptor)
	{
		if (controllerContext == null)
		{
			throw Error.ArgumentNull("controllerContext");
		}
		if (actionDescriptor == null)
		{
			throw Error.ArgumentNull("actionDescriptor");
		}
		_controllerContext = controllerContext;
		_actionDescriptor = actionDescriptor;
	}

	public HttpActionContext()
	{
	}
}
