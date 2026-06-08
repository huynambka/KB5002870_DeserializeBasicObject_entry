using System;
using System.Collections.Generic;
using System.Xml;

namespace Microsoft.SharePoint.Taxonomy.Internal;

internal abstract class SharedItem
{
	private bool inCache;

	private bool loadedFromPersistedData;

	private DateTime createdTime;

	private int id;

	private DateTime lastModifiedTime;

	private Guid partitionId;

	private Guid uniqueId;

	private string uniqueIdString;

	internal abstract ItemType ItemType { get; }

	internal virtual List<Guid> MergedUniqueIds => new List<Guid>(0);

	internal int Id
	{
		get
		{
			return id;
		}
		set
		{
			EnsureItemNotInCache();
			id = value;
		}
	}

	internal DateTime CreatedTime
	{
		get
		{
			return createdTime;
		}
		set
		{
			EnsureItemNotInCache();
			createdTime = value;
		}
	}

	internal DateTime LastModifiedTime
	{
		get
		{
			return lastModifiedTime;
		}
		set
		{
			EnsureItemNotInCache();
			lastModifiedTime = value;
		}
	}

	internal Guid PartitionId
	{
		get
		{
			return partitionId;
		}
		private set
		{
			EnsureItemNotInCache();
			partitionId = value;
		}
	}

	internal SharedItemKey SharedItemKey => new SharedItemKey(PartitionId, UniqueId);

	internal SharedItemInternalKey SharedItemInternalKey => new SharedItemInternalKey(PartitionId, Id);

	internal Guid UniqueId
	{
		get
		{
			return uniqueId;
		}
		set
		{
			EnsureItemNotInCache();
			uniqueId = value;
		}
	}

	internal string UniqueIdString
	{
		get
		{
			if (string.IsNullOrEmpty(uniqueIdString))
			{
				uniqueIdString = UniqueId.ToString();
			}
			return uniqueIdString;
		}
	}

	internal virtual bool InCache
	{
		get
		{
			return inCache;
		}
		set
		{
			inCache = value;
		}
	}

	internal bool LoadedFromPersistedData => loadedFromPersistedData;

	internal SharedItem()
	{
		throw new InvalidOperationException();
	}

	internal SharedItem(IDataReader dataReader)
	{
		CommonUtilities.ConfirmNotNull(dataReader, "dataReader");
		Id = dataReader.GetInt("a6");
		PartitionId = dataReader.GetGuid("a0");
		CreatedTime = dataReader.GetDateTime("a7");
		UniqueId = dataReader.GetGuid("a9");
		if (!dataReader.IsNull("a8"))
		{
			LastModifiedTime = dataReader.GetDateTime("a8");
		}
		else
		{
			LastModifiedTime = CreatedTime;
		}
	}

	internal SharedItem(int temporaryId, Guid siteGroupId, Guid uniqueGroupId)
	{
		Id = temporaryId;
		PartitionId = siteGroupId;
		CreatedTime = DateTime.UtcNow;
		UniqueId = uniqueGroupId;
		LastModifiedTime = DateTime.UtcNow;
	}

	internal SharedItem(Guid newItemUniqueId, int temporaryId, Guid siteGroupId)
	{
		Id = temporaryId;
		PartitionId = siteGroupId;
		CreatedTime = DateTime.UtcNow;
		UniqueId = newItemUniqueId;
		LastModifiedTime = DateTime.UtcNow;
	}

	internal SharedItem(SharedItem source)
	{
		Id = source.Id;
		PartitionId = source.PartitionId;
		CreatedTime = source.CreatedTime;
		UniqueId = source.UniqueId;
		LastModifiedTime = source.LastModifiedTime;
	}

	internal void SetLoadedFromPersistedData()
	{
		loadedFromPersistedData = true;
	}

	internal abstract SharedItem GetClone();

	internal abstract void SerializeToExternalFormat<T>(XmlWriter writer, SharedItemManager itemManager, SerializationContext<T> context, int clientLcid, int termSetId, string wssIds) where T : SharedItem;

	internal void EnsureItemNotInCache()
	{
		if (inCache)
		{
			throw new InvalidOperationException(Resources.GetString("ErrorTryingToEditReadOnlyItem"));
		}
	}
}
