using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000714 RID: 1812
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public abstract class SPPersistedObjectCollection<T> : IEnumerable<T>, IEnumerable where T : SPPersistedObject
	{
		// Token: 0x17001355 RID: 4949
		// (get) Token: 0x06004688 RID: 18056 RVA: 0x0022E2A4 File Offset: 0x0022C4A4
		protected internal SPPersistedObject Parent
		{
			get
			{
				return this.m_Parent;
			}
		}

		// Token: 0x17001356 RID: 4950
		// (get) Token: 0x06004689 RID: 18057 RVA: 0x0022E2AC File Offset: 0x0022C4AC
		internal Comparison<T> Comparison
		{
			get
			{
				return this.m_comparison;
			}
		}

		// Token: 0x17001357 RID: 4951
		// (get) Token: 0x0600468A RID: 18058 RVA: 0x0022E2B4 File Offset: 0x0022C4B4
		private SPConfigurationDatabase ConfigurationDatabase
		{
			get
			{
				return this.m_persistedStoreProvider.ConfigurationDatabase;
			}
		}

		// Token: 0x17001358 RID: 4952
		// (get) Token: 0x0600468B RID: 18059 RVA: 0x0022E2C4 File Offset: 0x0022C4C4
		internal ICollection<Guid> BackingList
		{
			get
			{
				return this.m_persistedStoreProvider.GetBackingList<T>(this);
			}
		}

		// Token: 0x17001359 RID: 4953
		// (get) Token: 0x0600468C RID: 18060 RVA: 0x0022E2DF File Offset: 0x0022C4DF
		public int Count
		{
			get
			{
				return this.BackingList.Count;
			}
		}

		// Token: 0x0600468D RID: 18061 RVA: 0x0022E2EC File Offset: 0x0022C4EC
		public U GetValue<U>(string name) where U : SPPersistedObject
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			return (U)((object)this.m_persistedStoreProvider.GetObject(name, this.Parent.Id, typeof(U)));
		}

		// Token: 0x0600468E RID: 18062 RVA: 0x0022E322 File Offset: 0x0022C522
		public U GetValue<U>() where U : SPPersistedObject
		{
			return this.GetValue<U>(SPConstants.DefaultLocalObjectName);
		}

		// Token: 0x0600468F RID: 18063 RVA: 0x0022E330 File Offset: 0x0022C530
		public U GetValue<U>(Guid id) where U : SPPersistedObject
		{
			if (id == Guid.Empty)
			{
				throw new ArgumentNullException("id");
			}
			return (U)((object)this.m_persistedStoreProvider.GetObject(id));
		}

		// Token: 0x1700135A RID: 4954
		public T this[Guid objId]
		{
			get
			{
				return (T)((object)this.m_persistedStoreProvider.GetObject(objId));
			}
		}

		// Token: 0x06004691 RID: 18065 RVA: 0x0022E388 File Offset: 0x0022C588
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
			return this.m_persistedStoreProvider.GetObject(name, this.Parent.Id, type);
		}

		// Token: 0x1700135B RID: 4955
		public virtual T this[string name]
		{
			get
			{
				return this.GetValue<T>(name);
			}
		}

		// Token: 0x06004693 RID: 18067 RVA: 0x0022E3CD File Offset: 0x0022C5CD
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public IEnumerator<T> GetEnumerator()
		{
			return new SPPersistedObjectCollection<T>.Enumerator<T>(this);
		}

		// Token: 0x06004694 RID: 18068 RVA: 0x0022E3D5 File Offset: 0x0022C5D5
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return new SPPersistedObjectCollection<T>.Enumerator<T>(this);
		}

		// Token: 0x06004695 RID: 18069 RVA: 0x0022E544 File Offset: 0x0022C744
		private IEnumerator<T> GetEnumeratorImpl()
		{
			foreach (Guid id in this.BackingList)
			{
				T obj = this[id];
				if (!(obj == null))
				{
					yield return obj;
				}
			}
			yield break;
		}

		// Token: 0x1700135C RID: 4956
		// (get) Token: 0x06004696 RID: 18070 RVA: 0x0022E560 File Offset: 0x0022C760
		public bool IsEmpty
		{
			get
			{
				return this.BackingList.Count == 0;
			}
		}

		// Token: 0x1700135D RID: 4957
		// (get) Token: 0x06004697 RID: 18071 RVA: 0x0022E570 File Offset: 0x0022C770
		internal virtual SPPersistedObjectCollectionType CollectionType
		{
			get
			{
				return SPPersistedObjectCollectionType.Children;
			}
		}

		// Token: 0x06004698 RID: 18072 RVA: 0x0022E573 File Offset: 0x0022C773
		protected SPPersistedObjectCollection(SPPersistedObject parent)
		{
			if (parent == null)
			{
				throw new ArgumentNullException("parent");
			}
			this.Initialize(parent);
		}

		// Token: 0x06004699 RID: 18073 RVA: 0x0022E596 File Offset: 0x0022C796
		protected SPPersistedObjectCollection(SPPersistedObject parent, Comparison<T> comparison)
			: this(parent)
		{
			this.m_comparison = comparison;
		}

		// Token: 0x0600469A RID: 18074 RVA: 0x0022E5A6 File Offset: 0x0022C7A6
		internal void Initialize(SPPersistedObject parent)
		{
			this.m_Parent = parent;
			this.m_persistedStoreProvider = parent.PersistedStoreProvider;
		}

		// Token: 0x0600469B RID: 18075
		internal abstract SqlDataReader InitializeFromDatabase();

		// Token: 0x04002CA6 RID: 11430
		private SPPersistedObject m_Parent;

		// Token: 0x04002CA7 RID: 11431
		private ISPPersistedStoreProvider m_persistedStoreProvider;

		// Token: 0x04002CA8 RID: 11432
		private Comparison<T> m_comparison;

		// Token: 0x02000715 RID: 1813
		private class Enumerator<C> : IEnumerator<C>, IDisposable, IEnumerator where C : SPPersistedObject
		{
			// Token: 0x0600469C RID: 18076 RVA: 0x0022E5BB File Offset: 0x0022C7BB
			public Enumerator(SPPersistedObjectCollection<C> collection)
			{
				this.m_Collection = collection;
				this.Reset();
			}

			// Token: 0x1700135E RID: 4958
			// (get) Token: 0x0600469D RID: 18077 RVA: 0x0022E5D0 File Offset: 0x0022C7D0
			C IEnumerator<C>.Current
			{
				get
				{
					return this.m_Enumerator.Current;
				}
			}

			// Token: 0x1700135F RID: 4959
			// (get) Token: 0x0600469E RID: 18078 RVA: 0x0022E5DD File Offset: 0x0022C7DD
			public object Current
			{
				get
				{
					return this.m_Enumerator.Current;
				}
			}

			// Token: 0x0600469F RID: 18079 RVA: 0x0022E5EF File Offset: 0x0022C7EF
			public void Dispose()
			{
				this.m_Enumerator.Dispose();
			}

			// Token: 0x060046A0 RID: 18080 RVA: 0x0022E5FC File Offset: 0x0022C7FC
			public bool MoveNext()
			{
				return this.m_Enumerator.MoveNext();
			}

			// Token: 0x060046A1 RID: 18081 RVA: 0x0022E609 File Offset: 0x0022C809
			public void Reset()
			{
				this.m_Enumerator = this.m_Collection.GetEnumeratorImpl();
			}

			// Token: 0x04002CA9 RID: 11433
			private IEnumerator<C> m_Enumerator;

			// Token: 0x04002CAA RID: 11434
			private SPPersistedObjectCollection<C> m_Collection;
		}
	}
}
