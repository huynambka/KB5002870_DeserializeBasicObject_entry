using System.Collections.Generic;
using System.Linq;

namespace System.Web.Http.Routing;

internal static class RoutePrecedence
{
	internal static int ComputeDigit(PathContentSegment segment, IDictionary<string, object> constraints)
	{
		if (segment.Subsegments.Count > 1)
		{
			return 2;
		}
		PathSubsegment pathSubsegment = segment.Subsegments[0];
		if (pathSubsegment is PathLiteralSubsegment)
		{
			return 1;
		}
		PathParameterSubsegment pathParameterSubsegment = pathSubsegment as PathParameterSubsegment;
		int num = (pathParameterSubsegment.IsCatchAll ? 5 : 3);
		if (constraints != null && constraints.ContainsKey(pathParameterSubsegment.ParameterName))
		{
			num--;
		}
		return num;
	}

	public static decimal Compute(HttpParsedRoute parsedRoute, IDictionary<string, object> constraints)
	{
		IList<PathContentSegment> list = parsedRoute.PathSegments.OfType<PathContentSegment>().ToArray();
		decimal result = 0m;
		uint num = 1u;
		for (int i = 0; i < list.Count; i++)
		{
			PathContentSegment segment = list[i];
			int num2 = ComputeDigit(segment, constraints);
			result += decimal.Divide(num2, num);
			num *= 10;
		}
		return result;
	}
}
