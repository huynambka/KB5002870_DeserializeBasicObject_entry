using System;
using System.Collections;
using System.Web;
using System.Web.UI;

namespace Microsoft.SharePoint.Publishing.Navigation;

internal sealed class LazySiteMapNodeCollection : SiteMapNodeCollection
{
	private Func<SiteMapNode[]> populateCollectionDelegate;

	private bool populatingCollection;

	public override int Count
	{
		get
		{
			ValidateBeforeRead();
			return base.Count;
		}
	}

	public override SiteMapNode this[int index]
	{
		get
		{
			ValidateBeforeRead();
			return base[index];
		}
		set
		{
			ValidateBeforeWrite();
			base[index] = value;
		}
	}

	public override bool IsFixedSize => false;

	public override bool IsReadOnly => true;

	public LazySiteMapNodeCollection(Func<SiteMapNode[]> populateCollectionDelegate)
	{
		this.populateCollectionDelegate = populateCollectionDelegate;
	}

	private void ValidateBeforeWrite()
	{
		if (!populatingCollection)
		{
			throw new NotSupportedException();
		}
	}

	private void ValidateBeforeRead()
	{
		if (populateCollectionDelegate == null || populatingCollection)
		{
			return;
		}
		try
		{
			populatingCollection = true;
			AddRange(populateCollectionDelegate());
		}
		finally
		{
			populatingCollection = false;
			populateCollectionDelegate = null;
		}
	}

	public override int Add(SiteMapNode value)
	{
		ValidateBeforeWrite();
		return base.Add(value);
	}

	public override void AddRange(SiteMapNode[] value)
	{
		ValidateBeforeWrite();
		base.AddRange(value);
	}

	public override void AddRange(SiteMapNodeCollection value)
	{
		ValidateBeforeWrite();
		base.AddRange(value);
	}

	public override void Clear()
	{
		ValidateBeforeWrite();
		base.Clear();
	}

	public override bool Contains(SiteMapNode value)
	{
		ValidateBeforeRead();
		return base.Contains(value);
	}

	public override void CopyTo(SiteMapNode[] array, int index)
	{
		ValidateBeforeRead();
		base.CopyTo(array, index);
	}

	public override IEnumerator GetEnumerator()
	{
		ValidateBeforeRead();
		return base.GetEnumerator();
	}

	public override IHierarchyData GetHierarchyData(object enumeratedItem)
	{
		ValidateBeforeRead();
		return base.GetHierarchyData(enumeratedItem);
	}

	public override int IndexOf(SiteMapNode value)
	{
		ValidateBeforeRead();
		return base.IndexOf(value);
	}

	public override void Insert(int index, SiteMapNode value)
	{
		ValidateBeforeWrite();
		base.Insert(index, value);
	}

	public override void Remove(SiteMapNode value)
	{
		ValidateBeforeWrite();
		base.Remove(value);
	}

	public override void RemoveAt(int index)
	{
		ValidateBeforeWrite();
		base.RemoveAt(index);
	}
}
