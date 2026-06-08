using System;

namespace Microsoft.OData.UriParser;

public class TypeFacetsPromotionRules
{
	public virtual int? GetPromotedPrecision(int? left, int? right)
	{
		if (left.HasValue)
		{
			if (right.HasValue)
			{
				return Math.Max(left.Value, right.Value);
			}
			return left;
		}
		return right;
	}

	public virtual int? GetPromotedScale(int? left, int? right)
	{
		if (left.HasValue)
		{
			if (right.HasValue)
			{
				return Math.Max(left.Value, right.Value);
			}
			return left;
		}
		return right;
	}
}
