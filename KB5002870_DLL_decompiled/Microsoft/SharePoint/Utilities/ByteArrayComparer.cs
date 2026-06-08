using System;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.SharePoint.Utilities;

public class ByteArrayComparer : IEqualityComparer<byte[]>
{
	private static ByteArrayComparer _comparer;

	public static ByteArrayComparer Comparer
	{
		get
		{
			if (_comparer == null)
			{
				_comparer = new ByteArrayComparer();
			}
			return _comparer;
		}
	}

	public bool Equals(byte[] left, byte[] right)
	{
		if (left == null || right == null)
		{
			return left == right;
		}
		return left.SequenceEqual(right);
	}

	public int GetHashCode(byte[] key)
	{
		if (key == null)
		{
			throw new ArgumentNullException("key");
		}
		return key.Sum((byte b) => b);
	}
}
