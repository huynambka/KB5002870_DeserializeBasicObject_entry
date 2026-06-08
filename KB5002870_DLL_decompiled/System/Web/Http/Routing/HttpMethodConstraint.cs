using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Net.Http;

namespace System.Web.Http.Routing;

public class HttpMethodConstraint : IHttpRouteConstraint
{
	public Collection<HttpMethod> AllowedMethods { get; private set; }

	public HttpMethodConstraint(params HttpMethod[] allowedMethods)
	{
		if (allowedMethods == null)
		{
			throw Error.ArgumentNull("allowedMethods");
		}
		AllowedMethods = new Collection<HttpMethod>(allowedMethods);
	}

	protected virtual bool Match(HttpRequestMessage request, IHttpRoute route, string parameterName, IDictionary<string, object> values, HttpRouteDirection routeDirection)
	{
		if (request == null)
		{
			throw Error.ArgumentNull("request");
		}
		if (route == null)
		{
			throw Error.ArgumentNull("route");
		}
		if (parameterName == null)
		{
			throw Error.ArgumentNull("parameterName");
		}
		if (values == null)
		{
			throw Error.ArgumentNull("values");
		}
		switch (routeDirection)
		{
		case HttpRouteDirection.UriResolution:
			return AllowedMethods.Contains(request.Method);
		case HttpRouteDirection.UriGeneration:
		{
			if (!values.TryGetValue<HttpMethod>(parameterName, out var value))
			{
				return true;
			}
			return AllowedMethods.Contains(value);
		}
		default:
			throw Error.InvalidEnumArgument(string.Empty, (int)routeDirection, typeof(HttpRouteDirection));
		}
	}

	bool IHttpRouteConstraint.Match(HttpRequestMessage request, IHttpRoute route, string parameterName, IDictionary<string, object> values, HttpRouteDirection routeDirection)
	{
		return Match(request, route, parameterName, values, routeDirection);
	}
}
