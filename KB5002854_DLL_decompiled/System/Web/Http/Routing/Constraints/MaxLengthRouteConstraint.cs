using System.Collections.Generic;
using System.Globalization;
using System.Net.Http;

namespace System.Web.Http.Routing.Constraints;

public class MaxLengthRouteConstraint : IHttpRouteConstraint
{
	public int MaxLength { get; private set; }

	public MaxLengthRouteConstraint(int maxLength)
	{
		if (maxLength < 0)
		{
			throw Error.ArgumentMustBeGreaterThanOrEqualTo("maxLength", maxLength, 0);
		}
		MaxLength = maxLength;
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
			return text.Length <= MaxLength;
		}
		return false;
	}
}
