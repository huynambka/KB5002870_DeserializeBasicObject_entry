using System;
using System.Collections.ObjectModel;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Taxonomy.Generic;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class TaxonomyItemCollection<T> : IndexedCollection<T> where T : TaxonomyItem
{
	private TaxonomyItemComparer<T> comparer;

	private TaxonomyItemComparer<T> Comparer
	{
		get
		{
			if (comparer == null)
			{
				comparer = new TaxonomyItemComparer<T>();
			}
			return comparer;
		}
	}

	internal TaxonomyItemCollection()
	{
		throw new InvalidOperationException();
	}

	internal TaxonomyItemCollection(Collection<T> collection)
		: this(collection, shouldSort: true)
	{
	}

	internal TaxonomyItemCollection(Collection<T> collection, bool shouldSort)
		: base(collection)
	{
		if (shouldSort)
		{
			base.InternalCollection.Sort(Comparer);
		}
	}

	internal override void Insert(T item)
	{
		MarkAsModified();
		int i;
		for (i = 0; i < base.InternalCollection.Count && Comparer.Compare(item, base.InternalCollection[i]) > 0; i = checked(i + 1))
		{
		}
		base.InternalCollection.Insert(i, item);
	}
}
