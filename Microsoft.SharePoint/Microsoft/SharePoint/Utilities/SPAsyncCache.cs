using System;
using System.Collections.Generic;
using System.Threading;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02001FA2 RID: 8098
	internal sealed class SPAsyncCache<K, V>
	{
		// Token: 0x17006057 RID: 24663
		// (get) Token: 0x06013F8C RID: 81804 RVA: 0x007BAD70 File Offset: 0x007B8F70
		// (set) Token: 0x06013F8D RID: 81805 RVA: 0x007BAD78 File Offset: 0x007B8F78
		private SPAsyncCache<K, V>.RefreshCallback RefreshDelegate { get; set; }

		// Token: 0x17006058 RID: 24664
		// (get) Token: 0x06013F8E RID: 81806 RVA: 0x007BAD81 File Offset: 0x007B8F81
		// (set) Token: 0x06013F8F RID: 81807 RVA: 0x007BAD89 File Offset: 0x007B8F89
		private SPAsyncCache<K, V>.RefreshAllCallback RefreshAllDelegate { get; set; }

		// Token: 0x17006059 RID: 24665
		public V this[K key]
		{
			get
			{
				return this.GetValue(key, true);
			}
		}

		// Token: 0x1700605A RID: 24666
		// (get) Token: 0x06013F91 RID: 81809 RVA: 0x007BAD9C File Offset: 0x007B8F9C
		// (set) Token: 0x06013F92 RID: 81810 RVA: 0x007BADA4 File Offset: 0x007B8FA4
		public string Name { get; set; }

		// Token: 0x1700605B RID: 24667
		// (get) Token: 0x06013F93 RID: 81811 RVA: 0x007BADAD File Offset: 0x007B8FAD
		// (set) Token: 0x06013F94 RID: 81812 RVA: 0x007BADB5 File Offset: 0x007B8FB5
		public TimeSpan CacheDuration { get; set; }

		// Token: 0x1700605C RID: 24668
		// (get) Token: 0x06013F95 RID: 81813 RVA: 0x007BADBE File Offset: 0x007B8FBE
		// (set) Token: 0x06013F96 RID: 81814 RVA: 0x007BADC6 File Offset: 0x007B8FC6
		public int RetryCount { get; set; }

		// Token: 0x06013F97 RID: 81815 RVA: 0x007BADCF File Offset: 0x007B8FCF
		public SPAsyncCache(string name, SPAsyncCache<K, V>.RefreshCallback refreshDelegate)
			: this(name, refreshDelegate, null)
		{
		}

		// Token: 0x06013F98 RID: 81816 RVA: 0x007BADDC File Offset: 0x007B8FDC
		public SPAsyncCache(string name, SPAsyncCache<K, V>.RefreshCallback refreshDelegate, SPAsyncCache<K, V>.RefreshAllCallback refreshAllDelegate)
		{
			if (string.IsNullOrEmpty(name))
			{
				throw new ArgumentNullException("name");
			}
			if (refreshDelegate == null)
			{
				throw new ArgumentNullException("refreshDelegate");
			}
			ULS.SendTraceTag(1872707U, SPAsyncCache<K, V>.UlsCategory, ULSTraceLevel.Medium, "Constructed a new async cache named {0}", new object[] { name });
			this.Name = name;
			this.RefreshDelegate = refreshDelegate;
			this.RefreshAllDelegate = refreshAllDelegate;
			this.m_Cache = new SPVolatileCache<K, SPAsyncCache<K, V>.CacheRecord<V>>(name);
			this.CacheDuration = new TimeSpan(1, 0, 0, 0);
			this.RetryCount = 1;
		}

		// Token: 0x06013F99 RID: 81817 RVA: 0x007BAE7F File Offset: 0x007B907F
		public void PreFetch(bool asynchronous)
		{
			if (this.RefreshAllDelegate == null)
			{
				throw new InvalidOperationException();
			}
			if (asynchronous)
			{
				this.QueueUserWorkItemForRefreshAll();
				return;
			}
			this.GetAllValuesNow();
		}

		// Token: 0x06013F9A RID: 81818 RVA: 0x007BAEA0 File Offset: 0x007B90A0
		public V GetValue(K key, bool asynchronous)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			ULS.SendTraceTag(1872708U, SPAsyncCache<K, V>.UlsCategory, ULSTraceLevel.Verbose, "Looking for a cached value matching {0} in the {1} cache.", new object[] { key, this.Name });
			SPAsyncCache<K, V>.CacheRecord<V> cacheRecord;
			if (this.m_Cache.TryGetValueOrFetchDummyValue(key, new Func<SPAsyncCache<K, V>.CacheRecord<V>>(this.GetDefaultCacheRecord), out cacheRecord))
			{
				if (cacheRecord.Expires < DateTime.Now)
				{
					ULS.SendTraceTag(1872710U, SPAsyncCache<K, V>.UlsCategory, ULSTraceLevel.Verbose, "Cache hit (expired).  The stale value will be returned and the cache will be refreshed in the background.  CacheDuration = {0}", new object[] { this.CacheDuration });
					cacheRecord.Expires = DateTime.Now + this.CacheDuration;
					if (this.RefreshAllDelegate == null || !this.QueueUserWorkItemForRefreshAll())
					{
						this.QueueUserWorkItem(key);
					}
				}
				else
				{
					ULS.SendTraceTag(1872711U, SPAsyncCache<K, V>.UlsCategory, ULSTraceLevel.Verbose, "Cache hit.");
				}
				return cacheRecord.Value;
			}
			ULS.SendTraceTag(1872709U, SPAsyncCache<K, V>.UlsCategory, ULSTraceLevel.Verbose, "Cache miss.  The default value will be returned and the cache will be refreshed in the background.");
			if (asynchronous)
			{
				this.QueueUserWorkItem(key);
				return default(V);
			}
			return this.GetValueNow(key);
		}

		// Token: 0x06013F9B RID: 81819 RVA: 0x007BAFC8 File Offset: 0x007B91C8
		public V PeekValue(K key)
		{
			SPAsyncCache<K, V>.CacheRecord<V> cacheRecord;
			if (this.m_Cache.TryGetValue(key, out cacheRecord))
			{
				return cacheRecord.Value;
			}
			return default(V);
		}

		// Token: 0x06013F9C RID: 81820 RVA: 0x007BAFF5 File Offset: 0x007B91F5
		public bool Remove(K key)
		{
			return this.m_Cache.Remove(key);
		}

		// Token: 0x06013F9D RID: 81821 RVA: 0x007BB004 File Offset: 0x007B9204
		private SPAsyncCache<K, V>.CacheRecord<V> GetDefaultCacheRecord()
		{
			return new SPAsyncCache<K, V>.CacheRecord<V>
			{
				Value = default(V),
				Expires = DateTime.Now + this.CacheDuration
			};
		}

		// Token: 0x06013F9E RID: 81822 RVA: 0x007BB040 File Offset: 0x007B9240
		private void SetValue(K key, V value)
		{
			ULS.SendTraceTag(1872712U, SPAsyncCache<K, V>.UlsCategory, ULSTraceLevel.Verbose, "Updating the {0} cache ({1} = {2}).", new object[] { this.Name, key, value });
			SPAsyncCache<K, V>.CacheRecord<V> cacheRecord = new SPAsyncCache<K, V>.CacheRecord<V>();
			cacheRecord.Value = value;
			cacheRecord.Expires = DateTime.Now + this.CacheDuration;
			this.m_Cache[key] = cacheRecord;
		}

		// Token: 0x06013F9F RID: 81823 RVA: 0x007BB0B8 File Offset: 0x007B92B8
		private bool QueueUserWorkItemForRefreshAll()
		{
			lock (this.RefreshAllLock)
			{
				DateTime now = DateTime.Now;
				if (!(this.RefreshAllTimeStamp < now - this.CacheDuration))
				{
					return false;
				}
				this.RefreshAllTimeStamp = now;
			}
			this.QueueUserWorkItem(new SPAsyncCache<K, V>.WaitCallbackParams
			{
				Cache = this,
				RefreshAll = true
			});
			return true;
		}

		// Token: 0x06013FA0 RID: 81824 RVA: 0x007BB144 File Offset: 0x007B9344
		private void QueueUserWorkItem(K key)
		{
			this.QueueUserWorkItem(new SPAsyncCache<K, V>.WaitCallbackParams
			{
				Key = key,
				Cache = this
			});
		}

		// Token: 0x06013FA1 RID: 81825 RVA: 0x007BB170 File Offset: 0x007B9370
		private void QueueUserWorkItem(SPAsyncCache<K, V>.WaitCallbackParams waitCallbackParams)
		{
			if (!ThreadPool.QueueUserWorkItem(new WaitCallback(SPAsyncCache<K, V>.Callback), waitCallbackParams))
			{
				uint num = 1872713U;
				ULSCatBase ulsCategory = SPAsyncCache<K, V>.UlsCategory;
				ULSTraceLevel ulstraceLevel = ULSTraceLevel.Unexpected;
				string text = "A background thread to refresh the {0} key in the {1} cache failed to initialize.";
				object[] array = new object[2];
				object[] array2 = array;
				int num2 = 0;
				string text2;
				if (!waitCallbackParams.RefreshAll)
				{
					K key = waitCallbackParams.Key;
					text2 = key.ToString();
				}
				else
				{
					text2 = "(all)";
				}
				array2[num2] = text2;
				array[1] = this.Name;
				ULS.SendTraceTag(num, ulsCategory, ulstraceLevel, text, array);
			}
		}

		// Token: 0x06013FA2 RID: 81826 RVA: 0x007BB1E8 File Offset: 0x007B93E8
		private V GetValueNow(K key)
		{
			ULS.SendTraceTag(1872714U, SPAsyncCache<K, V>.UlsCategory, ULSTraceLevel.Verbose, "Invoking the refresh callback for the {0} cache (key = {1}).", new object[] { this.Name, key });
			V v = this.RefreshDelegate(key);
			this.SetValue(key, v);
			return v;
		}

		// Token: 0x06013FA3 RID: 81827 RVA: 0x007BB23C File Offset: 0x007B943C
		private void GetAllValuesNow()
		{
			ULS.SendTraceTag(1872715U, SPAsyncCache<K, V>.UlsCategory, ULSTraceLevel.Verbose, "Invoking the refresh all callback for the {0} cache.", new object[] { this.Name });
			IEnumerator<KeyValuePair<K, V>> enumerator = this.RefreshAllDelegate();
			if (enumerator != null)
			{
				while (enumerator.MoveNext())
				{
					KeyValuePair<K, V> keyValuePair = enumerator.Current;
					K key = keyValuePair.Key;
					KeyValuePair<K, V> keyValuePair2 = enumerator.Current;
					this.SetValue(key, keyValuePair2.Value);
				}
			}
		}

		// Token: 0x06013FA4 RID: 81828 RVA: 0x007BB2AC File Offset: 0x007B94AC
		private static void Callback(object state)
		{
			try
			{
				bool flag = false;
				SPAsyncCache<K, V>.WaitCallbackParams waitCallbackParams = (SPAsyncCache<K, V>.WaitCallbackParams)state;
				K key = waitCallbackParams.Key;
				SPAsyncCache<K, V> cache = waitCallbackParams.Cache;
				int num = 0;
				while (num < cache.RetryCount && !flag)
				{
					try
					{
						if (waitCallbackParams.RefreshAll)
						{
							cache.GetAllValuesNow();
						}
						else
						{
							cache.GetValueNow(key);
						}
						flag = true;
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(1872716U, SPAsyncCache<K, V>.UlsCategory, ULSTraceLevel.High, ex.ToString());
					}
					num++;
				}
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(1872717U, SPAsyncCache<K, V>.UlsCategory, ULSTraceLevel.High, ex2.ToString());
			}
		}

		// Token: 0x0400D168 RID: 53608
		private DateTime RefreshAllTimeStamp = DateTime.MinValue;

		// Token: 0x0400D169 RID: 53609
		private object RefreshAllLock = new object();

		// Token: 0x0400D16A RID: 53610
		private SPVolatileCache<K, SPAsyncCache<K, V>.CacheRecord<V>> m_Cache;

		// Token: 0x0400D16B RID: 53611
		internal static readonly ULSCat UlsCategory = ULSCat.msoulscat_WSS_General;

		// Token: 0x02001FA3 RID: 8099
		private class CacheRecord<T>
		{
			// Token: 0x1700605D RID: 24669
			// (get) Token: 0x06013FA6 RID: 81830 RVA: 0x007BB36C File Offset: 0x007B956C
			// (set) Token: 0x06013FA7 RID: 81831 RVA: 0x007BB374 File Offset: 0x007B9574
			public DateTime Expires { get; set; }

			// Token: 0x1700605E RID: 24670
			// (get) Token: 0x06013FA8 RID: 81832 RVA: 0x007BB37D File Offset: 0x007B957D
			// (set) Token: 0x06013FA9 RID: 81833 RVA: 0x007BB385 File Offset: 0x007B9585
			public T Value { get; set; }
		}

		// Token: 0x02001FA4 RID: 8100
		private struct WaitCallbackParams
		{
			// Token: 0x1700605F RID: 24671
			// (get) Token: 0x06013FAB RID: 81835 RVA: 0x007BB396 File Offset: 0x007B9596
			// (set) Token: 0x06013FAC RID: 81836 RVA: 0x007BB39E File Offset: 0x007B959E
			public K Key { get; set; }

			// Token: 0x17006060 RID: 24672
			// (get) Token: 0x06013FAD RID: 81837 RVA: 0x007BB3A7 File Offset: 0x007B95A7
			// (set) Token: 0x06013FAE RID: 81838 RVA: 0x007BB3AF File Offset: 0x007B95AF
			public SPAsyncCache<K, V> Cache { get; set; }

			// Token: 0x17006061 RID: 24673
			// (get) Token: 0x06013FAF RID: 81839 RVA: 0x007BB3B8 File Offset: 0x007B95B8
			// (set) Token: 0x06013FB0 RID: 81840 RVA: 0x007BB3C0 File Offset: 0x007B95C0
			public bool RefreshAll { get; set; }
		}

		// Token: 0x02001FA5 RID: 8101
		// (Invoke) Token: 0x06013FB2 RID: 81842
		public delegate V RefreshCallback(K key);

		// Token: 0x02001FA6 RID: 8102
		// (Invoke) Token: 0x06013FB6 RID: 81846
		public delegate IEnumerator<KeyValuePair<K, V>> RefreshAllCallback();
	}
}
