using System.Collections.Generic;

namespace Microsoft.Office.Visio.Server.Model;

internal struct PropertyRef
{
	private sealed class Comparer : IComparer<PropertyRef>
	{
		public int Compare(PropertyRef x, PropertyRef y)
		{
			return x.CompareTo(y);
		}
	}

	public static readonly PropertyRef Empty = default(PropertyRef);

	public static readonly IComparer<PropertyRef> DefaultComparer = new Comparer();

	private readonly TreeRef treeRef;

	private readonly PositionTreePath treePath;

	public TreeRef TreeRef => treeRef;

	public PositionTreePath TreePath => treePath;

	public PropertyRef(TreeRef treeRef, PositionTreePath treePath)
	{
		this.treeRef = treeRef;
		this.treePath = treePath;
	}

	public int CompareTo(PropertyRef other)
	{
		int num = treeRef.CompareTo(other.treeRef);
		if (num != 0)
		{
			return num;
		}
		return treePath.CompareTo(other.treePath);
	}

	public override bool Equals(object obj)
	{
		if (obj != null && obj.GetType() == typeof(PropertyRef))
		{
			return CompareTo((PropertyRef)obj) == 0;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return treeRef.GetHashCode() ^ treePath.GetHashCode();
	}
}
