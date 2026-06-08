using System.Collections.Generic;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class MultiFieldKeyComparer : IEqualityComparer<MultiFieldKey>
{
	public bool Equals(MultiFieldKey key1, MultiFieldKey key2)
	{
		if (key1.Length != key2.Length)
		{
			return false;
		}
		int length = key1.Length;
		for (int i = 0; i < length; i++)
		{
			if (key1[i] != key2[i])
			{
				return false;
			}
		}
		return true;
	}

	public int GetHashCode(MultiFieldKey key)
	{
		return key.GetHashCode();
	}
}
