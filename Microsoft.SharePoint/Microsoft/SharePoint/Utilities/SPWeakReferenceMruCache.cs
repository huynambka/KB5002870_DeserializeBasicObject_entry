using System;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002159 RID: 8537
	internal class SPWeakReferenceMruCache<TKey, TValue> where TValue : class
	{
		// Token: 0x06014DF5 RID: 85493 RVA: 0x0080A414 File Offset: 0x00808614
		public SPWeakReferenceMruCache(string name, int minimumCapacity, int maximumCapacity)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (minimumCapacity < 0)
			{
				throw new ArgumentOutOfRangeException("minimumCapacity");
			}
			if (maximumCapacity < minimumCapacity)
			{
				throw new ArgumentOutOfRangeException("maximumCapacity");
			}
			if (minimumCapacity > 0)
			{
				maximumCapacity = Math.Max(maximumCapacity, 5 * minimumCapacity / 2);
			}
			this._name = name;
			this._currentGeneration = 0;
			this._strongReferenceCapacity = minimumCapacity;
			if (this._strongReferenceCapacity > 0)
			{
				this._mruList1 = new SPWeakReferenceMruCache<TKey, TValue>.MruCacheItemsList(this._strongReferenceCapacity);
				this._mruList2 = new SPWeakReferenceMruCache<TKey, TValue>.MruCacheItemsList(this._strongReferenceCapacity);
				this._currentMruList = this._mruList1;
			}
			this.m_WeakCache = new SPWeakReferenceDictionary<TKey, SPWeakReferenceMruCache<TKey, TValue>.CacheItem>(maximumCapacity);
		}

		// Token: 0x06014DF6 RID: 85494 RVA: 0x0080A4C8 File Offset: 0x008086C8
		public virtual bool TryGetValue(TKey key, out TValue value)
		{
			if (key == null)
			{
				value = default(TValue);
				return false;
			}
			SPWeakReferenceMruCache<TKey, TValue>.CacheItem cacheItem;
			bool flag = this.m_WeakCache.TryGetValue(key, out cacheItem);
			if (flag && this.IsValid(cacheItem))
			{
				value = cacheItem.Value;
				if (cacheItem.Generation == this._currentGeneration)
				{
					return flag;
				}
				lock (this.m_WriteLock)
				{
					if (cacheItem.Generation != this._currentGeneration)
					{
						this.AddStrongReference(cacheItem);
					}
					return flag;
				}
			}
			if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose))
			{
				if (flag)
				{
					ULS.SendTraceTag(4546911U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Item is found but has expired.");
				}
				else
				{
					ULS.SendTraceTag(4546912U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Item is not found.");
				}
			}
			flag = false;
			value = default(TValue);
			return flag;
		}

		// Token: 0x06014DF7 RID: 85495 RVA: 0x0080A5A8 File Offset: 0x008087A8
		public virtual void Add(TKey key, TValue value, DateTime expiresAfter)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx))
			{
				ULS.SendTraceTag(886281U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "Inserting item '{0}' into MRU cache '{1}'", new object[] { key, this._name });
			}
			SPWeakReferenceMruCache<TKey, TValue>.CacheItem cacheItem = new SPWeakReferenceMruCache<TKey, TValue>.CacheItem(key, value, expiresAfter.ToUniversalTime().Ticks);
			lock (this.m_WriteLock)
			{
				this.AddStrongReference(cacheItem);
				this.AddWeakReference(cacheItem);
			}
		}

		// Token: 0x06014DF8 RID: 85496 RVA: 0x0080A674 File Offset: 0x00808874
		private bool IsValid(SPWeakReferenceMruCache<TKey, TValue>.CacheItem item)
		{
			return DateTime.UtcNow.Ticks <= item.ExpiresAfterUtcTicks;
		}

		// Token: 0x06014DF9 RID: 85497 RVA: 0x0080A69C File Offset: 0x0080889C
		private void AddStrongReference(SPWeakReferenceMruCache<TKey, TValue>.CacheItem cacheItem)
		{
			if (this._strongReferenceCapacity <= 0)
			{
				return;
			}
			if (this._currentMruList.IsFull)
			{
				if (this._currentGeneration == 2147483647)
				{
					this._currentGeneration = 0;
				}
				else
				{
					this._currentGeneration++;
				}
				this._currentMruList = ((this._currentMruList == this._mruList1) ? this._mruList2 : this._mruList1);
				this._currentMruList.Reset(this._currentGeneration);
			}
			this._currentMruList.Add(cacheItem);
		}

		// Token: 0x06014DFA RID: 85498 RVA: 0x0080A723 File Offset: 0x00808923
		private void AddWeakReference(SPWeakReferenceMruCache<TKey, TValue>.CacheItem cacheItem)
		{
			if (this.m_WeakCache.Capacity > 0)
			{
				if (this.m_WeakCache.Count >= this.m_WeakCache.Capacity)
				{
					this.Trim();
				}
				this.m_WeakCache.Add(cacheItem.Key, cacheItem);
			}
		}

		// Token: 0x06014DFB RID: 85499 RVA: 0x0080A764 File Offset: 0x00808964
		private void Trim()
		{
			ULS.SendTraceTag(886282U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Trimming cache '{0}'", new object[] { this._name });
			using (new SPMonitoredScope("TrimMruCache:" + this._name))
			{
				SPWeakReferenceDictionary<TKey, SPWeakReferenceMruCache<TKey, TValue>.CacheItem> spweakReferenceDictionary = new SPWeakReferenceDictionary<TKey, SPWeakReferenceMruCache<TKey, TValue>.CacheItem>(this.m_WeakCache.Capacity);
				if (this._strongReferenceCapacity > 0)
				{
					SPWeakReferenceMruCache<TKey, TValue>.MruCacheItemsList mruCacheItemsList = ((this._currentMruList == this._mruList1) ? this._mruList2 : this._mruList1);
					mruCacheItemsList.CopyTo(spweakReferenceDictionary);
					this._currentMruList.CopyTo(spweakReferenceDictionary);
				}
				this.m_WeakCache = spweakReferenceDictionary;
			}
		}

		// Token: 0x0400D958 RID: 55640
		private const int InitialGeneration = 0;

		// Token: 0x0400D959 RID: 55641
		private string _name;

		// Token: 0x0400D95A RID: 55642
		private int _currentGeneration;

		// Token: 0x0400D95B RID: 55643
		private SPWeakReferenceDictionary<TKey, SPWeakReferenceMruCache<TKey, TValue>.CacheItem> m_WeakCache;

		// Token: 0x0400D95C RID: 55644
		private int _strongReferenceCapacity;

		// Token: 0x0400D95D RID: 55645
		private SPWeakReferenceMruCache<TKey, TValue>.MruCacheItemsList _currentMruList;

		// Token: 0x0400D95E RID: 55646
		private SPWeakReferenceMruCache<TKey, TValue>.MruCacheItemsList _mruList1;

		// Token: 0x0400D95F RID: 55647
		private SPWeakReferenceMruCache<TKey, TValue>.MruCacheItemsList _mruList2;

		// Token: 0x0400D960 RID: 55648
		private readonly object m_WriteLock = new object();

		// Token: 0x0200215A RID: 8538
		private sealed class CacheItem
		{
			// Token: 0x06014DFC RID: 85500 RVA: 0x0080A81C File Offset: 0x00808A1C
			public CacheItem(TKey key, TValue value, long expiresAfterUtcTicks)
			{
				this.Key = key;
				this.Value = value;
				this.Generation = 0;
				this.ExpiresAfterUtcTicks = expiresAfterUtcTicks;
			}

			// Token: 0x0400D961 RID: 55649
			public TKey Key;

			// Token: 0x0400D962 RID: 55650
			public TValue Value;

			// Token: 0x0400D963 RID: 55651
			public int Generation;

			// Token: 0x0400D964 RID: 55652
			public long ExpiresAfterUtcTicks;
		}

		// Token: 0x0200215B RID: 8539
		private sealed class MruCacheItemsList
		{
			// Token: 0x06014DFD RID: 85501 RVA: 0x0080A840 File Offset: 0x00808A40
			public MruCacheItemsList(int capacity)
			{
				if (capacity < 0)
				{
					throw new ArgumentOutOfRangeException("capacity");
				}
				this._items = new SPWeakReferenceMruCache<TKey, TValue>.CacheItem[capacity];
			}

			// Token: 0x06014DFE RID: 85502 RVA: 0x0080A864 File Offset: 0x00808A64
			public void Add(SPWeakReferenceMruCache<TKey, TValue>.CacheItem cacheItem)
			{
				if (this.IsFull)
				{
					throw new InvalidOperationException("The list is full.");
				}
				this._items[this._index++] = cacheItem;
				cacheItem.Generation = this._generation;
			}

			// Token: 0x06014DFF RID: 85503 RVA: 0x0080A8A9 File Offset: 0x00808AA9
			public void Reset(int generation)
			{
				this._index = 0;
				this._generation = generation;
			}

			// Token: 0x17006423 RID: 25635
			// (get) Token: 0x06014E00 RID: 85504 RVA: 0x0080A8B9 File Offset: 0x00808AB9
			public bool IsFull
			{
				get
				{
					return this._index >= this._items.Length;
				}
			}

			// Token: 0x06014E01 RID: 85505 RVA: 0x0080A8D0 File Offset: 0x00808AD0
			public void CopyTo(SPWeakReferenceDictionary<TKey, SPWeakReferenceMruCache<TKey, TValue>.CacheItem> dictionary)
			{
				if (dictionary == null)
				{
					throw new ArgumentNullException("dictionary");
				}
				for (int i = 0; i < this._index; i++)
				{
					SPWeakReferenceMruCache<TKey, TValue>.CacheItem cacheItem = this._items[i];
					if (cacheItem != null)
					{
						dictionary.Add(cacheItem.Key, cacheItem);
					}
				}
			}

			// Token: 0x0400D965 RID: 55653
			private int _index;

			// Token: 0x0400D966 RID: 55654
			private SPWeakReferenceMruCache<TKey, TValue>.CacheItem[] _items;

			// Token: 0x0400D967 RID: 55655
			private int _generation;
		}
	}
}
