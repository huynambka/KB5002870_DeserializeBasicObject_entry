using System.Collections.Generic;
using System.Threading;

namespace Microsoft.OData;

internal sealed class ReferenceEqualityComparer<T> : IEqualityComparer<T> where T : class
{
	private static ReferenceEqualityComparer<T> instance;

	internal static ReferenceEqualityComparer<T> Instance
	{
		get
		{
			if (instance == null)
			{
				ReferenceEqualityComparer<T> value = new ReferenceEqualityComparer<T>();
				Interlocked.CompareExchange(ref instance, value, null);
			}
			return instance;
		}
	}

	private ReferenceEqualityComparer()
	{
	}

	public bool Equals(T x, T y)
	{
		return object.ReferenceEquals(x, y);
	}

	public int GetHashCode(T obj)
	{
		return obj?.GetHashCode() ?? 0;
	}
}
