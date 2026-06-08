using System;

namespace Microsoft.Ceres.Evaluation.Operators.Expressions;

internal class NullableBooleanHelper
{
	public static bool? And(bool? lhs, bool? rhs)
	{
		if (lhs.HasValue && !lhs.Value)
		{
			return false;
		}
		if (rhs.HasValue && !rhs.Value)
		{
			return false;
		}
		if (rhs.HasValue && lhs.HasValue)
		{
			return true;
		}
		return null;
	}

	public static bool? Or(bool? lhs, bool? rhs)
	{
		if (!lhs.HasValue)
		{
			if (!rhs.HasValue || !rhs.Value)
			{
				return null;
			}
			return true;
		}
		if (!lhs.Value)
		{
			if (!rhs.HasValue)
			{
				return null;
			}
			return rhs.Value;
		}
		return true;
	}

	public static bool? Not(bool? val)
	{
		if (!val.HasValue)
		{
			return null;
		}
		return !val.Value;
	}

	public static bool? LT(int? x, int? y)
	{
		if (!x.HasValue || !y.HasValue)
		{
			return null;
		}
		return x.Value < y.Value;
	}

	public static bool? LT(long? x, long? y)
	{
		if (!x.HasValue || !y.HasValue)
		{
			return null;
		}
		return x.Value < y.Value;
	}

	public static bool? LT(float? x, float? y)
	{
		if (!x.HasValue || !y.HasValue)
		{
			return null;
		}
		return x.Value < y.Value;
	}

	public static bool? LT(double? x, double? y)
	{
		if (!x.HasValue || !y.HasValue)
		{
			return null;
		}
		return x.Value < y.Value;
	}

	public static bool? LT(decimal? x, decimal? y)
	{
		if (!x.HasValue || !y.HasValue)
		{
			return null;
		}
		return x.Value < y.Value;
	}

	public static bool? LT(IComparable x, IComparable y)
	{
		if (x == null || y == null)
		{
			return null;
		}
		return x.CompareTo(y) < 0;
	}

	public static bool? GT(int? x, int? y)
	{
		if (!x.HasValue || !y.HasValue)
		{
			return null;
		}
		return x.Value > y.Value;
	}

	public static bool? GT(long? x, long? y)
	{
		if (!x.HasValue || !y.HasValue)
		{
			return null;
		}
		return x.Value > y.Value;
	}

	public static bool? GT(float? x, float? y)
	{
		if (!x.HasValue || !y.HasValue)
		{
			return null;
		}
		return x.Value > y.Value;
	}

	public static bool? GT(double? x, double? y)
	{
		if (!x.HasValue || !y.HasValue)
		{
			return null;
		}
		return x.Value > y.Value;
	}

	public static bool? GT(decimal? x, decimal? y)
	{
		if (!x.HasValue || !y.HasValue)
		{
			return null;
		}
		return x.Value > y.Value;
	}

	public static bool? GT(IComparable x, IComparable y)
	{
		if (x == null || y == null)
		{
			return null;
		}
		return x.CompareTo(y) > 0;
	}

	public static bool? GTE(int? x, int? y)
	{
		if (!x.HasValue || !y.HasValue)
		{
			return null;
		}
		return x.Value >= y.Value;
	}

	public static bool? GTE(long? x, long? y)
	{
		if (!x.HasValue || !y.HasValue)
		{
			return null;
		}
		return x.Value > y.Value;
	}

	public static bool? GTE(float? x, float? y)
	{
		if (!x.HasValue || !y.HasValue)
		{
			return null;
		}
		return x.Value >= y.Value;
	}

	public static bool? GTE(double? x, double? y)
	{
		if (!x.HasValue || !y.HasValue)
		{
			return null;
		}
		return x.Value >= y.Value;
	}

	public static bool? GTE(decimal? x, decimal? y)
	{
		if (!x.HasValue || !y.HasValue)
		{
			return null;
		}
		return x.Value >= y.Value;
	}

	public static bool? GTE(IComparable x, IComparable y)
	{
		if (x == null || y == null)
		{
			return null;
		}
		return x.CompareTo(y) >= 0;
	}

	public static bool? LTE(int? x, int? y)
	{
		if (!x.HasValue || !y.HasValue)
		{
			return null;
		}
		return x.Value <= y.Value;
	}

	public static bool? LTE(long? x, long? y)
	{
		if (!x.HasValue || !y.HasValue)
		{
			return null;
		}
		return x.Value <= y.Value;
	}

	public static bool? LTE(float? x, float? y)
	{
		if (!x.HasValue || !y.HasValue)
		{
			return null;
		}
		return x.Value <= y.Value;
	}

	public static bool? LTE(double? x, double? y)
	{
		if (!x.HasValue || !y.HasValue)
		{
			return null;
		}
		return x.Value <= y.Value;
	}

	public static bool? LTE(decimal? x, decimal? y)
	{
		if (!x.HasValue || !y.HasValue)
		{
			return null;
		}
		return x.Value <= y.Value;
	}

	public static bool? LTE(IComparable x, IComparable y)
	{
		if (x == null || y == null)
		{
			return null;
		}
		return x.CompareTo(y) <= 0;
	}

	public static bool? EQ(int? x, int? y)
	{
		if (!x.HasValue || !y.HasValue)
		{
			return null;
		}
		return x.Value == y.Value;
	}

	public static bool? EQ(long? x, long? y)
	{
		if (!x.HasValue || !y.HasValue)
		{
			return null;
		}
		return x.Value == y.Value;
	}

	public static bool? EQ(float? x, float? y)
	{
		if (!x.HasValue || !y.HasValue)
		{
			return null;
		}
		return x.Value == y.Value;
	}

	public static bool? EQ(double? x, double? y)
	{
		if (!x.HasValue || !y.HasValue)
		{
			return null;
		}
		return x.Value == y.Value;
	}

	public static bool? EQ(decimal? x, decimal? y)
	{
		if (!x.HasValue || !y.HasValue)
		{
			return null;
		}
		return x.Value == y.Value;
	}

	public static bool? EQ(IComparable x, IComparable y)
	{
		if (x == null || y == null)
		{
			return null;
		}
		return x.CompareTo(y) == 0;
	}

	public static bool? EQ(Guid? x, Guid? y)
	{
		if (!x.HasValue || !y.HasValue)
		{
			return null;
		}
		return x.Value == y.Value;
	}

	public static bool? NEQ(int? x, int? y)
	{
		if (!x.HasValue || !y.HasValue)
		{
			return null;
		}
		return x.Value != y.Value;
	}

	public static bool? NEQ(long? x, long? y)
	{
		if (!x.HasValue || !y.HasValue)
		{
			return null;
		}
		return x.Value != y.Value;
	}

	public static bool? NEQ(float? x, float? y)
	{
		if (!x.HasValue || !y.HasValue)
		{
			return null;
		}
		return x.Value != y.Value;
	}

	public static bool? NEQ(double? x, double? y)
	{
		if (!x.HasValue || !y.HasValue)
		{
			return null;
		}
		return x.Value != y.Value;
	}

	public static bool? NEQ(decimal? x, decimal? y)
	{
		if (!x.HasValue || !y.HasValue)
		{
			return null;
		}
		return x.Value != y.Value;
	}

	public static bool? NEQ(IComparable x, IComparable y)
	{
		if (x == null || y == null)
		{
			return null;
		}
		return x.CompareTo(y) != 0;
	}

	public static bool? NEQ(Guid? x, Guid? y)
	{
		if (!x.HasValue || !y.HasValue)
		{
			return null;
		}
		return x.Value != y.Value;
	}
}
