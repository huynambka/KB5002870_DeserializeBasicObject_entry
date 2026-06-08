using System.Collections.Generic;
using System.Globalization;
using System.Net.Http;

namespace System.Web.Http.Routing.Constraints;

public class GuidRouteConstraint : IHttpRouteConstraint
{
	public bool Match(HttpRequestMessage request, IHttpRoute route, string parameterName, IDictionary<string, object> values, HttpRouteDirection routeDirection)
	{
		if (parameterName == null)
		{
			throw Error.ArgumentNull("parameterName");
		}
		if (values == null)
		{
			throw Error.ArgumentNull("values");
		}
		if (values.TryGetValue(parameterName, out var value) && value != null)
		{
			if (value is Guid)
			{
				return true;
			}
			string input = Convert.ToString(value, CultureInfo.InvariantCulture);
			Guid result;
			return Guid.TryParse(input, out result);
		}
		return false;
	}
}
