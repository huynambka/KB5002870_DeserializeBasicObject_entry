using System;
using System.Collections;
using System.IO;
using System.Reflection;
using System.Runtime.Serialization.Formatters.Binary;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002EA5 RID: 11941
	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	internal sealed class DatabasePartCache : PartCache
	{
		// Token: 0x0601CE2A RID: 118314 RVA: 0x009DD7D4 File Offset: 0x009DB9D4
		internal DatabasePartCache(WebPart wp)
			: base(wp)
		{
			this.secretlyUseAllUserForPerUser = SPWebPartManager.GetSPWebPartType(wp) == WebPartType.OnlyForMe;
			this.hashCacheAll = Hashtable.Synchronized(new Hashtable());
			this.hashCacheUser = Hashtable.Synchronized(new Hashtable());
			this.partKeyAll = "?";
		}

		// Token: 0x0601CE2B RID: 118315 RVA: 0x009DD824 File Offset: 0x009DBA24
		internal void SetCacheBlob(byte[] bytes, bool allUsers)
		{
			MemoryStream memoryStream = new MemoryStream(bytes);
			BinaryFormatter binaryFormatter = new BinaryFormatter();
			Hashtable hashtable = null;
			memoryStream.Seek(0L, SeekOrigin.Begin);
			try
			{
				hashtable = (Hashtable)binaryFormatter.Deserialize(memoryStream);
			}
			catch (Exception ex)
			{
				if (allUsers)
				{
					this.needToSaveAll = true;
				}
				else
				{
					this.needToSaveUser = true;
				}
				ULSEvent.eventULS6629.Send(WebPartPageResource.GetString("DatabasePartCacheDeserializeError", new object[]
				{
					this._webpart.ID,
					this._webpart.GetType().FullName,
					ex.Message
				}));
			}
			finally
			{
				memoryStream.Close();
			}
			if (hashtable == null)
			{
				return;
			}
			IDictionaryEnumerator enumerator = hashtable.GetEnumerator();
			ArrayList arrayList = new ArrayList();
			while (enumerator.MoveNext())
			{
				DatabasePartCache.CacheEntry cacheEntry = enumerator.Value as DatabasePartCache.CacheEntry;
				if (cacheEntry == null || cacheEntry.timeout < DateTime.Now)
				{
					arrayList.Add(enumerator.Key);
				}
			}
			ULS.SendTraceTag(943285346U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "SetCacheString:Retrieved={0} Stale={1}", new object[] { hashtable.Count, arrayList.Count });
			for (int i = 0; i < arrayList.Count; i++)
			{
				hashtable.Remove(arrayList[i]);
			}
			if (arrayList.Count > 0)
			{
				if (allUsers)
				{
					this.needToSaveAll = true;
				}
				else
				{
					this.needToSaveUser = true;
				}
			}
			if (allUsers)
			{
				this.hashCacheAll = hashtable;
				return;
			}
			this.hashCacheUser = hashtable;
		}

		// Token: 0x0601CE2C RID: 118316 RVA: 0x009DD9C4 File Offset: 0x009DBBC4
		internal byte[] GetCacheBlob(bool allUsers)
		{
			byte[] array;
			try
			{
				Hashtable hashtable = (allUsers ? this.hashCacheAll : this.hashCacheUser);
				if (hashtable == null || hashtable.Count == 0)
				{
					array = null;
				}
				else
				{
					MemoryStream memoryStream = new MemoryStream();
					BinaryFormatter binaryFormatter = new BinaryFormatter();
					binaryFormatter.Serialize(memoryStream, hashtable);
					if (memoryStream.Length > 2097152L)
					{
						array = null;
					}
					else
					{
						byte[] buffer = memoryStream.GetBuffer();
						array = buffer;
					}
				}
			}
			catch
			{
				if (SafeModeSettings.SafeModeDefaults.CallStack)
				{
					throw;
				}
				array = null;
			}
			return array;
		}

		// Token: 0x0601CE2D RID: 118317 RVA: 0x009DDA50 File Offset: 0x009DBC50
		internal override void Add(string key, object data, TimeSpan timeout, bool allUsers)
		{
			if (data == null)
			{
				this.Invalidate(key, allUsers);
				return;
			}
			DateTime dateTime;
			if (timeout >= TimeSpan.MaxValue)
			{
				dateTime = DateTime.MaxValue;
			}
			else
			{
				try
				{
					dateTime = DateTime.Now + timeout;
				}
				catch (OverflowException)
				{
					dateTime = DateTime.MaxValue;
				}
				catch (ArgumentOutOfRangeException)
				{
					dateTime = DateTime.MaxValue;
				}
			}
			DatabasePartCache.CacheEntry cacheEntry = new DatabasePartCache.CacheEntry(dateTime, data);
			if (allUsers)
			{
				this.hashCacheAll[this.partKeyAll + key] = cacheEntry;
				this.needToSaveAll = true;
				return;
			}
			if (this.secretlyUseAllUserForPerUser)
			{
				this.hashCacheAll["Personal" + this.partKeyAll + key] = cacheEntry;
				this.needToSaveAll = true;
				return;
			}
			this.hashCacheUser[this.partKeyAll + key] = cacheEntry;
			this.needToSaveUser = true;
		}

		// Token: 0x0601CE2E RID: 118318 RVA: 0x009DDB34 File Offset: 0x009DBD34
		internal override object Get(string key, bool allUsers)
		{
			DatabasePartCache.CacheEntry cacheEntry;
			if (allUsers)
			{
				cacheEntry = (DatabasePartCache.CacheEntry)this.hashCacheAll[this.partKeyAll + key];
			}
			else if (this.secretlyUseAllUserForPerUser)
			{
				cacheEntry = (DatabasePartCache.CacheEntry)this.hashCacheAll["Personal" + this.partKeyAll + key];
			}
			else
			{
				cacheEntry = (DatabasePartCache.CacheEntry)this.hashCacheUser[this.partKeyAll + key];
			}
			object obj;
			if (cacheEntry != null)
			{
				obj = cacheEntry.value;
			}
			else
			{
				obj = null;
			}
			ULS.SendTraceTag(943285347U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "GET:{0}={1}", new object[]
			{
				key,
				(obj == null) ? " Not found" : obj.ToString()
			});
			return obj;
		}

		// Token: 0x0601CE2F RID: 118319 RVA: 0x009DDBF0 File Offset: 0x009DBDF0
		internal override void InvalidateAll(bool allUsers)
		{
			this.InvalidateAll(allUsers, false);
		}

		// Token: 0x0601CE30 RID: 118320 RVA: 0x009DDBFC File Offset: 0x009DBDFC
		internal override void Invalidate(string key, bool allUsers)
		{
			int num;
			if (allUsers)
			{
				num = this.hashCacheAll.Count;
				this.hashCacheAll.Remove(this.partKeyAll + key);
				this.needToSaveAll = num > 0 || this.needToSaveAll;
				return;
			}
			if (this.secretlyUseAllUserForPerUser)
			{
				num = this.hashCacheAll.Count;
				this.hashCacheAll.Remove("Personal" + this.partKeyAll + key);
				this.needToSaveAll = num > 0 || this.needToSaveAll;
				return;
			}
			num = this.hashCacheUser.Count;
			this.hashCacheUser.Remove(this.partKeyAll + key);
			this.needToSaveUser = num > 0 || this.needToSaveUser;
		}

		// Token: 0x0601CE31 RID: 118321 RVA: 0x009DDCBD File Offset: 0x009DBEBD
		internal override void ClearCachedData(bool allUsers)
		{
			this.InvalidateAll(allUsers, true);
		}

		// Token: 0x0601CE32 RID: 118322 RVA: 0x009DDCC8 File Offset: 0x009DBEC8
		private void InvalidateAll(bool allUsers, bool isClear)
		{
			int num;
			if (allUsers)
			{
				num = this.hashCacheAll.Count;
				this.hashCacheAll.Clear();
				this.needToSaveAll = !isClear && (num > 0 || this.needToSaveAll);
				return;
			}
			if (this.secretlyUseAllUserForPerUser)
			{
				num = this.hashCacheAll.Count;
				this.hashCacheAll.Clear();
				this.needToSaveAll = num > 0 || this.needToSaveAll;
				return;
			}
			num = this.hashCacheUser.Count;
			this.hashCacheUser.Clear();
			this.needToSaveUser = !isClear && (num > 0 || this.needToSaveUser);
		}

		// Token: 0x040180C8 RID: 98504
		private Hashtable hashCacheAll;

		// Token: 0x040180C9 RID: 98505
		private Hashtable hashCacheUser;

		// Token: 0x040180CA RID: 98506
		internal bool needToSaveAll;

		// Token: 0x040180CB RID: 98507
		internal bool needToSaveUser;

		// Token: 0x040180CC RID: 98508
		private bool secretlyUseAllUserForPerUser;

		// Token: 0x040180CD RID: 98509
		private string partKeyAll;

		// Token: 0x02002EA6 RID: 11942
		[Serializable]
		internal class CacheEntry
		{
			// Token: 0x0601CE33 RID: 118323 RVA: 0x009DDD6C File Offset: 0x009DBF6C
			internal CacheEntry(DateTime dt, object v)
			{
				this.timeout = dt;
				this.value = v;
			}

			// Token: 0x040180CE RID: 98510
			internal DateTime timeout;

			// Token: 0x040180CF RID: 98511
			internal object value;
		}
	}
}
