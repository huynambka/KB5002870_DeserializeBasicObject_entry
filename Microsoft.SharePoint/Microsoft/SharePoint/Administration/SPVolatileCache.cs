using System;
using System.Collections.Concurrent;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020007D0 RID: 2000
	internal class SPVolatileCache<K, V> : SPCache<K, V>
	{
		// Token: 0x1700158A RID: 5514
		// (get) Token: 0x06004E9B RID: 20123 RVA: 0x00261C3E File Offset: 0x0025FE3E
		public int Count
		{
			get
			{
				return this.m_Cache.Count;
			}
		}

		// Token: 0x1700158B RID: 5515
		// (get) Token: 0x06004E9C RID: 20124 RVA: 0x00261C4C File Offset: 0x0025FE4C
		public K[] Keys
		{
			get
			{
				ICollection<K> keys = this.m_Cache.Keys;
				K[] array = new K[keys.Count];
				keys.CopyTo(array, 0);
				return array;
			}
		}

		// Token: 0x1700158C RID: 5516
		// (get) Token: 0x06004E9D RID: 20125 RVA: 0x00261C7C File Offset: 0x0025FE7C
		public V[] Values
		{
			get
			{
				ICollection<V> values = this.m_Cache.Values;
				V[] array = new V[values.Count];
				values.CopyTo(array, 0);
				return array;
			}
		}

		// Token: 0x06004E9E RID: 20126 RVA: 0x00261CAA File Offset: 0x0025FEAA
		public SPVolatileCache()
			: this(null)
		{
		}

		// Token: 0x06004E9F RID: 20127 RVA: 0x00261CB3 File Offset: 0x0025FEB3
		public SPVolatileCache(string cacheName)
		{
			this.Enabled = true;
		}

		// Token: 0x06004EA0 RID: 20128 RVA: 0x00261CCD File Offset: 0x0025FECD
		public bool ContainsKey(K key)
		{
			return this.m_Cache.ContainsKey(key);
		}

		// Token: 0x06004EA1 RID: 20129 RVA: 0x00261CDC File Offset: 0x0025FEDC
		protected override V GetValue(K key)
		{
			V v;
			bool flag = this.m_Cache.TryGetValue(key, out v);
			if (flag)
			{
				return v;
			}
			return default(V);
		}

		// Token: 0x06004EA2 RID: 20130 RVA: 0x00261D06 File Offset: 0x0025FF06
		protected override void SetValue(K key, V value)
		{
			this.m_Cache[key] = value;
		}

		// Token: 0x06004EA3 RID: 20131 RVA: 0x00261D15 File Offset: 0x0025FF15
		internal bool FindAndAddValue(K key, V value)
		{
			return this.m_Cache.TryAdd(key, value);
		}

		// Token: 0x06004EA4 RID: 20132 RVA: 0x00261D24 File Offset: 0x0025FF24
		internal bool Remove(K key, out V value)
		{
			value = default(V);
			return this.Enabled && this.m_Cache.TryRemove(key, out value);
		}

		// Token: 0x06004EA5 RID: 20133 RVA: 0x00261D44 File Offset: 0x0025FF44
		protected override bool RemoveByKey(K key)
		{
			V v;
			return this.m_Cache.TryRemove(key, out v);
		}

		// Token: 0x06004EA6 RID: 20134 RVA: 0x00261D5F File Offset: 0x0025FF5F
		internal override bool Invalidate(K key)
		{
			return base.Remove(key);
		}

		// Token: 0x06004EA7 RID: 20135 RVA: 0x00261D68 File Offset: 0x0025FF68
		internal void Clear()
		{
			this.m_Cache = new ConcurrentDictionary<K, V>();
		}

		// Token: 0x06004EA8 RID: 20136 RVA: 0x00261D75 File Offset: 0x0025FF75
		internal bool TryGetValue(K key, out V retval)
		{
			return this.m_Cache.TryGetValue(key, out retval);
		}

		// Token: 0x06004EA9 RID: 20137 RVA: 0x00261D84 File Offset: 0x0025FF84
		internal bool TryGetValueOrFetchDummyValue(K key, Func<V> fetchDummyValueDelegate, out V retval)
		{
			bool flag = this.TryGetValue(key, out retval);
			if (!flag && fetchDummyValueDelegate != null)
			{
				flag = this.m_Cache.TryGetValue(key, out retval);
				if (!flag)
				{
					retval = fetchDummyValueDelegate();
					this.m_Cache[key] = retval;
				}
			}
			return flag;
		}

		// Token: 0x06004EAA RID: 20138 RVA: 0x00261DD0 File Offset: 0x0025FFD0
		internal V[] GetAllValuesAndClear()
		{
			ICollection<V> values = this.m_Cache.Values;
			V[] array = new V[values.Count];
			values.CopyTo(array, 0);
			this.Clear();
			return array;
		}

		// Token: 0x04002FF5 RID: 12277
		private ConcurrentDictionary<K, V> m_Cache = new ConcurrentDictionary<K, V>();
	}
}
