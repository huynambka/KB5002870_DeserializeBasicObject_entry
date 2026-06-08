using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace System.Web.Http.Routing;

internal sealed class HttpParsedRoute
{
	public List<PathSegment> PathSegments { get; private set; }

	public HttpParsedRoute(List<PathSegment> pathSegments)
	{
		PathSegments = pathSegments;
	}

	public BoundRouteTemplate Bind(IDictionary<string, object> currentValues, IDictionary<string, object> values, HttpRouteValueDictionary defaultValues, HttpRouteValueDictionary constraints)
	{
		if (currentValues == null)
		{
			currentValues = new HttpRouteValueDictionary();
		}
		if (values == null)
		{
			values = new HttpRouteValueDictionary();
		}
		if (defaultValues == null)
		{
			defaultValues = new HttpRouteValueDictionary();
		}
		HttpRouteValueDictionary acceptedValues = new HttpRouteValueDictionary();
		HashSet<string> unusedNewValues = new HashSet<string>(values.Keys, StringComparer.OrdinalIgnoreCase);
		ForEachParameter(PathSegments, delegate(PathParameterSubsegment pathParameterSubsegment2)
		{
			string parameterName = pathParameterSubsegment2.ParameterName;
			object value5;
			bool flag5 = values.TryGetValue(parameterName, out value5);
			if (flag5)
			{
				unusedNewValues.Remove(parameterName);
			}
			object value6;
			bool flag6 = currentValues.TryGetValue(parameterName, out value6);
			if (flag5 && flag6 && !RoutePartsEqual(value6, value5))
			{
				return false;
			}
			if (flag5)
			{
				if (IsRoutePartNonEmpty(value5))
				{
					acceptedValues.Add(parameterName, value5);
				}
			}
			else if (flag6)
			{
				acceptedValues.Add(parameterName, value6);
			}
			return true;
		});
		foreach (KeyValuePair<string, object> value7 in values)
		{
			if (IsRoutePartNonEmpty(value7.Value) && !acceptedValues.ContainsKey(value7.Key))
			{
				acceptedValues.Add(value7.Key, value7.Value);
			}
		}
		foreach (KeyValuePair<string, object> currentValue in currentValues)
		{
			string key = currentValue.Key;
			if (!acceptedValues.ContainsKey(key))
			{
				PathParameterSubsegment parameterSubsegment = GetParameterSubsegment(PathSegments, key);
				if (parameterSubsegment == null)
				{
					acceptedValues.Add(key, currentValue.Value);
				}
			}
		}
		object defaultValue;
		ForEachParameter(PathSegments, delegate(PathParameterSubsegment pathParameterSubsegment2)
		{
			if (!acceptedValues.ContainsKey(pathParameterSubsegment2.ParameterName) && !IsParameterRequired(pathParameterSubsegment2, defaultValues, out defaultValue))
			{
				acceptedValues.Add(pathParameterSubsegment2.ParameterName, defaultValue);
			}
			return true;
		});
		if (!ForEachParameter(PathSegments, (PathParameterSubsegment pathParameterSubsegment2) => (!IsParameterRequired(pathParameterSubsegment2, defaultValues, out defaultValue) || acceptedValues.ContainsKey(pathParameterSubsegment2.ParameterName)) ? true : false))
		{
			return null;
		}
		HttpRouteValueDictionary otherDefaultValues = new HttpRouteValueDictionary(defaultValues);
		ForEachParameter(PathSegments, delegate(PathParameterSubsegment pathParameterSubsegment2)
		{
			otherDefaultValues.Remove(pathParameterSubsegment2.ParameterName);
			return true;
		});
		foreach (KeyValuePair<string, object> item in otherDefaultValues)
		{
			if (values.TryGetValue(item.Key, out var value))
			{
				unusedNewValues.Remove(item.Key);
				if (!RoutePartsEqual(value, item.Value))
				{
					return null;
				}
			}
		}
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2 = new StringBuilder();
		bool flag = false;
		bool flag2 = false;
		for (int num = 0; num < PathSegments.Count; num++)
		{
			PathSegment pathSegment = PathSegments[num];
			if (pathSegment is PathSeparatorSegment)
			{
				if (flag && stringBuilder2.Length > 0)
				{
					if (flag2)
					{
						return null;
					}
					stringBuilder.Append(stringBuilder2.ToString());
					stringBuilder2.Length = 0;
				}
				flag = false;
				if (stringBuilder2.Length > 0 && stringBuilder2[stringBuilder2.Length - 1] == '/')
				{
					if (flag2)
					{
						return null;
					}
					stringBuilder.Append(stringBuilder2.ToString(0, stringBuilder2.Length - 1));
					stringBuilder2.Length = 0;
					flag2 = true;
				}
				else
				{
					stringBuilder2.Append("/");
				}
			}
			else
			{
				if (!(pathSegment is PathContentSegment pathContentSegment))
				{
					continue;
				}
				bool flag3 = false;
				for (int num2 = 0; num2 < pathContentSegment.Subsegments.Count; num2++)
				{
					PathSubsegment pathSubsegment = pathContentSegment.Subsegments[num2];
					if (pathSubsegment is PathLiteralSubsegment pathLiteralSubsegment)
					{
						flag = true;
						stringBuilder2.Append(pathLiteralSubsegment.Literal);
					}
					else
					{
						if (!(pathSubsegment is PathParameterSubsegment pathParameterSubsegment))
						{
							continue;
						}
						if (flag && stringBuilder2.Length > 0)
						{
							if (flag2)
							{
								return null;
							}
							stringBuilder.Append(stringBuilder2.ToString());
							stringBuilder2.Length = 0;
							flag3 = true;
						}
						flag = false;
						if (acceptedValues.TryGetValue(pathParameterSubsegment.ParameterName, out var value2))
						{
							unusedNewValues.Remove(pathParameterSubsegment.ParameterName);
						}
						defaultValues.TryGetValue(pathParameterSubsegment.ParameterName, out var value3);
						if (RoutePartsEqual(value2, value3))
						{
							stringBuilder2.Append(Convert.ToString(value2, CultureInfo.InvariantCulture));
							continue;
						}
						if (flag2)
						{
							return null;
						}
						if (stringBuilder2.Length > 0)
						{
							stringBuilder.Append(stringBuilder2.ToString());
							stringBuilder2.Length = 0;
						}
						stringBuilder.Append(Convert.ToString(value2, CultureInfo.InvariantCulture));
						flag3 = true;
					}
				}
				if (flag3 && stringBuilder2.Length > 0)
				{
					if (flag2)
					{
						return null;
					}
					stringBuilder.Append(stringBuilder2.ToString());
					stringBuilder2.Length = 0;
				}
			}
		}
		if (flag && stringBuilder2.Length > 0)
		{
			if (flag2)
			{
				return null;
			}
			stringBuilder.Append(stringBuilder2.ToString());
		}
		if (constraints != null)
		{
			foreach (KeyValuePair<string, object> constraint in constraints)
			{
				unusedNewValues.Remove(constraint.Key);
			}
		}
		StringBuilder stringBuilder3 = new StringBuilder();
		stringBuilder3.Append(UriEncode(stringBuilder.ToString()));
		stringBuilder = stringBuilder3;
		if (unusedNewValues.Count > 0)
		{
			bool flag4 = true;
			foreach (string item2 in unusedNewValues)
			{
				if (acceptedValues.TryGetValue(item2, out var value4))
				{
					stringBuilder.Append(flag4 ? '?' : '&');
					flag4 = false;
					stringBuilder.Append(Uri.EscapeDataString(item2));
					stringBuilder.Append('=');
					stringBuilder.Append(Uri.EscapeDataString(Convert.ToString(value4, CultureInfo.InvariantCulture)));
				}
			}
		}
		BoundRouteTemplate boundRouteTemplate = new BoundRouteTemplate();
		boundRouteTemplate.BoundTemplate = stringBuilder.ToString();
		boundRouteTemplate.Values = acceptedValues;
		return boundRouteTemplate;
	}

	private static string EscapeReservedCharacters(Match m)
	{
		return Uri.HexEscape(m.Value[0]);
	}

	private static bool ForEachParameter(List<PathSegment> pathSegments, Func<PathParameterSubsegment, bool> action)
	{
		for (int i = 0; i < pathSegments.Count; i++)
		{
			PathSegment pathSegment = pathSegments[i];
			if (pathSegment is PathSeparatorSegment || !(pathSegment is PathContentSegment pathContentSegment))
			{
				continue;
			}
			for (int j = 0; j < pathContentSegment.Subsegments.Count; j++)
			{
				PathSubsegment pathSubsegment = pathContentSegment.Subsegments[j];
				PathLiteralSubsegment pathLiteralSubsegment = pathSubsegment as PathLiteralSubsegment;
				if (pathLiteralSubsegment == null && pathSubsegment is PathParameterSubsegment arg && !action(arg))
				{
					return false;
				}
			}
		}
		return true;
	}

	private static PathParameterSubsegment GetParameterSubsegment(List<PathSegment> pathSegments, string parameterName)
	{
		PathParameterSubsegment foundParameterSubsegment = null;
		ForEachParameter(pathSegments, delegate(PathParameterSubsegment parameterSubsegment)
		{
			if (string.Equals(parameterName, parameterSubsegment.ParameterName, StringComparison.OrdinalIgnoreCase))
			{
				foundParameterSubsegment = parameterSubsegment;
				return false;
			}
			return true;
		});
		return foundParameterSubsegment;
	}

	private static bool IsParameterRequired(PathParameterSubsegment parameterSubsegment, HttpRouteValueDictionary defaultValues, out object defaultValue)
	{
		if (parameterSubsegment.IsCatchAll)
		{
			defaultValue = null;
			return false;
		}
		return !defaultValues.TryGetValue(parameterSubsegment.ParameterName, out defaultValue);
	}

	private static bool IsRoutePartNonEmpty(object routePart)
	{
		if (routePart is string text)
		{
			return text.Length > 0;
		}
		return routePart != null;
	}

	public HttpRouteValueDictionary Match(RoutingContext context, HttpRouteValueDictionary defaultValues)
	{
		List<string> pathSegments = context.PathSegments;
		if (defaultValues == null)
		{
			defaultValues = new HttpRouteValueDictionary();
		}
		HttpRouteValueDictionary httpRouteValueDictionary = new HttpRouteValueDictionary();
		bool flag = false;
		bool flag2 = false;
		for (int i = 0; i < PathSegments.Count; i++)
		{
			PathSegment pathSegment = PathSegments[i];
			if (pathSegments.Count <= i)
			{
				flag = true;
			}
			string text = (flag ? null : pathSegments[i]);
			if (pathSegment is PathSeparatorSegment)
			{
				if (!flag && !string.Equals(text, "/", StringComparison.Ordinal))
				{
					return null;
				}
			}
			else if (pathSegment is PathContentSegment pathContentSegment)
			{
				if (pathContentSegment.IsCatchAll)
				{
					MatchCatchAll(pathContentSegment, pathSegments.Skip(i), defaultValues, httpRouteValueDictionary);
					flag2 = true;
				}
				else if (!MatchContentPathSegment(pathContentSegment, text, defaultValues, httpRouteValueDictionary))
				{
					return null;
				}
			}
		}
		if (!flag2 && PathSegments.Count < pathSegments.Count)
		{
			for (int j = PathSegments.Count; j < pathSegments.Count; j++)
			{
				if (!RouteParser.IsSeparator(pathSegments[j]))
				{
					return null;
				}
			}
		}
		if (defaultValues != null)
		{
			foreach (KeyValuePair<string, object> defaultValue in defaultValues)
			{
				if (!httpRouteValueDictionary.ContainsKey(defaultValue.Key))
				{
					httpRouteValueDictionary.Add(defaultValue.Key, defaultValue.Value);
				}
			}
		}
		return httpRouteValueDictionary;
	}

	private static void MatchCatchAll(PathContentSegment contentPathSegment, IEnumerable<string> remainingRequestSegments, HttpRouteValueDictionary defaultValues, HttpRouteValueDictionary matchedValues)
	{
		string text = string.Join(string.Empty, remainingRequestSegments.ToArray());
		PathParameterSubsegment pathParameterSubsegment = contentPathSegment.Subsegments[0] as PathParameterSubsegment;
		object value;
		if (text.Length > 0)
		{
			value = text;
		}
		else
		{
			defaultValues.TryGetValue(pathParameterSubsegment.ParameterName, out value);
		}
		matchedValues.Add(pathParameterSubsegment.ParameterName, value);
	}

	private static bool MatchContentPathSegment(PathContentSegment routeSegment, string requestPathSegment, HttpRouteValueDictionary defaultValues, HttpRouteValueDictionary matchedValues)
	{
		if (string.IsNullOrEmpty(requestPathSegment))
		{
			if (routeSegment.Subsegments.Count > 1)
			{
				return false;
			}
			if (!(routeSegment.Subsegments[0] is PathParameterSubsegment pathParameterSubsegment))
			{
				return false;
			}
			if (defaultValues.TryGetValue(pathParameterSubsegment.ParameterName, out var value))
			{
				matchedValues.Add(pathParameterSubsegment.ParameterName, value);
				return true;
			}
			return false;
		}
		if (routeSegment.Subsegments.Count == 1)
		{
			return MatchSingleContentPathSegment(routeSegment.Subsegments[0], requestPathSegment, matchedValues);
		}
		int num = requestPathSegment.Length;
		int num2 = routeSegment.Subsegments.Count - 1;
		PathParameterSubsegment pathParameterSubsegment2 = null;
		PathLiteralSubsegment pathLiteralSubsegment = null;
		while (num2 >= 0)
		{
			int num3 = num;
			PathParameterSubsegment pathParameterSubsegment3 = routeSegment.Subsegments[num2] as PathParameterSubsegment;
			if (pathParameterSubsegment3 != null)
			{
				pathParameterSubsegment2 = pathParameterSubsegment3;
			}
			else if (routeSegment.Subsegments[num2] is PathLiteralSubsegment pathLiteralSubsegment2)
			{
				pathLiteralSubsegment = pathLiteralSubsegment2;
				int num4 = num - 1;
				if (pathParameterSubsegment2 != null)
				{
					num4--;
				}
				if (num4 < 0)
				{
					return false;
				}
				int num5 = requestPathSegment.LastIndexOf(pathLiteralSubsegment2.Literal, num4, StringComparison.OrdinalIgnoreCase);
				if (num5 == -1)
				{
					return false;
				}
				if (num2 == routeSegment.Subsegments.Count - 1 && num5 + pathLiteralSubsegment2.Literal.Length != requestPathSegment.Length)
				{
					return false;
				}
				num3 = num5;
			}
			if (pathParameterSubsegment2 != null && ((pathLiteralSubsegment != null && pathParameterSubsegment3 == null) || num2 == 0))
			{
				int num6;
				int length;
				if (pathLiteralSubsegment == null)
				{
					num6 = ((num2 != 0) ? num3 : 0);
					length = num;
				}
				else if (num2 == 0 && pathParameterSubsegment3 != null)
				{
					num6 = 0;
					length = num;
				}
				else
				{
					num6 = num3 + pathLiteralSubsegment.Literal.Length;
					length = num - num6;
				}
				string value2 = requestPathSegment.Substring(num6, length);
				if (string.IsNullOrEmpty(value2))
				{
					return false;
				}
				matchedValues.Add(pathParameterSubsegment2.ParameterName, value2);
				pathParameterSubsegment2 = null;
				pathLiteralSubsegment = null;
			}
			num = num3;
			num2--;
		}
		if (num != 0)
		{
			return routeSegment.Subsegments[0] is PathParameterSubsegment;
		}
		return true;
	}

	private static bool MatchSingleContentPathSegment(PathSubsegment pathSubsegment, string requestPathSegment, HttpRouteValueDictionary matchedValues)
	{
		if (!(pathSubsegment is PathParameterSubsegment pathParameterSubsegment))
		{
			PathLiteralSubsegment pathLiteralSubsegment = pathSubsegment as PathLiteralSubsegment;
			return pathLiteralSubsegment.Literal.Equals(requestPathSegment, StringComparison.OrdinalIgnoreCase);
		}
		matchedValues.Add(pathParameterSubsegment.ParameterName, requestPathSegment);
		return true;
	}

	private static bool RoutePartsEqual(object a, object b)
	{
		string text = a as string;
		string text2 = b as string;
		if (text != null && text2 != null)
		{
			return string.Equals(text, text2, StringComparison.OrdinalIgnoreCase);
		}
		if (a != null && b != null)
		{
			return a.Equals(b);
		}
		return a == b;
	}

	private static string UriEncode(string str)
	{
		string input = Uri.EscapeUriString(str);
		return Regex.Replace(input, "([#?])", EscapeReservedCharacters);
	}
}
