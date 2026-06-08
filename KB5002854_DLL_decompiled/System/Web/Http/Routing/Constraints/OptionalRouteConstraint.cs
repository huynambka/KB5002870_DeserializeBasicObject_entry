using System.Collections.Generic;
using System.Net.Http;

namespace System.Web.Http.Routing.Constraints;

public class OptionalRouteConstraint : IHttpRouteConstraint
{
	public IHttpRouteConstraint InnerConstraint { get; private set; }

	public OptionalRouteConstraint(IHttpRouteConstraint innerConstraint)
	{
		if (innerConstraint == null)
		{
			throw Error.ArgumentNull("innerConstraint");
		}
		InnerConstraint = innerConstraint;
	}

	public bool Match(HttpRequestMessage request, IHttpRoute route, string parameterName, IDictionary<string, object> values, HttpRouteDirection routeDirection)
	{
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
		RouteParameter optional = RouteParameter.Optional;
		if (route.Defaults.TryGetValue(parameterName, out var value) && value == optional && values.TryGetValue(parameterName, out var value2) && value2 == optional)
		{
			return true;
		}
		return InnerConstraint.Match(request, route, parameterName, values, routeDirection);
	}
}
