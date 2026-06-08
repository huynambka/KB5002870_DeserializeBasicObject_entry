using System.Collections.Generic;
using System.Net.Http;

namespace System.Web.Http.Routing.Constraints;

public class CompoundRouteConstraint : IHttpRouteConstraint
{
	public IEnumerable<IHttpRouteConstraint> Constraints { get; private set; }

	public CompoundRouteConstraint(IList<IHttpRouteConstraint> constraints)
	{
		if (constraints == null)
		{
			throw Error.ArgumentNull("constraints");
		}
		Constraints = constraints;
	}

	public bool Match(HttpRequestMessage request, IHttpRoute route, string parameterName, IDictionary<string, object> values, HttpRouteDirection routeDirection)
	{
		foreach (IHttpRouteConstraint constraint in Constraints)
		{
			if (!constraint.Match(request, route, parameterName, values, routeDirection))
			{
				return false;
			}
		}
		return true;
	}
}
