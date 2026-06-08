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

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Static.DataAccess
{
	// Token: 0x02003809 RID: 14345
	internal abstract class AbstractMaterializer : IMetadataObjectMaterializer, ICachedObjectMaterializer, ICachedRelationshipMaterializer, ICachedMaterializer
	{
		// Token: 0x060211FC RID: 135676 RVA: 0x00B7E612 File Offset: 0x00B7C812
		protected AbstractMaterializer(MaterializerFactory materializerFactory)
		{
			this.cache = new Dictionary<uint, MetadataObject>();
			this.rwLock = new ReaderWriterLock();
			this.materializerFactory = materializerFactory;
		}

		// Token: 0x1700A7DC RID: 42972
		// (get) Token: 0x060211FD RID: 135677 RVA: 0x00B7E637 File Offset: 0x00B7C837
		public virtual uint RelationshipCacheInvalidationStamp
		{
			get
			{
				return this.relationshipCacheInvalidateStamp;
			}
		}

		// Token: 0x1700A7DD RID: 42973
		// (get) Token: 0x060211FE RID: 135678 RVA: 0x00B7E63F File Offset: 0x00B7C83F
		public virtual uint ObjectCacheInvalidationStamp
		{
			get
			{
				return this.objectCacheInvalidateStamp;
			}
		}

		// Token: 0x060211FF RID: 135679 RVA: 0x00B7E648 File Offset: 0x00B7C848
		public virtual void InvalidateCachedRelationships()
		{
			ULS.SendTraceTag(962998642U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Invalidating Cached Relationships for {0}", new object[] { this.MetadataObjectTypeName });
			if (this.relationshipCacheInvalidateStamp < 4294967295U)
			{
				this.relationshipCacheInvalidateStamp += 1U;
			}
			else
			{
				this.relationshipCacheInvalidateStamp = 0U;
			}
			BdcEventBroker.Instance.NotifyRelationshipCacheInvalidation(this.InterfaceType);
		}

		// Token: 0x06021200 RID: 135680 RVA: 0x00B7E6AC File Offset: 0x00B7C8AC
		public virtual void InvalidateCachedObjects()
		{
			ULS.SendTraceTag(962998643U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Clearing cached {0} Metadata objects", new object[] { this.MetadataObjectTypeName });
			LockCookie? lockCookie = this.AcquireCacheWriteLock();
			this.cache.Clear();
			this.ReleaseCacheWriteLock(lockCookie);
			if (this.objectCacheInvalidateStamp < 4294967295U)
			{
				this.objectCacheInvalidateStamp += 1U;
			}
			else
			{
				this.objectCacheInvalidateStamp = 0U;
			}
			BdcEventBroker.Instance.NotifyObjectCacheInvalidation(this.InterfaceType);
		}

		// Token: 0x06021201 RID: 135681 RVA: 0x00B7E729 File Offset: 0x00B7C929
		public virtual void InvalidateCache()
		{
			ULS.SendTraceTag(2461785U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "InvalidateCache : Request Received to invalidate local caches");
			this.InvalidateCachedObjects();
			this.InvalidateCachedRelationships();
		}

		// Token: 0x06021202 RID: 135682 RVA: 0x00B7E750 File Offset: 0x00B7C950
		public virtual MetadataObject GetById(uint id)
		{
			this.AcquireCacheReadLock();
			MetadataObject metadataObject;
			try
			{
				MetadataObject byIdInternal = this.GetByIdInternal(id);
				metadataObject = byIdInternal;
			}
			finally
			{
				this.ReleaseCacheReadLock();
			}
			return metadataObject;
		}

		// Token: 0x06021203 RID: 135683 RVA: 0x00B7E788 File Offset: 0x00B7C988
		internal static void LocalCacheInvalidate(DatabaseBackedMetadataCatalog dbmc)
		{
			ULS.SendTraceTag(962998644U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Request Received to invalidate all local caches");
			for (long num = 1L; num < 4611686018427387903L; num <<= 1)
			{
				ICachedMaterializer cachedMaterializer = dbmc.MaterializerFactory[num];
				ICachedObjectMaterializer cachedObjectMaterializer = cachedMaterializer as ICachedObjectMaterializer;
				if (cachedObjectMaterializer != null)
				{
					cachedObjectMaterializer.InvalidateCachedObjects();
				}
				ICachedRelationshipMaterializer cachedRelationshipMaterializer = cachedMaterializer as ICachedRelationshipMaterializer;
				if (cachedRelationshipMaterializer != null)
				{
					cachedRelationshipMaterializer.InvalidateCachedRelationships();
				}
			}
		}

		// Token: 0x06021204 RID: 135684 RVA: 0x00B7E7ED File Offset: 0x00B7C9ED
		internal static void LocalCacheInvalidate(MetadataObjectConstants.CacheLineSelector cacheLineSelector, DatabaseBackedMetadataCatalog dbmc)
		{
			AbstractMaterializer.LocalCacheInvalidate((long)cacheLineSelector, dbmc);
		}

		// Token: 0x06021205 RID: 135685 RVA: 0x00B7E7F8 File Offset: 0x00B7C9F8
		internal static void LocalCacheInvalidate(long cacheLineSelector, DatabaseBackedMetadataCatalog dbmc)
		{
			ULS.SendTraceTag(962998645U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Request Received to invalidate line selector {0}", new object[] { cacheLineSelector });
			for (long num = 1L; num < 4611686018427387903L; num <<= 1)
			{
				if ((num & cacheLineSelector) == num)
				{
					ICachedMaterializer cachedMaterializer = dbmc.MaterializerFactory[num];
					if ((num & 40959L) != 0L)
					{
						ICachedObjectMaterializer cachedObjectMaterializer = cachedMaterializer as ICachedObjectMaterializer;
						if (cachedObjectMaterializer != null)
						{
							cachedObjectMaterializer.InvalidateCachedObjects();
						}
					}
					else if ((num & 68718428160L) != 0L)
					{
						ICachedRelationshipMaterializer cachedRelationshipMaterializer = cachedMaterializer as ICachedRelationshipMaterializer;
						if (cachedRelationshipMaterializer != null)
						{
							cachedRelationshipMaterializer.InvalidateCachedRelationships();
						}
					}
				}
			}
		}

		// Token: 0x06021206 RID: 135686 RVA: 0x00B7E894 File Offset: 0x00B7CA94
		protected virtual bool SetById(uint id, MetadataObject o)
		{
			if (o != null && o.IsCached && !this.cache.ContainsKey(id))
			{
				LockCookie? lockCookie = this.AcquireCacheWriteLock();
				try
				{
					if (this.cache.ContainsKey(id))
					{
						ULS.SendTraceTag(962998647U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Not caching materialized {0} with Id '{1}'; a parallel thread already added it", new object[]
						{
							o.GetType().Name,
							o.Id
						});
						return false;
					}
					if (this.cache.Count < this.MaxObjectCount)
					{
						this.cache[id] = o;
						ULS.SendTraceTag(962998646U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Added {0} with Id '{1}' to cache", new object[]
						{
							o.GetType().Name,
							o.Id
						});
						return true;
					}
					string text = string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_AbstractMaterializer_CacheLimit"), new object[] { this.MaxObjectCount, this.MetadataObjectTypeName });
					ULS.SendTraceTag(2461786U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, text);
					throw new Microsoft.BusinessData.MetadataModel.ExceededMetadataObjectLimitException(text, this.InterfaceType, this.MaxObjectCount, ExceptionHelper.Instance);
				}
				finally
				{
					this.ReleaseCacheWriteLock(lockCookie);
				}
				return false;
			}
			return false;
		}

		// Token: 0x06021207 RID: 135687 RVA: 0x00B7EA0C File Offset: 0x00B7CC0C
		protected virtual bool IsCachedById(uint id)
		{
			return this.cache.ContainsKey(id);
		}

		// Token: 0x06021208 RID: 135688 RVA: 0x00B7EA1C File Offset: 0x00B7CC1C
		protected internal virtual MetadataObject GetByIdInternal(uint id)
		{
			if (id > 2147483647U)
			{
				throw new ArgumentOutOfRangeException("Max Id for MetadataObjects is '" + int.MaxValue + "'");
			}
			if (this.IsCachedById(id))
			{
				MetadataObject metadataObject = this.cache[id];
				ULS.SendTraceTag(962998648U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Got {0} with Id '{1}' from cache", new object[]
				{
					metadataObject.GetType().Name,
					metadataObject.Id
				});
				PerfCounterWrapper.IncrementBdcMetadataCounter(BdcMetadataPerfCounter.CacheHitsPerSecond);
				return metadataObject;
			}
			PerfCounterWrapper.IncrementBdcMetadataCounter(BdcMetadataPerfCounter.CacheMissesPerSecond);
			MetadataObjectStruct metadataObjectStruct = null;
			try
			{
				metadataObjectStruct = this.LoadMetdataObjectStructFromDatabaseById(id);
			}
			catch (Microsoft.SharePoint.BusinessData.Administration.InvalidMetadataObjectException ex)
			{
				throw new Microsoft.BusinessData.MetadataModel.InvalidMetadataObjectException(null, ex.InvalidFieldName, ExceptionHelper.Instance);
			}
			if (metadataObjectStruct == null)
			{
				throw new Microsoft.BusinessData.MetadataModel.MetadataObjectNotFoundException(this.InterfaceType, "Id=" + id, ExceptionHelper.Instance);
			}
			MetadataObject metadataObject2 = metadataObjectStruct.CreateShell(this.MaterializerFactory.MetadataCatalog);
			if (metadataObjectStruct.Id < 1U)
			{
				throw new Microsoft.BusinessData.MetadataModel.InvalidMetadataObjectException(metadataObject2, "Id", ExceptionHelper.Instance);
			}
			metadataObjectStruct.GetBuilder().MaterializeInto(metadataObject2, metadataObjectStruct);
			ULS.SendTraceTag(962998649U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Materialized {0} with Id '{1}' from database", new object[]
			{
				metadataObject2.GetType().Name,
				metadataObject2.Id
			});
			if (!metadataObject2.IsCached)
			{
				return metadataObject2;
			}
			if (this.SetById(id, metadataObject2))
			{
				return metadataObject2;
			}
			return this.GetByIdInternal(id);
		}

		// Token: 0x06021209 RID: 135689 RVA: 0x00B7EB9C File Offset: 0x00B7CD9C
		protected virtual bool TryGetByIdInternal(uint id)
		{
			if (id > 2147483647U)
			{
				ULS.SendTraceTag(2471687U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, string.Format(CultureInfo.CurrentCulture, "Max allowed value for MetadataObject Id is '{0}'", new object[] { int.MaxValue }));
				throw new ArgumentOutOfRangeException("id", string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_AbstractMaterializer_MaxIdLimit"), new object[] { int.MaxValue }));
			}
			if (this.IsCachedById(id))
			{
				PerfCounterWrapper.IncrementBdcMetadataCounter(BdcMetadataPerfCounter.CacheHitsPerSecond);
				return true;
			}
			PerfCounterWrapper.IncrementBdcMetadataCounter(BdcMetadataPerfCounter.CacheMissesPerSecond);
			MetadataObjectStruct metadataObjectStruct = this.LoadMetdataObjectStructFromDatabaseById(id);
			if (metadataObjectStruct == null)
			{
				return false;
			}
			MetadataObject metadataObject = metadataObjectStruct.CreateShell(this.MaterializerFactory.MetadataCatalog);
			if (metadataObjectStruct.Id < 1U)
			{
				throw new Microsoft.BusinessData.MetadataModel.InvalidMetadataObjectException(metadataObject, "Id", ExceptionHelper.Instance);
			}
			metadataObjectStruct.GetBuilder().MaterializeInto(metadataObject, metadataObjectStruct);
			ULS.SendTraceTag(962998650U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Materialized {0} with Id '{1}' from database", new object[]
			{
				metadataObject.GetType().Name,
				metadataObject.Id
			});
			this.SetById(id, metadataObject);
			return true;
		}

		// Token: 0x0602120A RID: 135690 RVA: 0x00B7ECC8 File Offset: 0x00B7CEC8
		protected internal virtual void ProcessRecordSet(uint[] metadataObjectIds, MetadataObjectStruct[] metadataObjectStructs)
		{
			if (metadataObjectIds.Length == 0)
			{
				return;
			}
			this.AcquireCacheReadLock();
			try
			{
				uint num = 0U;
				while ((ulong)num < (ulong)((long)metadataObjectStructs.Length))
				{
					if (metadataObjectStructs[(int)((UIntPtr)num)].Id < 1U)
					{
						throw new Microsoft.BusinessData.MetadataModel.InvalidMetadataObjectException(metadataObjectStructs[(int)((UIntPtr)num)].CreateShell(this.materializerFactory.MetadataCatalog), "Id", ExceptionHelper.Instance);
					}
					if (!this.IsCachedById(metadataObjectStructs[(int)((UIntPtr)num)].Id))
					{
						MetadataObject metadataObject = metadataObjectStructs[(int)((UIntPtr)num)].CreateShell(this.MaterializerFactory.MetadataCatalog);
						metadataObjectStructs[(int)((UIntPtr)num)].GetBuilder().MaterializeInto(metadataObject, metadataObjectStructs[(int)((UIntPtr)num)]);
						ULS.SendTraceTag(962998832U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Materialized {0} with Id '{1}' from database", new object[]
						{
							metadataObject.GetType().Name,
							metadataObject.Id
						});
						this.SetById((uint)metadataObject.Id, metadataObject);
					}
					metadataObjectIds[(int)((UIntPtr)num)] = metadataObjectStructs[(int)((UIntPtr)num)].Id;
					num += 1U;
				}
			}
			finally
			{
				this.ReleaseCacheReadLock();
			}
		}

		// Token: 0x0602120B RID: 135691 RVA: 0x00B7EDD0 File Offset: 0x00B7CFD0
		protected internal void AcquireCacheReadLock()
		{
			this.rwLock.AcquireReaderLock(100000);
			ULS.SendTraceTag(962998833U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Acquired Read lock on {0} cache", new object[] { this.MetadataObjectTypeName });
		}

		// Token: 0x0602120C RID: 135692 RVA: 0x00B7EE14 File Offset: 0x00B7D014
		protected internal void ReleaseCacheReadLock()
		{
			this.rwLock.ReleaseReaderLock();
			ULS.SendTraceTag(962998834U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Released Read lock on {0} cache", new object[] { this.MetadataObjectTypeName });
		}

		// Token: 0x0602120D RID: 135693 RVA: 0x00B7EE54 File Offset: 0x00B7D054
		protected LockCookie? AcquireCacheWriteLock()
		{
			ULS.SendTraceTag(962998835U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Attempting Write lock for {0} cache", new object[] { this.MetadataObjectTypeName });
			if (this.rwLock.IsReaderLockHeld)
			{
				LockCookie? lockCookie = new LockCookie?(this.rwLock.UpgradeToWriterLock(100000));
				ULS.SendTraceTag(962998836U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Upgraded Read lock to Write lock on {0} cache", new object[] { this.MetadataObjectTypeName });
				return lockCookie;
			}
			this.rwLock.AcquireWriterLock(100000);
			ULS.SendTraceTag(962998837U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Acquired Write lock on {0} cache", new object[] { this.MetadataObjectTypeName });
			return null;
		}

		// Token: 0x0602120E RID: 135694 RVA: 0x00B7EF18 File Offset: 0x00B7D118
		protected void ReleaseCacheWriteLock(LockCookie? lockCookie)
		{
			if (lockCookie != null)
			{
				LockCookie value = lockCookie.Value;
				this.rwLock.DowngradeFromWriterLock(ref value);
				ULS.SendTraceTag(962998838U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Downgraded Write lock to Read lock on {0} cache", new object[] { this.MetadataObjectTypeName });
				return;
			}
			this.rwLock.ReleaseWriterLock();
			ULS.SendTraceTag(962998839U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Released Write lock on {0} cache", new object[] { this.MetadataObjectTypeName });
		}

		// Token: 0x1700A7DE RID: 42974
		// (get) Token: 0x0602120F RID: 135695 RVA: 0x00B7EF9D File Offset: 0x00B7D19D
		protected internal MaterializerFactory MaterializerFactory
		{
			get
			{
				return this.materializerFactory;
			}
		}

		// Token: 0x1700A7DF RID: 42975
		// (get) Token: 0x06021210 RID: 135696 RVA: 0x00B7EFA5 File Offset: 0x00B7D1A5
		protected string MetadataObjectTypeName
		{
			get
			{
				if (this.metadataObjectTypeName == null)
				{
					this.metadataObjectTypeName = this.InterfaceType.Name;
				}
				return this.metadataObjectTypeName;
			}
		}

		// Token: 0x06021211 RID: 135697
		protected abstract MetadataObjectStruct LoadMetdataObjectStructFromDatabaseById(uint id);

		// Token: 0x1700A7E0 RID: 42976
		// (get) Token: 0x06021212 RID: 135698
		protected abstract Type InterfaceType { get; }

		// Token: 0x1700A7E1 RID: 42977
		// (get) Token: 0x06021213 RID: 135699
		protected abstract int MaxObjectCount { get; }

		// Token: 0x0401AE27 RID: 110119
		private const string SpBumpCacheInvalidationCounter = "proc_ar_BumpCacheInvalidationCounter";

		// Token: 0x0401AE28 RID: 110120
		private const int LockTimeout = 100000;

		// Token: 0x0401AE29 RID: 110121
		internal static string dbConnString;

		// Token: 0x0401AE2A RID: 110122
		internal static int dbgMaterializationSleepTime;

		// Token: 0x0401AE2B RID: 110123
		private IDictionary<uint, MetadataObject> cache;

		// Token: 0x0401AE2C RID: 110124
		private ReaderWriterLock rwLock;

		// Token: 0x0401AE2D RID: 110125
		private uint objectCacheInvalidateStamp;

		// Token: 0x0401AE2E RID: 110126
		private uint relationshipCacheInvalidateStamp;

		// Token: 0x0401AE2F RID: 110127
		private string metadataObjectTypeName;

		// Token: 0x0401AE30 RID: 110128
		private MaterializerFactory materializerFactory;
	}
}
