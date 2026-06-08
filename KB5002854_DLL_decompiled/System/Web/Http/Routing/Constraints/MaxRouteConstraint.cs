using System.Collections.Generic;
using System.Globalization;
using System.Net.Http;

namespace System.Web.Http.Routing.Constraints;

public class MaxRouteConstraint : IHttpRouteConstraint
{
	public long Max { get; private set; }

	public MaxRouteConstraint(long max)
	{
		Max = max;
	}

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
			if (value is long num)
			{
				return num <= Max;
			}
			string s = Convert.ToString(value, CultureInfo.InvariantCulture);
			if (long.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
			{
				return result <= Max;
			}
		}
		return false;
	}
}
