using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using Microsoft.BusinessData;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Administration;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.MetadataModel.Constants;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.BusinessData.SharedService.Structs.ExtensionMethods;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Static.DataAccess;

internal abstract class AbstractMaterializer : IMetadataObjectMaterializer, ICachedObjectMaterializer, ICachedRelationshipMaterializer, ICachedMaterializer
{
	private const string SpBumpCacheInvalidationCounter = "proc_ar_BumpCacheInvalidationCounter";

	private const int LockTimeout = 100000;

	internal static string dbConnString;

	internal static int dbgMaterializationSleepTime;

	private IDictionary<uint, MetadataObject> cache;

	private ReaderWriterLock rwLock;

	private uint objectCacheInvalidateStamp;

	private uint relationshipCacheInvalidateStamp;

	private string metadataObjectTypeName;

	private MaterializerFactory materializerFactory;

	public virtual uint RelationshipCacheInvalidationStamp => relationshipCacheInvalidateStamp;

	public virtual uint ObjectCacheInvalidationStamp => objectCacheInvalidateStamp;

	protected internal MaterializerFactory MaterializerFactory => materializerFactory;

	protected string MetadataObjectTypeName
	{
		get
		{
			if (metadataObjectTypeName == null)
			{
				metadataObjectTypeName = InterfaceType.Name;
			}
			return metadataObjectTypeName;
		}
	}

	protected abstract Type InterfaceType { get; }

	protected abstract int MaxObjectCount { get; }

	protected AbstractMaterializer(MaterializerFactory materializerFactory)
	{
		cache = new Dictionary<uint, MetadataObject>();
		rwLock = new ReaderWriterLock();
		this.materializerFactory = materializerFactory;
	}

	public virtual void InvalidateCachedRelationships()
	{
		ULS.SendTraceTag(962998642u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Invalidating Cached Relationships for {0}", MetadataObjectTypeName);
		if (relationshipCacheInvalidateStamp < uint.MaxValue)
		{
			relationshipCacheInvalidateStamp++;
		}
		else
		{
			relationshipCacheInvalidateStamp = 0u;
		}
		BdcEventBroker.Instance.NotifyRelationshipCacheInvalidation(InterfaceType);
	}

	public virtual void InvalidateCachedObjects()
	{
		ULS.SendTraceTag(962998643u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Clearing cached {0} Metadata objects", MetadataObjectTypeName);
		LockCookie? lockCookie = AcquireCacheWriteLock();
		cache.Clear();
		ReleaseCacheWriteLock(lockCookie);
		if (objectCacheInvalidateStamp < uint.MaxValue)
		{
			objectCacheInvalidateStamp++;
		}
		else
		{
			objectCacheInvalidateStamp = 0u;
		}
		BdcEventBroker.Instance.NotifyObjectCacheInvalidation(InterfaceType);
	}

	public virtual void InvalidateCache()
	{
		ULS.SendTraceTag(2461785u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "InvalidateCache : Request Received to invalidate local caches");
		InvalidateCachedObjects();
		InvalidateCachedRelationships();
	}

	public virtual MetadataObject GetById(uint id)
	{
		AcquireCacheReadLock();
		try
		{
			return GetByIdInternal(id);
		}
		finally
		{
			ReleaseCacheReadLock();
		}
	}

	internal static void LocalCacheInvalidate(DatabaseBackedMetadataCatalog dbmc)
	{
		ULS.SendTraceTag(962998644u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Request Received to invalidate all local caches");
		for (long num = 1L; num < 4611686018427387903L; num <<= 1)
		{
			ICachedMaterializer cachedMaterializer = dbmc.MaterializerFactory[num];
			if (cachedMaterializer is ICachedObjectMaterializer cachedObjectMaterializer)
			{
				cachedObjectMaterializer.InvalidateCachedObjects();
			}
			if (cachedMaterializer is ICachedRelationshipMaterializer cachedRelationshipMaterializer)
			{
				cachedRelationshipMaterializer.InvalidateCachedRelationships();
			}
		}
	}

	internal static void LocalCacheInvalidate(MetadataObjectConstants.CacheLineSelector cacheLineSelector, DatabaseBackedMetadataCatalog dbmc)
	{
		LocalCacheInvalidate((long)cacheLineSelector, dbmc);
	}

	internal static void LocalCacheInvalidate(long cacheLineSelector, DatabaseBackedMetadataCatalog dbmc)
	{
		ULS.SendTraceTag(962998645u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Request Received to invalidate line selector {0}", cacheLineSelector);
		for (long num = 1L; num < 4611686018427387903L; num <<= 1)
		{
			if ((num & cacheLineSelector) == num)
			{
				ICachedMaterializer cachedMaterializer = dbmc.MaterializerFactory[num];
				if ((num & 0x9FFF) != 0)
				{
					if (cachedMaterializer is ICachedObjectMaterializer cachedObjectMaterializer)
					{
						cachedObjectMaterializer.InvalidateCachedObjects();
					}
				}
				else if ((num & 0xFFFF00000L) != 0 && cachedMaterializer is ICachedRelationshipMaterializer cachedRelationshipMaterializer)
				{
					cachedRelationshipMaterializer.InvalidateCachedRelationships();
				}
			}
		}
	}

	protected virtual bool SetById(uint id, MetadataObject o)
	{
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		if (o != null && o.IsCached && !cache.ContainsKey(id))
		{
			LockCookie? lockCookie = AcquireCacheWriteLock();
			try
			{
				if (!cache.ContainsKey(id))
				{
					if (cache.Count < MaxObjectCount)
					{
						cache[id] = o;
						ULS.SendTraceTag(962998646u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Added {0} with Id '{1}' to cache", o.GetType().Name, o.Id);
						return true;
					}
					string text = string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_AbstractMaterializer_CacheLimit"), new object[2] { MaxObjectCount, MetadataObjectTypeName });
					ULS.SendTraceTag(2461786u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, text);
					throw new ExceededMetadataObjectLimitException(text, InterfaceType, MaxObjectCount, ExceptionHelper.Instance);
				}
				ULS.SendTraceTag(962998647u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Not caching materialized {0} with Id '{1}'; a parallel thread already added it", o.GetType().Name, o.Id);
				return false;
			}
			finally
			{
				ReleaseCacheWriteLock(lockCookie);
			}
		}
		return false;
	}

	protected virtual bool IsCachedById(uint id)
	{
		return cache.ContainsKey(id);
	}

	protected internal virtual MetadataObject GetByIdInternal(uint id)
	{
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		if (id > int.MaxValue)
		{
			throw new ArgumentOutOfRangeException("Max Id for MetadataObjects is '" + int.MaxValue + "'");
		}
		if (IsCachedById(id))
		{
			MetadataObject metadataObject = cache[id];
			ULS.SendTraceTag(962998648u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Got {0} with Id '{1}' from cache", metadataObject.GetType().Name, metadataObject.Id);
			PerfCounterWrapper.IncrementBdcMetadataCounter(BdcMetadataPerfCounter.CacheHitsPerSecond);
			return metadataObject;
		}
		PerfCounterWrapper.IncrementBdcMetadataCounter(BdcMetadataPerfCounter.CacheMissesPerSecond);
		MetadataObjectStruct metadataObjectStruct = null;
		try
		{
			metadataObjectStruct = LoadMetdataObjectStructFromDatabaseById(id);
		}
		catch (InvalidMetadataObjectException ex)
		{
			throw new InvalidMetadataObjectException((IMetadataObject)null, ex.InvalidFieldName, ExceptionHelper.Instance);
		}
		if (metadataObjectStruct != null)
		{
			MetadataObject metadataObject2 = metadataObjectStruct.CreateShell(MaterializerFactory.MetadataCatalog);
			if (metadataObjectStruct.Id < 1)
			{
				throw new InvalidMetadataObjectException((IMetadataObject)(object)metadataObject2, "Id", ExceptionHelper.Instance);
			}
			metadataObjectStruct.GetBuilder().MaterializeInto(metadataObject2, metadataObjectStruct);
			ULS.SendTraceTag(962998649u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Materialized {0} with Id '{1}' from database", metadataObject2.GetType().Name, metadataObject2.Id);
			if (metadataObject2.IsCached)
			{
				if (SetById(id, metadataObject2))
				{
					return metadataObject2;
				}
				return GetByIdInternal(id);
			}
			return metadataObject2;
		}
		throw new MetadataObjectNotFoundException(InterfaceType, "Id=" + id, ExceptionHelper.Instance);
	}

	protected virtual bool TryGetByIdInternal(uint id)
	{
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		if (id > int.MaxValue)
		{
			ULS.SendTraceTag(2471687u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, string.Format(CultureInfo.CurrentCulture, "Max allowed value for MetadataObject Id is '{0}'", new object[1] { int.MaxValue }));
			throw new ArgumentOutOfRangeException("id", string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_AbstractMaterializer_MaxIdLimit"), new object[1] { int.MaxValue }));
		}
		if (IsCachedById(id))
		{
			PerfCounterWrapper.IncrementBdcMetadataCounter(BdcMetadataPerfCounter.CacheHitsPerSecond);
			return true;
		}
		PerfCounterWrapper.IncrementBdcMetadataCounter(BdcMetadataPerfCounter.CacheMissesPerSecond);
		MetadataObjectStruct metadataObjectStruct = LoadMetdataObjectStructFromDatabaseById(id);
		if (metadataObjectStruct != null)
		{
			MetadataObject metadataObject = metadataObjectStruct.CreateShell(MaterializerFactory.MetadataCatalog);
			if (metadataObjectStruct.Id < 1)
			{
				throw new InvalidMetadataObjectException((IMetadataObject)(object)metadataObject, "Id", ExceptionHelper.Instance);
			}
			metadataObjectStruct.GetBuilder().MaterializeInto(metadataObject, metadataObjectStruct);
			ULS.SendTraceTag(962998650u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Materialized {0} with Id '{1}' from database", metadataObject.GetType().Name, metadataObject.Id);
			SetById(id, metadataObject);
			return true;
		}
		return false;
	}

	protected internal virtual void ProcessRecordSet(uint[] metadataObjectIds, MetadataObjectStruct[] metadataObjectStructs)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		if (metadataObjectIds.Length == 0)
		{
			return;
		}
		AcquireCacheReadLock();
		try
		{
			for (uint num = 0u; num < metadataObjectStructs.Length; num++)
			{
				if (metadataObjectStructs[num].Id < 1)
				{
					throw new InvalidMetadataObjectException((IMetadataObject)(object)metadataObjectStructs[num].CreateShell(materializerFactory.MetadataCatalog), "Id", ExceptionHelper.Instance);
				}
				if (!IsCachedById(metadataObjectStructs[num].Id))
				{
					MetadataObject metadataObject = metadataObjectStructs[num].CreateShell(MaterializerFactory.MetadataCatalog);
					metadataObjectStructs[num].GetBuilder().MaterializeInto(metadataObject, metadataObjectStructs[num]);
					ULS.SendTraceTag(962998832u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Materialized {0} with Id '{1}' from database", metadataObject.GetType().Name, metadataObject.Id);
					SetById((uint)metadataObject.Id, metadataObject);
				}
				metadataObjectIds[num] = metadataObjectStructs[num].Id;
			}
		}
		finally
		{
			ReleaseCacheReadLock();
		}
	}

	protected internal void AcquireCacheReadLock()
	{
		rwLock.AcquireReaderLock(100000);
		ULS.SendTraceTag(962998833u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Acquired Read lock on {0} cache", MetadataObjectTypeName);
	}

	protected internal void ReleaseCacheReadLock()
	{
		rwLock.ReleaseReaderLock();
		ULS.SendTraceTag(962998834u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Released Read lock on {0} cache", MetadataObjectTypeName);
	}

	protected LockCookie? AcquireCacheWriteLock()
	{
		ULS.SendTraceTag(962998835u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Attempting Write lock for {0} cache", MetadataObjectTypeName);
		if (rwLock.IsReaderLockHeld)
		{
			LockCookie? result = rwLock.UpgradeToWriterLock(100000);
			ULS.SendTraceTag(962998836u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Upgraded Read lock to Write lock on {0} cache", MetadataObjectTypeName);
			return result;
		}
		rwLock.AcquireWriterLock(100000);
		ULS.SendTraceTag(962998837u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Acquired Write lock on {0} cache", MetadataObjectTypeName);
		return null;
	}

	protected void ReleaseCacheWriteLock(LockCookie? lockCookie)
	{
		if (lockCookie.HasValue)
		{
			LockCookie lockCookie2 = lockCookie.Value;
			rwLock.DowngradeFromWriterLock(ref lockCookie2);
			ULS.SendTraceTag(962998838u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Downgraded Write lock to Read lock on {0} cache", MetadataObjectTypeName);
		}
		else
		{
			rwLock.ReleaseWriterLock();
			ULS.SendTraceTag(962998839u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Released Write lock on {0} cache", MetadataObjectTypeName);
		}
	}

	protected abstract MetadataObjectStruct LoadMetdataObjectStructFromDatabaseById(uint id);
}
