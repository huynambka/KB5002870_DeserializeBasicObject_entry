using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Web.Http.Properties;
using System.Web.Http.Routing.Constraints;

namespace System.Web.Http.Routing;

internal class InlineRouteTemplateParser
{
	private const string ParameterNameRegex = "(?<parameterName>.+?)";

	private const string ConstraintRegex = "(:(?<constraint>.*?(\\(.*?\\))?))*";

	private const string DefaultValueRegex = "(?<defaultValue>\\?|(=.*?))?";

	private static readonly Regex _parameterRegex = new Regex("{(?<parameterName>.+?)(:(?<constraint>.*?(\\(.*?\\))?))*(?<defaultValue>\\?|(=.*?))?}", RegexOptions.Compiled);

	public static string ParseRouteTemplate(string routeTemplate, IDictionary<string, object> defaults, IDictionary<string, object> constraints, IInlineConstraintResolver constraintResolver)
	{
		MatchCollection matchCollection = _parameterRegex.Matches(routeTemplate);
		foreach (Match item in matchCollection)
		{
			string text = item.Groups["parameterName"].Value;
			if (text.StartsWith("*", StringComparison.OrdinalIgnoreCase))
			{
				text = text.Substring(1);
			}
			Group defaultValueGroup = item.Groups["defaultValue"];
			object defaultValue = GetDefaultValue(defaultValueGroup);
			if (defaultValue != null)
			{
				defaults.Add(text, defaultValue);
			}
			Group constraintGroup = item.Groups["constraint"];
			bool isOptional = defaultValue == RouteParameter.Optional;
			IHttpRouteConstraint inlineConstraint = GetInlineConstraint(constraintGroup, isOptional, constraintResolver);
			if (inlineConstraint != null)
			{
				constraints.Add(text, inlineConstraint);
			}
		}
		return _parameterRegex.Replace(routeTemplate, "{${parameterName}}");
	}

	private static object GetDefaultValue(Group defaultValueGroup)
	{
		if (defaultValueGroup.Success)
		{
			string value = defaultValueGroup.Value;
			if (value == "?")
			{
				return RouteParameter.Optional;
			}
			return value.Substring(1);
		}
		return null;
	}

	private static IHttpRouteConstraint GetInlineConstraint(Group constraintGroup, bool isOptional, IInlineConstraintResolver constraintResolver)
	{
		List<IHttpRouteConstraint> list = new List<IHttpRouteConstraint>();
		foreach (Capture capture in constraintGroup.Captures)
		{
			string value = capture.Value;
			IHttpRouteConstraint httpRouteConstraint = constraintResolver.ResolveConstraint(value);
			if (httpRouteConstraint == null)
			{
				throw Error.InvalidOperation(SRResources.HttpRouteBuilder_CouldNotResolveConstraint, constraintResolver.GetType().Name, value);
			}
			list.Add(httpRouteConstraint);
		}
		if (list.Count > 0)
		{
			IHttpRouteConstraint httpRouteConstraint2 = ((list.Count == 1) ? list[0] : new CompoundRouteConstraint(list));
			if (isOptional)
			{
				httpRouteConstraint2 = new OptionalRouteConstraint(httpRouteConstraint2);
			}
			return httpRouteConstraint2;
		}
		return null;
	}
}
