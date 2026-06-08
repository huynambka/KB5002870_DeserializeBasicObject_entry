using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Web.Http.Properties;

namespace System.Web.Http.Routing;

public class HttpRoute : IHttpRoute
{
	internal const string RoutingContextKey = "MS_RoutingContext";

	public static readonly string HttpRouteKey = "httproute";

	private string _routeTemplate;

	private HttpRouteValueDictionary _defaults;

	private HttpRouteValueDictionary _constraints;

	private HttpRouteValueDictionary _dataTokens;

	public IDictionary<string, object> Defaults => _defaults;

	public IDictionary<string, object> Constraints => _constraints;

	public IDictionary<string, object> DataTokens => _dataTokens;

	public HttpMessageHandler Handler { get; private set; }

	public string RouteTemplate => _routeTemplate;

	internal HttpParsedRoute ParsedRoute { get; private set; }

	public HttpRoute()
		: this(null, null, null, null, null, null)
	{
	}

	public HttpRoute(string routeTemplate)
		: this(routeTemplate, null, null, null, null, null)
	{
	}

	public HttpRoute(string routeTemplate, HttpRouteValueDictionary defaults)
		: this(routeTemplate, defaults, null, null, null, null)
	{
	}

	public HttpRoute(string routeTemplate, HttpRouteValueDictionary defaults, HttpRouteValueDictionary constraints)
		: this(routeTemplate, defaults, constraints, null, null, null)
	{
	}

	public HttpRoute(string routeTemplate, HttpRouteValueDictionary defaults, HttpRouteValueDictionary constraints, HttpRouteValueDictionary dataTokens)
		: this(routeTemplate, defaults, constraints, dataTokens, null, null)
	{
	}

	public HttpRoute(string routeTemplate, HttpRouteValueDictionary defaults, HttpRouteValueDictionary constraints, HttpRouteValueDictionary dataTokens, HttpMessageHandler handler)
		: this(routeTemplate, defaults, constraints, dataTokens, handler, null)
	{
	}

	internal HttpRoute(string routeTemplate, HttpRouteValueDictionary defaults, HttpRouteValueDictionary constraints, HttpRouteValueDictionary dataTokens, HttpMessageHandler handler, HttpParsedRoute parsedRoute)
	{
		_routeTemplate = ((routeTemplate == null) ? string.Empty : routeTemplate);
		_defaults = defaults ?? new HttpRouteValueDictionary();
		_constraints = constraints ?? new HttpRouteValueDictionary();
		_dataTokens = dataTokens ?? new HttpRouteValueDictionary();
		Handler = handler;
		if (parsedRoute == null)
		{
			ParsedRoute = RouteParser.Parse(routeTemplate);
		}
		else
		{
			ParsedRoute = parsedRoute;
		}
	}

	public virtual IHttpRouteData GetRouteData(string virtualPathRoot, HttpRequestMessage request)
	{
		if (virtualPathRoot == null)
		{
			throw Error.ArgumentNull("virtualPathRoot");
		}
		if (request == null)
		{
			throw Error.ArgumentNull("request");
		}
		RoutingContext orCreateRoutingContext = GetOrCreateRoutingContext(virtualPathRoot, request);
		if (!orCreateRoutingContext.IsValid)
		{
			return null;
		}
		HttpRouteValueDictionary httpRouteValueDictionary = ParsedRoute.Match(orCreateRoutingContext, _defaults);
		if (httpRouteValueDictionary == null)
		{
			return null;
		}
		if (!ProcessConstraints(request, httpRouteValueDictionary, HttpRouteDirection.UriResolution))
		{
			return null;
		}
		return new HttpRouteData(this, httpRouteValueDictionary);
	}

	private static RoutingContext GetOrCreateRoutingContext(string virtualPathRoot, HttpRequestMessage request)
	{
		if (!request.Properties.TryGetValue<RoutingContext>("MS_RoutingContext", out var value))
		{
			value = CreateRoutingContext(virtualPathRoot, request);
			request.Properties["MS_RoutingContext"] = value;
		}
		return value;
	}

	private static RoutingContext CreateRoutingContext(string virtualPathRoot, HttpRequestMessage request)
	{
		string text = "/" + request.RequestUri.GetComponents(UriComponents.Path, UriFormat.Unescaped);
		if (!text.StartsWith(virtualPathRoot, StringComparison.Ordinal) && !text.StartsWith(virtualPathRoot, StringComparison.OrdinalIgnoreCase))
		{
			return RoutingContext.Invalid();
		}
		string text2 = null;
		int length = virtualPathRoot.Length;
		text2 = ((text.Length <= length || text[length] != '/') ? text.Substring(length) : text.Substring(length + 1));
		return RoutingContext.Valid(RouteParser.SplitUriToPathSegmentStrings(text2));
	}

	public virtual IHttpVirtualPathData GetVirtualPath(HttpRequestMessage request, IDictionary<string, object> values)
	{
		if (request == null)
		{
			throw Error.ArgumentNull("request");
		}
		if (values != null && !values.Keys.Contains(HttpRouteKey, StringComparer.OrdinalIgnoreCase))
		{
			return null;
		}
		IDictionary<string, object> routeDictionaryWithoutHttpRouteKey = GetRouteDictionaryWithoutHttpRouteKey(values);
		IDictionary<string, object> currentValues = request.GetRouteData()?.Values;
		BoundRouteTemplate boundRouteTemplate = ParsedRoute.Bind(currentValues, routeDictionaryWithoutHttpRouteKey, _defaults, _constraints);
		if (boundRouteTemplate == null)
		{
			return null;
		}
		if (!ProcessConstraints(request, boundRouteTemplate.Values, HttpRouteDirection.UriGeneration))
		{
			return null;
		}
		return new HttpVirtualPathData(this, boundRouteTemplate.BoundTemplate);
	}

	private static IDictionary<string, object> GetRouteDictionaryWithoutHttpRouteKey(IDictionary<string, object> routeValues)
	{
		HttpRouteValueDictionary httpRouteValueDictionary = new HttpRouteValueDictionary();
		if (routeValues != null)
		{
			foreach (KeyValuePair<string, object> routeValue in routeValues)
			{
				if (!string.Equals(routeValue.Key, HttpRouteKey, StringComparison.OrdinalIgnoreCase))
				{
					httpRouteValueDictionary.Add(routeValue.Key, routeValue.Value);
				}
			}
		}
		return httpRouteValueDictionary;
	}

	protected virtual bool ProcessConstraint(HttpRequestMessage request, object constraint, string parameterName, HttpRouteValueDictionary values, HttpRouteDirection routeDirection)
	{
		if (constraint is IHttpRouteConstraint httpRouteConstraint)
		{
			return httpRouteConstraint.Match(request, this, parameterName, values, routeDirection);
		}
		if (!(constraint is string text))
		{
			throw Error.InvalidOperation(SRResources.Route_ValidationMustBeStringOrCustomConstraint, parameterName, RouteTemplate, typeof(IHttpRouteConstraint).Name);
		}
		values.TryGetValue(parameterName, out var value);
		string input = Convert.ToString(value, CultureInfo.InvariantCulture);
		string pattern = "^(" + text + ")$";
		return Regex.IsMatch(input, pattern, RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
	}

	private bool ProcessConstraints(HttpRequestMessage request, HttpRouteValueDictionary values, HttpRouteDirection routeDirection)
	{
		if (Constraints != null)
		{
			foreach (KeyValuePair<string, object> constraint in Constraints)
			{
				if (!ProcessConstraint(request, constraint.Value, constraint.Key, values, routeDirection))
				{
					return false;
				}
			}
		}
		return true;
	}

	internal static void ValidateConstraint(string routeTemplate, string name, object constraint)
	{
		if (constraint is IHttpRouteConstraint || constraint is string)
		{
			return;
		}
		throw CreateInvalidConstraintTypeException(routeTemplate, name);
	}

	private static Exception CreateInvalidConstraintTypeException(string routeTemplate, string name)
	{
		return Error.InvalidOperation(SRResources.Route_ValidationMustBeStringOrCustomConstraint, name, routeTemplate, typeof(IHttpRouteConstraint).FullName);
	}
}
