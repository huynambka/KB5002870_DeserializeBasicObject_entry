using System.Collections.Generic;
using System.Globalization;
using System.Net.Http;
using System.Text.RegularExpressions;

namespace System.Web.Http.Routing.Constraints;

public class RegexRouteConstraint : IHttpRouteConstraint
{
	private readonly Regex _regex;

	public string Pattern { get; private set; }

	public RegexRouteConstraint(string pattern)
	{
		Pattern = pattern;
		_regex = new Regex(pattern, RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.CultureInvariant);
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
			string input = Convert.ToString(value, CultureInfo.InvariantCulture);
			return _regex.IsMatch(input);
		}
		return false;
	}
}
