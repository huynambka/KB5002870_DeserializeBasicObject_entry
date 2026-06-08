using System.Collections.Generic;
using System.Globalization;
using System.Net.Http;

namespace System.Web.Http.Routing.Constraints;

public class DateTimeRouteConstraint : IHttpRouteConstraint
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
			if (value is DateTime)
			{
				return true;
			}
			string s = Convert.ToString(value, CultureInfo.InvariantCulture);
			DateTime result;
			return DateTime.TryParse(s, CultureInfo.InvariantCulture, DateTimeStyles.None, out result);
		}
		return false;
	}
}
