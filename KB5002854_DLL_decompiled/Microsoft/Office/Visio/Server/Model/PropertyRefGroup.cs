using System.Collections.Generic;

namespace Microsoft.Office.Visio.Server.Model;

internal struct PropertyRefGroup
{
	private sealed class Comparer : IComparer<PropertyRefGroup>
	{
		public int Compare(PropertyRefGroup x, PropertyRefGroup y)
		{
			return x.CompareTo(y);
		}
	}

	public static readonly IComparer<PropertyRefGroup> DefaultComparer = new Comparer();

	private TreeRef treeRef;

	private List<PositionTreePath> treePaths;

	public TreeRef TreeRef => treeRef;

	public int TreePathCount => treePaths.Count;

	public PropertyRefGroup(PropertyRef propertyRef)
	{
		treeRef = propertyRef.TreeRef;
		treePaths = new List<PositionTreePath>();
		treePaths.Add(propertyRef.TreePath);
	}

	private PropertyRefGroup(TreeRef treeRef)
	{
		this.treeRef = treeRef;
		treePaths = null;
	}

	private PropertyRefGroup(PropertyRefGroup source)
	{
		treeRef = source.treeRef;
		treePaths = new List<PositionTreePath>(source.treePaths);
	}

	public PositionTreePath GetTreePath(int index)
	{
		return treePaths[index];
	}

	public bool Contains(PropertyRef propertyRef)
	{
		PositionTreePath treePath = propertyRef.TreePath;
		int num = treePaths.BinarySearch(treePath, PositionTreePath.DefaultComparer);
		return num >= 0;
	}

	public bool Insert(PropertyRef propertyRef)
	{
		PositionTreePath treePath = propertyRef.TreePath;
		int num = treePaths.BinarySearch(treePath, PositionTreePath.DefaultComparer);
		if (num < 0)
		{
			treePaths.Insert(~num, treePath);
			return true;
		}
		return false;
	}

	public bool Remove(PropertyRef propertyRef)
	{
		PositionTreePath treePath = propertyRef.TreePath;
		int num = treePaths.BinarySearch(treePath, PositionTreePath.DefaultComparer);
		if (num < 0)
		{
			treePaths.RemoveAt(~num);
			return true;
		}
		return false;
	}

	public void UpdateTreeRef(TreeRef treeRefToUpdate)
	{
		treeRef = treeRefToUpdate;
	}

	public PropertyRefGroup Clone()
	{
		return new PropertyRefGroup(this);
	}

	public int CompareTo(PropertyRefGroup other)
	{
		return treeRef.CompareTo(other.treeRef);
	}

	internal static PropertyRefGroup CreateSearchTarget(TreeRef treeRef)
	{
		return new PropertyRefGroup(treeRef);
	}
}
