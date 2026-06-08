using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Query;

[ClientCallableType(Name = "SortCollection", ServerTypeId = "{F5A89F94-DB5D-4abe-B9EC-DC6B306DF93E}", CollectionChildItemType = typeof(Sort))]
[DataContract(Namespace = "http://www.microsoft.com/sharepoint/search/KnownTypes/2008/08")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class SortCollection : IEnumerable, ICloneable
{
	[DataMember]
	private List<Sort> m_elements;

	private static readonly int maxSortElements = 10;

	public int Count => m_elements.Count;

	public Sort this[int index] => m_elements[index];

	public SortCollection()
	{
		m_elements = new List<Sort>();
	}

	internal bool Exists(string strProperty)
	{
		List<Sort>.Enumerator enumerator = m_elements.GetEnumerator();
		while (enumerator.MoveNext())
		{
			if (string.Compare(enumerator.Current.Property, strProperty) == 0)
			{
				return true;
			}
		}
		return false;
	}

	public IEnumerator GetEnumerator()
	{
		return m_elements.GetEnumerator();
	}

	[ClientCallableMethod(RequiredRight = ResourceRight.None)]
	public void Add(string strProperty, SortDirection direction)
	{
		if (m_elements.Count >= maxSortElements)
		{
			throw new NotSupportedException();
		}
		if (Exists(strProperty))
		{
			throw new ArgumentException();
		}
		Sort sort = new Sort();
		sort.strProperty = strProperty;
		sort.direction = direction;
		m_elements.Add(sort);
	}

	[ClientCallableMethod(RequiredRight = ResourceRight.None)]
	public void Clear()
	{
		m_elements.Clear();
	}

	public object Clone()
	{
		SortCollection sortCollection = new SortCollection();
		IEnumerator enumerator = GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				Sort sort = (Sort)enumerator.Current;
				sortCollection.Add(sort.Property, sort.Direction);
			}
			return sortCollection;
		}
		finally
		{
			IDisposable disposable = enumerator as IDisposable;
			if (disposable != null)
			{
				disposable.Dispose();
			}
		}
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		IEnumerator enumerator = GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				Sort sort = (Sort)enumerator.Current;
				stringBuilder.AppendFormat("{0}:{1} ", sort.Property, sort.Direction.ToString());
			}
		}
		finally
		{
			IDisposable disposable = enumerator as IDisposable;
			if (disposable != null)
			{
				disposable.Dispose();
			}
		}
		return stringBuilder.ToString();
	}

	public void CopyTo(Sort[] array, int index)
	{
		m_elements.CopyTo(array, index);
	}
}
