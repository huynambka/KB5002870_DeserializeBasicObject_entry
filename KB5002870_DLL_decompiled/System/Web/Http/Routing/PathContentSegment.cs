using System.Collections.Generic;

namespace System.Web.Http.Routing;

internal sealed class PathContentSegment : PathSegment
{
	public bool IsCatchAll
	{
		get
		{
			int count = Subsegments.Count;
			for (int i = 0; i < count; i++)
			{
				PathSubsegment pathSubsegment = Subsegments[i];
				if (pathSubsegment is PathParameterSubsegment { IsCatchAll: not false })
				{
					return true;
				}
			}
			return false;
		}
	}

	public List<PathSubsegment> Subsegments { get; private set; }

	public PathContentSegment(List<PathSubsegment> subsegments)
	{
		Subsegments = subsegments;
	}
}
