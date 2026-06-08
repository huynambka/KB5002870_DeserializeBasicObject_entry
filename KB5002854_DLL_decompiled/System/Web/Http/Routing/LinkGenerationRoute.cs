using System.Collections.Generic;
using System.Net.Http;

namespace System.Web.Http.Routing;

internal class LinkGenerationRoute : IHttpRoute
{
	private readonly IHttpRoute _innerRoute;

	public string RouteTemplate => _innerRoute.RouteTemplate;

	public IDictionary<string, object> Defaults => _innerRoute.Defaults;

	public IDictionary<string, object> Constraints => _innerRoute.Constraints;

	public IDictionary<string, object> DataTokens => _innerRoute.DataTokens;

	public HttpMessageHandler Handler => null;

	public LinkGenerationRoute(IHttpRoute innerRoute)
	{
		if (innerRoute == null)
		{
			throw new ArgumentNullException("innerRoute");
		}
		_innerRoute = innerRoute;
	}

	public IHttpRouteData GetRouteData(string virtualPathRoot, HttpRequestMessage request)
	{
		return null;
	}

	public IHttpVirtualPathData GetVirtualPath(HttpRequestMessage request, IDictionary<string, object> values)
	{
		return _innerRoute.GetVirtualPath(request, values);
	}
}
