using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Collections;

internal class EntityReferenceCollection : MarshalByRefObject, IEntityReferenceCollection, IReadOnlyCollection<IEntityReference>, IEnumerable<IEntityReference>, IEnumerable
{
	private IList<IEntityReference> list;

	public IEntityReference this[string @namespace, string name]
	{
		get
		{
			IEntityReference val = TryGetReference(@namespace, name);
			if (val == null)
			{
				throw new ArgumentOutOfRangeException();
			}
			return val;
		}
	}

	public int Count => list.Count;

	public IEntityReference this[int index]
	{
		get
		{
			return list[index];
		}
		set
		{
			list[index] = value;
		}
	}

	public EntityReferenceCollection()
	{
		list = new List<IEntityReference>();
	}

	public EntityReferenceCollection(int size)
	{
		list = new List<IEntityReference>(size);
	}

	public EntityReferenceCollection(ICollection<IEntityReference> items)
	{
		list = new List<IEntityReference>(items.Count);
		foreach (IEntityReference item in items)
		{
			Add(item);
		}
	}

	public EntityReferenceCollection(IReadOnlyCollection<IEntityReference> items)
	{
		list = new List<IEntityReference>(items.Count);
		foreach (IEntityReference item in (IEnumerable<IEntityReference>)items)
		{
			Add(item);
		}
	}

	internal void Add(IEntityReference value)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		if (Contains(value))
		{
			throw new DuplicateMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DuplicateEntityInReferences"), new object[2] { value.Namespace, value.Name }));
		}
		list.Add(value);
	}

	private IEntityReference TryGetReference(string @namespace, string name)
	{
		if (@namespace == null)
		{
			throw new ArgumentNullException("@namespace");
		}
		if (name == null)
		{
			throw new ArgumentNullException("name");
		}
		foreach (IEntityReference item in list)
		{
			if (item.Namespace == @namespace && item.Name == name)
			{
				return item;
			}
		}
		return null;
	}

	public bool Contains(IEntityReference item)
	{
		return TryGetReference(item.Namespace, item.Name) != null;
	}

	public void CopyTo(IEntityReference[] array, int arrayIndex)
	{
		list.CopyTo(array, arrayIndex);
	}

	public IEnumerator<IEntityReference> GetEnumerator()
	{
		return list.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
