using System.Collections.Generic;
using System.Linq;
using System.Web.Http.Properties;

namespace System.Web.Http.Routing;

internal static class RouteParser
{
	private static string GetLiteral(string segmentLiteral)
	{
		string text = segmentLiteral.Replace("{{", string.Empty).Replace("}}", string.Empty);
		if (text.Contains("{") || text.Contains("}"))
		{
			return null;
		}
		return segmentLiteral.Replace("{{", "{").Replace("}}", "}");
	}

	private static int IndexOfFirstOpenParameter(string segment, int startIndex)
	{
		while (true)
		{
			startIndex = segment.IndexOf('{', startIndex);
			if (startIndex == -1)
			{
				return -1;
			}
			if (startIndex + 1 == segment.Length || (startIndex + 1 < segment.Length && segment[startIndex + 1] != '{'))
			{
				break;
			}
			startIndex += 2;
		}
		return startIndex;
	}

	internal static bool IsSeparator(string s)
	{
		return string.Equals(s, "/", StringComparison.Ordinal);
	}

	private static bool IsValidParameterName(string parameterName)
	{
		if (parameterName.Length == 0)
		{
			return false;
		}
		foreach (char c in parameterName)
		{
			if (c == '/' || c == '{' || c == '}')
			{
				return false;
			}
		}
		return true;
	}

	internal static bool IsInvalidRouteTemplate(string routeTemplate)
	{
		if (!routeTemplate.StartsWith("~", StringComparison.Ordinal) && !routeTemplate.StartsWith("/", StringComparison.Ordinal))
		{
			return routeTemplate.IndexOf('?') != -1;
		}
		return true;
	}

	public static HttpParsedRoute Parse(string routeTemplate)
	{
		if (routeTemplate == null)
		{
			routeTemplate = string.Empty;
		}
		if (IsInvalidRouteTemplate(routeTemplate))
		{
			throw Error.Argument("routeTemplate", SRResources.Route_InvalidRouteTemplate);
		}
		List<string> list = SplitUriToPathSegmentStrings(routeTemplate);
		Exception ex = ValidateUriParts(list);
		if (ex != null)
		{
			throw ex;
		}
		List<PathSegment> pathSegments = SplitUriToPathSegments(list);
		return new HttpParsedRoute(pathSegments);
	}

	private static List<PathSubsegment> ParseUriSegment(string segment, out Exception exception)
	{
		int num = 0;
		List<PathSubsegment> list = new List<PathSubsegment>();
		while (num < segment.Length)
		{
			int num2 = IndexOfFirstOpenParameter(segment, num);
			if (num2 == -1)
			{
				string literal = GetLiteral(segment.Substring(num));
				if (literal == null)
				{
					exception = Error.Argument("routeTemplate", SRResources.Route_MismatchedParameter, segment);
					return null;
				}
				if (literal.Length > 0)
				{
					list.Add(new PathLiteralSubsegment(literal));
				}
				break;
			}
			int num3 = segment.IndexOf('}', num2 + 1);
			if (num3 == -1)
			{
				exception = Error.Argument("routeTemplate", SRResources.Route_MismatchedParameter, segment);
				return null;
			}
			string literal2 = GetLiteral(segment.Substring(num, num2 - num));
			if (literal2 == null)
			{
				exception = Error.Argument("routeTemplate", SRResources.Route_MismatchedParameter, segment);
				return null;
			}
			if (literal2.Length > 0)
			{
				list.Add(new PathLiteralSubsegment(literal2));
			}
			string parameterName = segment.Substring(num2 + 1, num3 - num2 - 1);
			list.Add(new PathParameterSubsegment(parameterName));
			num = num3 + 1;
		}
		exception = null;
		return list;
	}

	private static List<PathSegment> SplitUriToPathSegments(List<string> uriParts)
	{
		List<PathSegment> list = new List<PathSegment>();
		foreach (string uriPart in uriParts)
		{
			if (IsSeparator(uriPart))
			{
				list.Add(new PathSeparatorSegment());
				continue;
			}
			Exception exception;
			List<PathSubsegment> subsegments = ParseUriSegment(uriPart, out exception);
			list.Add(new PathContentSegment(subsegments));
		}
		return list;
	}

	internal static List<string> SplitUriToPathSegmentStrings(string uri)
	{
		List<string> list = new List<string>();
		if (string.IsNullOrEmpty(uri))
		{
			return list;
		}
		int num = 0;
		while (num < uri.Length)
		{
			int num2 = uri.IndexOf('/', num);
			if (num2 == -1)
			{
				string text = uri.Substring(num);
				if (text.Length > 0)
				{
					list.Add(text);
				}
				break;
			}
			string text2 = uri.Substring(num, num2 - num);
			if (text2.Length > 0)
			{
				list.Add(text2);
			}
			list.Add("/");
			num = num2 + 1;
		}
		return list;
	}

	private static Exception ValidateUriParts(List<string> pathSegments)
	{
		HashSet<string> usedParameterNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		bool? flag = null;
		bool flag2 = false;
		foreach (string pathSegment in pathSegments)
		{
			if (flag2)
			{
				return Error.Argument("routeTemplate", SRResources.Route_CatchAllMustBeLast, "routeTemplate");
			}
			bool flag3;
			if (!flag.HasValue)
			{
				flag = IsSeparator(pathSegment);
				flag3 = flag.Value;
			}
			else
			{
				flag3 = IsSeparator(pathSegment);
				if (flag3 && flag.Value)
				{
					return Error.Argument("routeTemplate", SRResources.Route_CannotHaveConsecutiveSeparators);
				}
				flag = flag3;
			}
			if (!flag3)
			{
				Exception exception;
				List<PathSubsegment> list = ParseUriSegment(pathSegment, out exception);
				if (exception != null)
				{
					return exception;
				}
				exception = ValidateUriSegment(list, usedParameterNames);
				if (exception != null)
				{
					return exception;
				}
				flag2 = list.Any((PathSubsegment seg) => seg is PathParameterSubsegment && ((PathParameterSubsegment)seg).IsCatchAll);
			}
		}
		return null;
	}

	private static Exception ValidateUriSegment(List<PathSubsegment> pathSubsegments, HashSet<string> usedParameterNames)
	{
		bool flag = false;
		Type type = null;
		foreach (PathSubsegment pathSubsegment in pathSubsegments)
		{
			if (type != null && type == pathSubsegment.GetType())
			{
				return Error.Argument("routeTemplate", SRResources.Route_CannotHaveConsecutiveParameters);
			}
			type = pathSubsegment.GetType();
			PathLiteralSubsegment pathLiteralSubsegment = pathSubsegment as PathLiteralSubsegment;
			if (pathLiteralSubsegment == null && pathSubsegment is PathParameterSubsegment { ParameterName: var parameterName } pathParameterSubsegment)
			{
				if (pathParameterSubsegment.IsCatchAll)
				{
					flag = true;
				}
				if (!IsValidParameterName(parameterName))
				{
					return Error.Argument("routeTemplate", SRResources.Route_InvalidParameterName, parameterName);
				}
				if (usedParameterNames.Contains(parameterName))
				{
					return Error.Argument("routeTemplate", SRResources.Route_RepeatedParameter, parameterName);
				}
				usedParameterNames.Add(parameterName);
			}
		}
		if (flag && pathSubsegments.Count != 1)
		{
			return Error.Argument("routeTemplate", SRResources.Route_CannotHaveCatchAllInMultiSegment);
		}
		return null;
	}
}
