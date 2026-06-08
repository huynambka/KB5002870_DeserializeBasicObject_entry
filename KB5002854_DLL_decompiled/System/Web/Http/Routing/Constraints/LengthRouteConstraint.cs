using System.Collections.Generic;
using System.Globalization;
using System.Net.Http;

namespace System.Web.Http.Routing.Constraints;

public class LengthRouteConstraint : IHttpRouteConstraint
{
	public int? Length { get; private set; }

	public int? MinLength { get; private set; }

	public int? MaxLength { get; private set; }

	public LengthRouteConstraint(int length)
	{
		if (length < 0)
		{
			throw Error.ArgumentMustBeGreaterThanOrEqualTo("length", length, 0);
		}
		Length = length;
	}

	public LengthRouteConstraint(int minLength, int maxLength)
	{
		if (minLength < 0)
		{
			throw Error.ArgumentMustBeGreaterThanOrEqualTo("minLength", minLength, 0);
		}
		if (maxLength < 0)
		{
			throw Error.ArgumentMustBeGreaterThanOrEqualTo("maxLength", maxLength, 0);
		}
		MinLength = minLength;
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
			int length = text.Length;
			if (Length.HasValue)
			{
				return length == Length.Value;
			}
			if (length >= MinLength.Value)
			{
				return length <= MaxLength.Value;
			}
			return false;
		}
		return false;
	}
}
