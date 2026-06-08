using System;
using System.Collections.ObjectModel;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Taxonomy.Generic;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class PropertyCollection<T> : GenericCollection<T> where T : class
{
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

	internal PropertyCollection()
	{
	}

	internal PropertyCollection(Collection<T> collection)
		: base(collection)
	{
	}

	internal abstract string GetStringIndex(T collectionMember);
}
