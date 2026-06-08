using System;
using System.Collections;
using System.IO;
using System.Reflection;
using System.Runtime.Serialization.Formatters.Binary;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.WebPartPages;

[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
internal sealed class DatabasePartCache : PartCache
{
	[Serializable]
	internal class CacheEntry
	{
		internal DateTime timeout;

		internal object value;

		internal CacheEntry(DateTime dt, object v)
		{
			timeout = dt;
			value = v;
		}
	}

	private Hashtable hashCacheAll;

	private Hashtable hashCacheUser;

	internal bool needToSaveAll;

	internal bool needToSaveUser;

	private bool secretlyUseAllUserForPerUser;

	private string partKeyAll;

	internal DatabasePartCache(WebPart wp)
		: base(wp)
	{
		secretlyUseAllUserForPerUser = SPWebPartManager.GetSPWebPartType(wp) == WebPartType.OnlyForMe;
		hashCacheAll = Hashtable.Synchronized(new Hashtable());
		hashCacheUser = Hashtable.Synchronized(new Hashtable());
		partKeyAll = "?";
	}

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
				needToSaveAll = true;
			}
			else
			{
				needToSaveUser = true;
			}
			ULSEvent.eventULS6629.Send(WebPartPageResource.GetString("DatabasePartCacheDeserializeError", _webpart.ID, _webpart.GetType().FullName, ex.Message));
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
			if (!(enumerator.Value is CacheEntry cacheEntry) || cacheEntry.timeout < DateTime.Now)
			{
				arrayList.Add(enumerator.Key);
			}
		}
		ULS.SendTraceTag(943285346u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "SetCacheString:Retrieved={0} Stale={1}", hashtable.Count, arrayList.Count);
		for (int i = 0; i < arrayList.Count; i++)
		{
			hashtable.Remove(arrayList[i]);
		}
		if (arrayList.Count > 0)
		{
			if (allUsers)
			{
				needToSaveAll = true;
			}
			else
			{
				needToSaveUser = true;
			}
		}
		if (allUsers)
		{
			hashCacheAll = hashtable;
		}
		else
		{
			hashCacheUser = hashtable;
		}
	}

	internal byte[] GetCacheBlob(bool allUsers)
	{
		try
		{
			Hashtable hashtable = (allUsers ? hashCacheAll : hashCacheUser);
			byte[] array = null;
			if (hashtable == null || hashtable.Count == 0)
			{
				return null;
			}
			MemoryStream memoryStream = new MemoryStream();
			BinaryFormatter binaryFormatter = new BinaryFormatter();
			binaryFormatter.Serialize(memoryStream, hashtable);
			if (memoryStream.Length > 2097152)
			{
				return null;
			}
			return memoryStream.GetBuffer();
		}
		catch
		{
			if (SafeModeSettings.SafeModeDefaults.CallStack)
			{
				throw;
			}
			return null;
		}
	}

	internal override void Add(string key, object data, TimeSpan timeout, bool allUsers)
	{
		if (data == null)
		{
			Invalidate(key, allUsers);
			return;
		}
		DateTime dt;
		if (timeout >= TimeSpan.MaxValue)
		{
			dt = DateTime.MaxValue;
		}
		else
		{
			try
			{
				dt = DateTime.Now + timeout;
			}
			catch (OverflowException)
			{
				dt = DateTime.MaxValue;
			}
			catch (ArgumentOutOfRangeException)
			{
				dt = DateTime.MaxValue;
			}
		}
		CacheEntry value = new CacheEntry(dt, data);
		if (allUsers)
		{
			hashCacheAll[partKeyAll + key] = value;
			needToSaveAll = true;
		}
		else if (secretlyUseAllUserForPerUser)
		{
			hashCacheAll["Personal" + partKeyAll + key] = value;
			needToSaveAll = true;
		}
		else
		{
			hashCacheUser[partKeyAll + key] = value;
			needToSaveUser = true;
		}
	}

	internal override object Get(string key, bool allUsers)
	{
		object obj = (allUsers ? ((CacheEntry)hashCacheAll[partKeyAll + key]) : ((!secretlyUseAllUserForPerUser) ? ((CacheEntry)hashCacheUser[partKeyAll + key]) : ((CacheEntry)hashCacheAll["Personal" + partKeyAll + key])))?.value;
		ULS.SendTraceTag(943285347u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "GET:{0}={1}", key, (obj == null) ? " Not found" : obj.ToString());
		return obj;
	}

	internal override void InvalidateAll(bool allUsers)
	{
		InvalidateAll(allUsers, isClear: false);
	}

	internal override void Invalidate(string key, bool allUsers)
	{
		if (allUsers)
		{
			int count = hashCacheAll.Count;
			hashCacheAll.Remove(partKeyAll + key);
			needToSaveAll = count > 0 || needToSaveAll;
		}
		else if (secretlyUseAllUserForPerUser)
		{
			int count = hashCacheAll.Count;
			hashCacheAll.Remove("Personal" + partKeyAll + key);
			needToSaveAll = count > 0 || needToSaveAll;
		}
		else
		{
			int count = hashCacheUser.Count;
			hashCacheUser.Remove(partKeyAll + key);
			needToSaveUser = count > 0 || needToSaveUser;
		}
	}

	internal override void ClearCachedData(bool allUsers)
	{
		InvalidateAll(allUsers, isClear: true);
	}

	private void InvalidateAll(bool allUsers, bool isClear)
	{
		if (allUsers)
		{
			int count = hashCacheAll.Count;
			hashCacheAll.Clear();
			needToSaveAll = !isClear && (count > 0 || needToSaveAll);
		}
		else if (secretlyUseAllUserForPerUser)
		{
			int count = hashCacheAll.Count;
			hashCacheAll.Clear();
			needToSaveAll = count > 0 || needToSaveAll;
		}
		else
		{
			int count = hashCacheUser.Count;
			hashCacheUser.Clear();
			needToSaveUser = !isClear && (count > 0 || needToSaveUser);
		}
	}
}
