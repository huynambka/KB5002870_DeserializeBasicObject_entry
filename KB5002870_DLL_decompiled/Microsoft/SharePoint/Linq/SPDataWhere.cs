using System.Collections.Generic;
using System.Linq;

namespace Microsoft.SharePoint.Linq;

internal abstract class SPDataWhere
{
	public virtual SPDataWhere Negate()
	{
		return null;
	}

	public static SPDataWhere And(SPDataWhere left, SPDataWhere right)
	{
		if (left != null)
		{
			if (right != null)
			{
				return new SPDataLogicalJoin(SPDataLogicalOp.And, left, right);
			}
			return left;
		}
		return right;
	}

	public static SPDataWhere Or(SPDataWhere left, SPDataWhere right)
	{
		if (left != null)
		{
			if (right != null)
			{
				return new SPDataLogicalJoin(SPDataLogicalOp.Or, left, right);
			}
			return left;
		}
		return right;
	}

	public static SPDataWhere In<T>(FieldRef field, IEnumerable<T> values)
	{
		return values.Aggregate(null, delegate(SPDataWhere where, T value)
		{
			SPDataComparison right = new SPDataComparison(SPDataCompOp.Eq, field, value);
			return Or(where, right);
		});
	}
}
