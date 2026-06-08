using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02000A65 RID: 2661
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal class SPDictionary<T, K> : IDictionary<T, K>, ICollection<KeyValuePair<T, K>>, IEnumerable<KeyValuePair<T, K>>, IDictionary, ICollection, IEnumerable
	{
		// Token: 0x06007130 RID: 28976 RVA: 0x00348EB5 File Offset: 0x003470B5
		public SPDictionary(IEqualityComparer<T> comp)
		{
			this.m_dict = new Dictionary<T, K>(comp);
		}

		// Token: 0x06007131 RID: 28977 RVA: 0x00348EC9 File Offset: 0x003470C9
		public virtual void Validate(T changedKey, K changedVal)
		{
		}

		// Token: 0x06007132 RID: 28978 RVA: 0x00348ECB File Offset: 0x003470CB
		public void Add(T key, K value)
		{
			this.Validate(key, value);
			this.m_dict.Add(key, value);
		}

		// Token: 0x06007133 RID: 28979 RVA: 0x00348EE2 File Offset: 0x003470E2
		public bool ContainsKey(T key)
		{
			return this.m_dict.ContainsKey(key);
		}

		// Token: 0x1700207C RID: 8316
		// (get) Token: 0x06007134 RID: 28980 RVA: 0x00348EF0 File Offset: 0x003470F0
		public ICollection<T> Keys
		{
			get
			{
				return this.m_dict.Keys;
			}
		}

		// Token: 0x06007135 RID: 28981 RVA: 0x00348EFD File Offset: 0x003470FD
		public bool Remove(T key)
		{
			if (this.m_dict.ContainsKey(key))
			{
				this.Validate(key, this.m_dict[key]);
			}
			return this.m_dict.Remove(key);
		}

		// Token: 0x06007136 RID: 28982 RVA: 0x00348F2C File Offset: 0x0034712C
		public bool TryGetValue(T key, out K value)
		{
			return this.m_dict.TryGetValue(key, out value);
		}

		// Token: 0x1700207D RID: 8317
		// (get) Token: 0x06007137 RID: 28983 RVA: 0x00348F3B File Offset: 0x0034713B
		public ICollection<K> Values
		{
			get
			{
				return this.m_dict.Values;
			}
		}

		// Token: 0x1700207E RID: 8318
		public K this[T key]
		{
			get
			{
				return this.m_dict[key];
			}
			set
			{
				this.Validate(key, value);
				this.m_dict[key] = value;
			}
		}

		// Token: 0x0600713A RID: 28986 RVA: 0x00348F6D File Offset: 0x0034716D
		public void Add(KeyValuePair<T, K> item)
		{
			this.Validate(item.Key, item.Value);
			this.m_dict.Add(item);
		}

		// Token: 0x0600713B RID: 28987 RVA: 0x00348F8F File Offset: 0x0034718F
		public void Clear()
		{
			this.m_dict.Clear();
		}

		// Token: 0x0600713C RID: 28988 RVA: 0x00348F9C File Offset: 0x0034719C
		public bool Contains(KeyValuePair<T, K> item)
		{
			return this.m_dict.Contains(item);
		}

		// Token: 0x0600713D RID: 28989 RVA: 0x00348FAA File Offset: 0x003471AA
		public void CopyTo(KeyValuePair<T, K>[] array, int arrayIndex)
		{
			this.m_dict.CopyTo(array, arrayIndex);
		}

		// Token: 0x1700207F RID: 8319
		// (get) Token: 0x0600713E RID: 28990 RVA: 0x00348FB9 File Offset: 0x003471B9
		public int Count
		{
			get
			{
				return this.m_dict.Count;
			}
		}

		// Token: 0x17002080 RID: 8320
		// (get) Token: 0x0600713F RID: 28991 RVA: 0x00348FC6 File Offset: 0x003471C6
		public bool IsReadOnly
		{
			get
			{
				return this.m_dict.IsReadOnly;
			}
		}

		// Token: 0x06007140 RID: 28992 RVA: 0x00348FD3 File Offset: 0x003471D3
		public bool Remove(KeyValuePair<T, K> item)
		{
			this.Validate(item.Key, item.Value);
			return this.m_dict.Remove(item);
		}

		// Token: 0x06007141 RID: 28993 RVA: 0x00348FF5 File Offset: 0x003471F5
		public IEnumerator<KeyValuePair<T, K>> GetEnumerator()
		{
			return this.m_dict.GetEnumerator();
		}

		// Token: 0x06007142 RID: 28994 RVA: 0x00349002 File Offset: 0x00347202
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.m_dict.GetEnumerator();
		}

		// Token: 0x06007143 RID: 28995 RVA: 0x0034900F File Offset: 0x0034720F
		public void Add(object key, object value)
		{
			this.Validate((T)((object)key), (K)((object)value));
			(this.m_dict as IDictionary).Add(key, value);
		}

		// Token: 0x06007144 RID: 28996 RVA: 0x00349035 File Offset: 0x00347235
		public bool Contains(object key)
		{
			return (this.m_dict as IDictionary).Contains(key);
		}

		// Token: 0x06007145 RID: 28997 RVA: 0x00349048 File Offset: 0x00347248
		IDictionaryEnumerator IDictionary.GetEnumerator()
		{
			return (this.m_dict as IDictionary).GetEnumerator();
		}

		// Token: 0x17002081 RID: 8321
		// (get) Token: 0x06007146 RID: 28998 RVA: 0x0034905A File Offset: 0x0034725A
		public bool IsFixedSize
		{
			get
			{
				return (this.m_dict as IDictionary).IsFixedSize;
			}
		}

		// Token: 0x17002082 RID: 8322
		// (get) Token: 0x06007147 RID: 28999 RVA: 0x0034906C File Offset: 0x0034726C
		ICollection IDictionary.Keys
		{
			get
			{
				return (this.m_dict as IDictionary).Keys;
			}
		}

		// Token: 0x06007148 RID: 29000 RVA: 0x00349080 File Offset: 0x00347280
		public void Remove(object key)
		{
			if (this.m_dict.ContainsKey((T)((object)key)))
			{
				this.Validate((T)((object)key), this.m_dict[(T)((object)key)]);
			}
			(this.m_dict as IDictionary).Remove(key);
		}

		// Token: 0x17002083 RID: 8323
		// (get) Token: 0x06007149 RID: 29001 RVA: 0x003490CE File Offset: 0x003472CE
		ICollection IDictionary.Values
		{
			get
			{
				return (this.m_dict as IDictionary).Values;
			}
		}

		// Token: 0x17002084 RID: 8324
		public object this[object key]
		{
			get
			{
				return (this.m_dict as IDictionary)[key];
			}
			set
			{
				this.Validate((T)((object)key), (K)((object)value));
				(this.m_dict as IDictionary)[key] = value;
			}
		}

		// Token: 0x0600714C RID: 29004 RVA: 0x00349119 File Offset: 0x00347319
		public void CopyTo(Array array, int index)
		{
			(this.m_dict as IDictionary).CopyTo(array, index);
		}

		// Token: 0x17002085 RID: 8325
		// (get) Token: 0x0600714D RID: 29005 RVA: 0x0034912D File Offset: 0x0034732D
		public bool IsSynchronized
		{
			get
			{
				return (this.m_dict as IDictionary).IsSynchronized;
			}
		}

		// Token: 0x17002086 RID: 8326
		// (get) Token: 0x0600714E RID: 29006 RVA: 0x0034913F File Offset: 0x0034733F
		public object SyncRoot
		{
			get
			{
				return (this.m_dict as IDictionary).SyncRoot;
			}
		}

		// Token: 0x040041B8 RID: 16824
		private IDictionary<T, K> m_dict;
	}
}
