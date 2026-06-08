using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace System.Web.Http.Validation;

internal class ReferenceEqualityComparer : IEqualityComparer<object>
{
	private static readonly ReferenceEqualityComparer _instance = new ReferenceEqualityComparer();

	public static ReferenceEqualityComparer Instance => _instance;

	public new bool Equals(object x, object y)
	{
		return object.ReferenceEquals(x, y);
	}

	public int GetHashCode(object obj)
	{
		return RuntimeHelpers.GetHashCode(obj);
	}
}
