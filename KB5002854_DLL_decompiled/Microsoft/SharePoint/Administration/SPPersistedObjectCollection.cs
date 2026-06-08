using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class SPPersistedObjectCollection<T> : IEnumerable<T>, IEnumerable where T : SPPersistedObject
{
	private class Enumerator<C> : IEnumerator<C>, IDisposable, IEnumerator where C : SPPersistedObject
	{
		private IEnumerator<C> m_Enumerator;

		private SPPersistedObjectCollection<C> m_Collection;

		C IEnumerator<C>.Current => m_Enumerator.Current;

		public object Current => m_Enumerator.Current;

		public Enumerator(SPPersistedObjectCollection<C> collection)
		{
			m_Collection = collection;
			Reset();
		}

		public void Dispose()
		{
			m_Enumerator.Dispose();
		}

		public bool MoveNext()
		{
			return m_Enumerator.MoveNext();
		}

		public void Reset()
		{
			m_Enumerator = m_Collection.GetEnumeratorImpl();
		}
	}

	private SPPersistedObject m_Parent;

	private ISPPersistedStoreProvider m_persistedStoreProvider;

	private Comparison<T> m_comparison;

	protected internal SPPersistedObject Parent => m_Parent;

	internal Comparison<T> Comparison => m_comparison;

	private SPConfigurationDatabase ConfigurationDatabase => m_persistedStoreProvider.ConfigurationDatabase;

	internal ICollection<Guid> BackingList => m_persistedStoreProvider.GetBackingList(this);

	public int Count => BackingList.Count;

	public T this[Guid objId] => (T)m_persistedStoreProvider.GetObject(objId);

	public virtual T this[string name] => GetValue<T>(name);

	public bool IsEmpty => BackingList.Count == 0;

	internal virtual SPPersistedObjectCollectionType CollectionType => SPPersistedObjectCollectionType.Children;

	public U GetValue<U>(string name) where U : SPPersistedObject
	{
		if (name == null)
		{
			throw new ArgumentNullException("name");
		}
		return (U)m_persistedStoreProvider.GetObject(name, Parent.Id, typeof(U));
	}

	public U GetValue<U>() where U : SPPersistedObject
	{
		return GetValue<U>(SPConstants.DefaultLocalObjectName);
	}

	public U GetValue<U>(Guid id) where U : SPPersistedObject
	{
		if (id == Guid.Empty)
		{
			throw new ArgumentNullException("id");
		}
		return (U)m_persistedStoreProvider.GetObject(id);
	}

	internal SPPersistedObject GetValue(Type type, string name)
	{
		if (null == type)
		{
			throw new ArgumentNullException("type");
		}
		if (name == null)
		{
			throw new ArgumentNullException("name");
		}
		return m_persistedStoreProvider.GetObject(name, Parent.Id, type);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public IEnumerator<T> GetEnumerator()
	{
		return new Enumerator<T>(this);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	IEnumerator IEnumerable.GetEnumerator()
	{
		return new Enumerator<T>(this);
	}

	private IEnumerator<T> GetEnumeratorImpl()
	{
		foreach (Guid id in BackingList)
		{
			T obj = this[id];
			if (!(obj == null))
			{
				yield return obj;
			}
		}
	}

	protected SPPersistedObjectCollection(SPPersistedObject parent)
	{
		if (parent == null)
		{
			throw new ArgumentNullException("parent");
		}
		Initialize(parent);
	}

	protected SPPersistedObjectCollection(SPPersistedObject parent, Comparison<T> comparison)
		: this(parent)
	{
		m_comparison = comparison;
	}

	internal void Initialize(SPPersistedObject parent)
	{
		m_Parent = parent;
		m_persistedStoreProvider = parent.PersistedStoreProvider;
	}

	internal abstract SqlDataReader InitializeFromDatabase();
}
