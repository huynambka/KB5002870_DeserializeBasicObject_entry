using System;
using System.Collections.Generic;
using Microsoft.Office.Server.Search.Administration;

namespace Microsoft.Office.Server.Search.Query.Pipeline.Utilities;

internal class LevelledCacheForOwner<TPayload> : LevelledCache<TPayload> where TPayload : class, new()
{
	public const int CacheLevelsCount = 4;

	public LevelledCacheForOwner()
		: base(4)
	{
	}

	private List<Guid> BuildIdList(Guid tenantId, Guid siteCollectionId, Guid siteId)
	{
		List<Guid> list = new List<Guid>();
		list.Add(Guid.Empty);
		list.Add(tenantId);
		list.Add(siteCollectionId);
		list.Add(siteId);
		return list;
	}

	private List<Guid> BuildIdList(SearchObjectOwner owner)
	{
		List<Guid> list = new List<Guid>();
		list.Add(Guid.Empty);
		list.Add(owner.SPSiteSubscriptionId);
		list.Add(owner.SPSiteId);
		list.Add(owner.SPWebId);
		return list;
	}

	public bool Find(Guid tenantId, Guid siteCollectionId, Guid siteId, out List<TPayload> payloads, out int numFoundLevels)
	{
		return Find(BuildIdList(tenantId, siteCollectionId, siteId), out payloads, out numFoundLevels);
	}

	public bool Find(SearchObjectOwner owner, out List<TPayload> payloads, out int numFoundLevels)
	{
		return Find(BuildIdList(owner), out payloads, out numFoundLevels);
	}

	public bool Find(SearchObjectOwner owner, int numLevels, out TPayload payload)
	{
		return Find(BuildIdList(owner), numLevels, out payload);
	}

	public bool Update(SearchObjectOwner owner, int numLevels, TPayload payload)
	{
		return Update(BuildIdList(owner), numLevels, payload);
	}

	public void Add(Guid tenantId, Guid siteCollectionId, Guid siteId, IList<TPayload> payloads)
	{
		Add(BuildIdList(tenantId, siteCollectionId, siteId), payloads);
	}

	public void Add(SearchObjectOwner owner, IList<TPayload> payloads)
	{
		Add(BuildIdList(owner), payloads);
	}

	public bool Delete(SearchObjectOwner owner, int numLevels, bool deleteChildren)
	{
		return Delete(BuildIdList(owner), numLevels, deleteChildren);
	}

	public int CacheTreeDepth(SearchObjectLevel searchlevel)
	{
		return (int)(4 - searchlevel);
	}

	public int CacheIndex(SearchObjectLevel searchlevel)
	{
		return (int)(3 - searchlevel);
	}

	public bool GetPayloadForOwner(SearchObjectOwner owner, out TPayload payload)
	{
		int numLevels = CacheTreeDepth(owner.Level);
		payload = null;
		if (!Find(owner, numLevels, out payload))
		{
			return false;
		}
		if (payload == null)
		{
			payload = new TPayload();
			Update(owner, numLevels, payload);
		}
		return true;
	}

	public bool SetPayloadForOwner(SearchObjectOwner owner, TPayload payload)
	{
		int numLevels = CacheTreeDepth(owner.Level);
		if (!Update(owner, numLevels, payload))
		{
			return false;
		}
		return true;
	}

	public TPayload GetLevelData(TPayload[] levelData, SearchObjectLevel level)
	{
		TPayload val = levelData[CacheIndex(level)];
		if (val == null)
		{
			val = new TPayload();
			levelData[CacheIndex(level)] = val;
		}
		return val;
	}
}
