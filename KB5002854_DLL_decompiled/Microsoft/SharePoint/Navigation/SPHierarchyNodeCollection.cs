using System;
using System.Collections;
using System.Web.UI;

namespace Microsoft.SharePoint.Navigation;

internal class SPHierarchyNodeCollection : ArrayList, IHierarchicalEnumerable, IEnumerable
{
	public new SPHierarchyNode this[int index]
	{
		get
		{
			return (SPHierarchyNode)((IList)this)[index];
		}
		set
		{
			((IList)this)[index] = value;
		}
	}

	public void CopyTo(SPHierarchyNode[] array, int index)
	{
		((ICollection)this).CopyTo((Array)array, index);
	}

	public int Add(SPHierarchyNode node)
	{
		return ((IList)this).Add((object)node);
	}

	public bool Contains(SPHierarchyNode value)
	{
		return ((IList)this).Contains((object)value);
	}

	public void Insert(int index, SPHierarchyNode value)
	{
		((IList)this).Insert(index, (object)value);
	}

	public void Remove(SPHierarchyNode value)
	{
		((IList)this).Remove((object)value);
	}

	public int IndexOf(SPHierarchyNode value)
	{
		return ((IList)this).IndexOf((object)value);
	}

	public IHierarchyData GetHierarchyData(object enumeratedItem)
	{
		return enumeratedItem as IHierarchyData;
	}
}
