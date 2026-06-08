using System.Collections.Generic;
using System.Net.Http;
using System.Web.Http.Controllers;
using System.Web.Http.Properties;

namespace System.Web.Http.Routing;

public class UrlHelper
{
	private HttpRequestMessage _request;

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

	public UrlHelper()
	{
	}

	public UrlHelper(HttpRequestMessage request)
	{
		if (request == null)
		{
			throw Error.ArgumentNull("request");
		}
		Request = request;
	}

	public virtual string Content(string path)
	{
		if (string.IsNullOrEmpty(path))
		{
			throw Error.ArgumentNullOrEmpty("path");
		}
		if (Request == null)
		{
			throw Error.InvalidOperation(SRResources.RequestIsNull, "UrlHelper");
		}
		if (path.StartsWith("~/", StringComparison.Ordinal))
		{
			HttpRequestContext requestContext = Request.GetRequestContext();
			string text;
			if (requestContext != null)
			{
				text = requestContext.VirtualPathRoot;
			}
			else
			{
				HttpConfiguration configuration = Request.GetConfiguration();
				if (configuration == null)
				{
					throw Error.InvalidOperation(SRResources.HttpRequestMessageExtensions_NoConfiguration);
				}
				text = configuration.VirtualPathRoot;
			}
			if (text == null)
			{
				text = "/";
			}
			if (!text.StartsWith("/", StringComparison.Ordinal))
			{
				text = "/" + text;
			}
			if (!text.EndsWith("/", StringComparison.Ordinal))
			{
				text += "/";
			}
			return new Uri(Request.RequestUri, text + path.Substring("~/".Length)).AbsoluteUri;
		}
		return new Uri(Request.RequestUri, path).AbsoluteUri;
	}

	public virtual string Route(string routeName, object routeValues)
	{
		return Route(routeName, new HttpRouteValueDictionary(routeValues));
	}

	public virtual string Route(string routeName, IDictionary<string, object> routeValues)
	{
		return GetVirtualPath(Request, routeName, routeValues);
	}

	public virtual string Link(string routeName, object routeValues)
	{
		return Link(routeName, new HttpRouteValueDictionary(routeValues));
	}

	public virtual string Link(string routeName, IDictionary<string, object> routeValues)
	{
		string text = Route(routeName, routeValues);
		if (!string.IsNullOrEmpty(text))
		{
			text = new Uri(Request.RequestUri, text).AbsoluteUri;
		}
		return text;
	}

	private static string GetVirtualPath(HttpRequestMessage request, string routeName, IDictionary<string, object> routeValues)
	{
		if (routeValues == null)
		{
			routeValues = new HttpRouteValueDictionary();
			routeValues.Add(HttpRoute.HttpRouteKey, true);
		}
		else
		{
			routeValues = new HttpRouteValueDictionary(routeValues);
			if (!routeValues.ContainsKey(HttpRoute.HttpRouteKey))
			{
				routeValues.Add(HttpRoute.HttpRouteKey, true);
			}
		}
		HttpConfiguration configuration = request.GetConfiguration();
		if (configuration == null)
		{
			throw Error.InvalidOperation(SRResources.HttpRequestMessageExtensions_NoConfiguration);
		}
		return configuration.Routes.GetVirtualPath(request, routeName, routeValues)?.VirtualPath;
	}
}
