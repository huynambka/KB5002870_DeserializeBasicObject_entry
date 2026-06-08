using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Taxonomy.Generic;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class IndexedCollection<T> : GenericCollection<T> where T : class
{
	internal Dictionary<Guid, T> guidIndexDictionary;

	public T this[Guid index]
	{
		get
		{
			T item = GetItem(index);
			if (item == null)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			return item;
		}
	}

	public T this[string index]
	{
		get
		{
			T val = null;
			foreach (T item in base.InternalCollection)
			{
				if (string.Compare(GetStringIndex(item), index, StringComparison.OrdinalIgnoreCase) == 0)
				{
					val = item;
					break;
				}
			}
			if (val != null)
			{
				return val;
			}
			throw new ArgumentOutOfRangeException("index");
		}
	}

	internal IndexedCollection()
	{
		throw new InvalidOperationException();
	}

	internal IndexedCollection(Collection<T> collection)
		: base(collection)
	{
	}

	internal T GetItem(Guid index)
	{
		if (guidIndexDictionary == null)
		{
			PopulateGuidIndexDictionary();
		}
		T result = null;
		if (guidIndexDictionary.ContainsKey(index))
		{
			return guidIndexDictionary[index];
		}
		return result;
	}

	internal virtual void PopulateGuidIndexDictionary()
	{
		guidIndexDictionary = new Dictionary<Guid, T>();
		foreach (T item in base.InternalCollection)
		{
			Guid guidIndex = GetGuidIndex(item);
			if (!guidIndexDictionary.ContainsKey(guidIndex))
			{
				guidIndexDictionary.Add(guidIndex, item);
			}
		}
	}

	internal abstract Guid GetGuidIndex(T collectionMember);

	internal abstract string GetStringIndex(T collectionMember);
}
