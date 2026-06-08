using System.Collections.Generic;

namespace Cobalt;

public class ReferenceEqualityComparer : EqualityComparer<object>
{
	public static ReferenceEqualityComparer Instance = new ReferenceEqualityComparer();

	public override bool Equals(object x, object y)
	{
		return object.ReferenceEquals(x, y);
	}

	public override int GetHashCode(object obj)
	{
		return obj?.GetHashCode() ?? 1;
	}
}
