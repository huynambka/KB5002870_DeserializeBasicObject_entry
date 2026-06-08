using System.Net.Http;
using System.Web.Http.Routing;

namespace System.Web.Http.Controllers;

public class HttpControllerContext
{
	private HttpRequestContext _requestContext;

	private HttpRequestMessage _request;

	private HttpControllerDescriptor _controllerDescriptor;

	private IHttpController _controller;

	public HttpConfiguration Configuration
	{
		get
		{
			return _requestContext.Configuration;
		}
		set
		{
			if (value == null)
			{
				throw Error.PropertyNull();
			}
			_requestContext.Configuration = value;
		}
	}

	public HttpControllerDescriptor ControllerDescriptor
	{
		get
		{
			return _controllerDescriptor;
		}
		set
		{
			if (value == null)
			{
				throw Error.PropertyNull();
			}
			_controllerDescriptor = value;
		}
	}

	public IHttpController Controller
	{
		get
		{
			return _controller;
		}
		set
		{
			if (value == null)
			{
				throw Error.PropertyNull();
			}
			_controller = value;
		}
	}

	public HttpRequestMessage Request
	{
		get
		{
			return _request;
		}
		set
		{
			if (value == null)
			{
				throw Error.PropertyNull();
			}
			_request = value;
		}
	}

	public HttpRequestContext RequestContext
	{
		get
		{
			return _requestContext;
		}
		set
		{
			if (value == null)
			{
				throw Error.PropertyNull();
			}
			_requestContext = value;
		}
	}

	public IHttpRouteData RouteData
	{
		get
		{
			return _requestContext.RouteData;
		}
		set
		{
			if (value == null)
			{
				throw Error.PropertyNull();
			}
			_requestContext.RouteData = value;
		}
	}

	public HttpControllerContext(HttpRequestContext requestContext, HttpRequestMessage request, HttpControllerDescriptor controllerDescriptor, IHttpController controller)
	{
		if (requestContext == null)
		{
			throw Error.ArgumentNull("requestContext");
		}
		if (request == null)
		{
			throw Error.ArgumentNull("request");
		}
		if (controllerDescriptor == null)
		{
			throw Error.ArgumentNull("controllerDescriptor");
		}
		if (controller == null)
		{
			throw Error.ArgumentNull("controller");
		}
		_requestContext = requestContext;
		_request = request;
		_controllerDescriptor = controllerDescriptor;
		_controller = controller;
	}

	public HttpControllerContext(HttpConfiguration configuration, IHttpRouteData routeData, HttpRequestMessage request)
	{
		if (configuration == null)
		{
			throw Error.ArgumentNull("configuration");
		}
		if (routeData == null)
		{
			throw Error.ArgumentNull("routeData");
		}
		if (request == null)
		{
			throw Error.ArgumentNull("request");
		}
		_requestContext = new HttpRequestContext
		{
			Configuration = configuration,
			RouteData = routeData
		};
		_request = request;
	}

	public HttpControllerContext()
	{
		_requestContext = new HttpRequestContext();
	}
}
