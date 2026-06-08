using System.Collections.Generic;
using System.Globalization;
using System.Net.Http;

namespace System.Web.Http.Routing.Constraints;

public class MinLengthRouteConstraint : IHttpRouteConstraint
{
	public int MinLength { get; private set; }

	public MinLengthRouteConstraint(int minLength)
	{
		if (minLength < 0)
		{
			throw Error.ArgumentMustBeGreaterThanOrEqualTo("minLength", minLength, 0);
		}
		MinLength = minLength;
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
			string text = Convert.ToString(value, CultureInfo.InvariantCulture);
			return text.Length >= MinLength;
		}
		return false;
	}
}
