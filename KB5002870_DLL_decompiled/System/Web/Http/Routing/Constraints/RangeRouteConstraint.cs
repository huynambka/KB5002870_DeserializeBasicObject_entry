using System.Collections.Generic;
using System.Globalization;
using System.Net.Http;

namespace System.Web.Http.Routing.Constraints;

public class RangeRouteConstraint : IHttpRouteConstraint
{
	public long Min { get; private set; }

	public long Max { get; private set; }

	public RangeRouteConstraint(long min, long max)
	{
		Min = min;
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
				if (num >= Min)
				{
					return num <= Max;
				}
				return false;
			}
			string s = Convert.ToString(value, CultureInfo.InvariantCulture);
			if (long.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
			{
				if (result >= Min)
				{
					return result <= Max;
				}
				return false;
			}
		}
		return false;
	}
}
