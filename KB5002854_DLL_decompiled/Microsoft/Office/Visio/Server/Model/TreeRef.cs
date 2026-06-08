using System.Collections.Generic;

namespace Microsoft.Office.Visio.Server.Model;

internal struct TreeRef
{
	private sealed class Comparer : IComparer<TreeRef>
	{
		public int Compare(TreeRef x, TreeRef y)
		{
			return x.CompareTo(y);
		}
	}

	public static readonly TreeRef Empty = default(TreeRef);

	public static readonly IComparer<TreeRef> DefaultComparer = new Comparer();

	private readonly int typeCode;

	private readonly long id1;

	private readonly long id2;

	public int TypeCode => typeCode;

	public long ID1 => id1;

	public long ID2 => id2;

	public bool IsEmpty => typeCode == 0;

	public TreeRef(int typeCode, long id1 = long.MinValue, long id2 = long.MinValue)
	{
		this.typeCode = typeCode;
		this.id1 = id1;
		this.id2 = id2;
	}

	public bool Equals(TreeRef handle)
	{
		if (typeCode == handle.typeCode && id1 == handle.id1)
		{
			return id2 == handle.id2;
		}
		return false;
	}

	public int CompareTo(TreeRef other)
	{
		checked
		{
			long num = typeCode - other.typeCode;
			if (num != 0)
			{
				return (int)num;
			}
			if (id1 < other.id1)
			{
				return -1;
			}
			if (id1 > other.id1)
			{
				return 1;
			}
			if (id2 < other.id2)
			{
				return -1;
			}
			if (id2 > other.id2)
			{
				return 1;
			}
			return 0;
		}
	}

	public override int GetHashCode()
	{
		return checked((typeCode << 16) ^ (int)ID1 ^ (int)ID2);
	}
}
