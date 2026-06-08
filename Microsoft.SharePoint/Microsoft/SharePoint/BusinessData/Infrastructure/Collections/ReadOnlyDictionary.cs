using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Infrastructure.Collections
{
	// Token: 0x020035F0 RID: 13808
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public class ReadOnlyDictionary<TKey, TValue> : MarshalByRefObject, Microsoft.BusinessData.Infrastructure.Collections.IReadOnlyDictionary<TKey, TValue>, Microsoft.BusinessData.Infrastructure.Collections.IReadOnlyCollection<KeyValuePair<TKey, TValue>>, IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable
	{
		// Token: 0x060201D6 RID: 131542 RVA: 0x00B1E905 File Offset: 0x00B1CB05
		public ReadOnlyDictionary()
		{
			this.dictionary = new Dictionary<TKey, TValue>(5);
		}

		// Token: 0x060201D7 RID: 131543 RVA: 0x00B1E919 File Offset: 0x00B1CB19
		public ReadOnlyDictionary(int size)
		{
			this.dictionary = new Dictionary<TKey, TValue>(size);
		}

		// Token: 0x060201D8 RID: 131544 RVA: 0x00B1E92D File Offset: 0x00B1CB2D
		internal virtual void Set(TKey key, TValue item)
		{
			if (item == null)
			{
				throw new ArgumentNullException("item");
			}
			this.dictionary[key] = item;
		}

		// Token: 0x060201D9 RID: 131545 RVA: 0x00B1E94F File Offset: 0x00B1CB4F
		internal void Clear()
		{
			this.dictionary.Clear();
		}

		// Token: 0x060201DA RID: 131546 RVA: 0x00B1E95C File Offset: 0x00B1CB5C
		internal void Remove(TKey key)
		{
			this.dictionary.Remove(key);
		}

		// Token: 0x060201DB RID: 131547 RVA: 0x00B1E96B File Offset: 0x00B1CB6B
		public bool ContainsKey(TKey key)
		{
			return this.dictionary.ContainsKey(key);
		}

		// Token: 0x1700A4BA RID: 42170
		// (get) Token: 0x060201DC RID: 131548 RVA: 0x00B1E979 File Offset: 0x00B1CB79
		public ICollection<TKey> Keys
		{
			get
			{
				return this.dictionary.Keys;
			}
		}

		// Token: 0x060201DD RID: 131549 RVA: 0x00B1E986 File Offset: 0x00B1CB86
		public bool TryGetValue(TKey key, out TValue value)
		{
			return this.dictionary.TryGetValue(key, out value);
		}

		// Token: 0x1700A4BB RID: 42171
		// (get) Token: 0x060201DE RID: 131550 RVA: 0x00B1E995 File Offset: 0x00B1CB95
		public ICollection<TValue> Values
		{
			get
			{
				return this.dictionary.Values;
			}
		}

		// Token: 0x1700A4BC RID: 42172
		public virtual TValue this[TKey key]
		{
			get
			{
				return this.dictionary[key];
			}
		}

		// Token: 0x060201E0 RID: 131552 RVA: 0x00B1E9B0 File Offset: 0x00B1CBB0
		public bool Contains(KeyValuePair<TKey, TValue> item)
		{
			foreach (KeyValuePair<TKey, TValue> keyValuePair in this.dictionary)
			{
				if (keyValuePair.Equals(item))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060201E1 RID: 131553 RVA: 0x00B1EA18 File Offset: 0x00B1CC18
		public void CopyTo(KeyValuePair<TKey, TValue>[] array, int arrayIndex)
		{
			int num = 0;
			foreach (KeyValuePair<TKey, TValue> keyValuePair in this.dictionary)
			{
				if (num >= arrayIndex)
				{
					array[num] = keyValuePair;
				}
				num++;
			}
		}

		// Token: 0x1700A4BD RID: 42173
		// (get) Token: 0x060201E2 RID: 131554 RVA: 0x00B1EA7C File Offset: 0x00B1CC7C
		public int Count
		{
			get
			{
				return this.dictionary.Count;
			}
		}

		// Token: 0x1700A4BE RID: 42174
		public virtual KeyValuePair<TKey, TValue> this[int index]
		{
			get
			{
				int num = 0;
				foreach (KeyValuePair<TKey, TValue> keyValuePair in this.dictionary)
				{
					if (index == num)
					{
						return keyValuePair;
					}
					num++;
				}
				throw new IndexOutOfRangeException();
			}
		}

		// Token: 0x060201E4 RID: 131556 RVA: 0x00B1EAF0 File Offset: 0x00B1CCF0
		public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
		{
			return this.dictionary.GetEnumerator();
		}

		// Token: 0x060201E5 RID: 131557 RVA: 0x00B1EB02 File Offset: 0x00B1CD02
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable)this.dictionary).GetEnumerator();
		}

		// Token: 0x0401A46F RID: 107631
		private Dictionary<TKey, TValue> dictionary;
	}
}
