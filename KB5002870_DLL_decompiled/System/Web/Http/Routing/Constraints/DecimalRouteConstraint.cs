using System.Collections.Generic;
using System.Globalization;
using System.Net.Http;

namespace System.Web.Http.Routing.Constraints;

public class DecimalRouteConstraint : IHttpRouteConstraint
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
			if (value is decimal)
			{
				return true;
			}
			string s = Convert.ToString(value, CultureInfo.InvariantCulture);
			decimal result;
			return decimal.TryParse(s, NumberStyles.Number, CultureInfo.InvariantCulture, out result);
		}
		return false;
	}
}
