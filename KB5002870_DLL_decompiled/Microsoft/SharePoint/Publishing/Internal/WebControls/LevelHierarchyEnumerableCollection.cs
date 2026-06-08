using System.Collections;
using System.Security.Permissions;
using System.Web.UI;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public sealed class LevelHierarchyEnumerableCollection : ArrayList, IHierarchicalEnumerable, IEnumerable
{
	public new IHierarchyData this[int index]
	{
		get
		{
			return (IHierarchyData)base[index];
		}
		set
		{
			base[index] = value;
		}
	}

	public IHierarchyData GetHierarchyData(object enumeratedItem)
	{
		return enumeratedItem as IHierarchyData;
	}

	public int Add(IHierarchyData value)
	{
		return base.Add(value);
	}

	public void Insert(int index, IHierarchyData value)
	{
		base.Insert(index, value);
	}

	public void CopyTo(IHierarchyData[] array)
	{
		base.CopyTo(array);
	}

	public void CopyTo(IHierarchyData[] array, int arrayIndex)
	{
		base.CopyTo(array, arrayIndex);
	}

	public void CopyTo(int index, IHierarchyData[] array, int arrayIndex, int count)
	{
		base.CopyTo(index, array, arrayIndex, count);
	}

	public int IndexOf(IHierarchyData value, int startIndex)
	{
		return base.IndexOf(value, startIndex);
	}

	public int IndexOf(IHierarchyData value)
	{
		return base.IndexOf(value);
	}

	public int IndexOf(IHierarchyData value, int startIndex, int count)
	{
		return base.IndexOf(value, startIndex, count);
	}

	public bool Contains(IHierarchyData item)
	{
		return base.Contains(item);
	}

	public void Remove(IHierarchyData item)
	{
		base.Remove(item);
	}
}
