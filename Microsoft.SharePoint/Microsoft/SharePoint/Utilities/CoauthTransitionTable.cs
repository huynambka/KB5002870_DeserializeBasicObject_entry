using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.DistributedCaching;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020010DC RID: 4316
	internal class CoauthTransitionTable : AsyncSingleton<CoauthTransitionTable>
	{
		// Token: 0x17003487 RID: 13447
		// (get) Token: 0x0600ADAD RID: 44461 RVA: 0x0045CF5F File Offset: 0x0045B15F
		public static CoauthTransitionTable Current
		{
			get
			{
				return AsyncSingleton<CoauthTransitionTable>.Singleton;
			}
		}

		// Token: 0x0600ADAE RID: 44462 RVA: 0x0045CF66 File Offset: 0x0045B166
		public CoauthTransitionTable()
		{
			this.m_cache = new CobaltVelocityCaches.SharedAccessCache();
			this.m_cache.CreateRegion("TransitionIds");
			this.m_transitionIds = new Dictionary<string, bool>();
		}

		// Token: 0x0600ADAF RID: 44463 RVA: 0x0045CF98 File Offset: 0x0045B198
		public bool AddDocIdToTransitionTable(Guid docId)
		{
			if (this.IsDocIdInTransitionTable(docId))
			{
				return true;
			}
			int num = 7;
			do
			{
				num--;
				try
				{
					this.SaveIdToCache(docId);
					ULS.SendTraceTag(17363605U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose, "CoauthTransitionTable: Doc Id {0} added to table. Total id's in table: {1}", new object[]
					{
						docId,
						this.m_transitionIds.Count
					});
					return true;
				}
				catch (SPDistributedCacheRegionNotFoundException)
				{
					try
					{
						this.m_cache.CreateRegion("TransitionIds");
					}
					catch (SPDistributedCacheRegionAlreadyExistsException)
					{
					}
					catch (Exception)
					{
						num = 0;
					}
				}
				catch (Exception)
				{
					num = 0;
				}
			}
			while (num > 0);
			ULS.SendTraceTag(17363606U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose, "CoauthTransitionTable: AddDocIdToTransitionTable Failed.");
			return false;
		}

		// Token: 0x0600ADB0 RID: 44464 RVA: 0x0045D070 File Offset: 0x0045B270
		public bool RemoveDocIdFromTransitionTable(Guid docId)
		{
			if (!this.IsDocIdInTransitionTable(docId))
			{
				return true;
			}
			if (this.RemoveIdFromCache(docId))
			{
				ULS.SendTraceTag(17363607U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose, "CoauthTransitionTable: Doc Id {0} removed from table. Total id's in table: {1}", new object[]
				{
					docId,
					this.m_transitionIds.Count
				});
				return true;
			}
			ULS.SendTraceTag(17363608U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose, "CoauthTransitionTable: RemoveDocIdFromTransitionTable Failed.");
			return false;
		}

		// Token: 0x0600ADB1 RID: 44465 RVA: 0x0045D0F8 File Offset: 0x0045B2F8
		public bool IsDocIdInTransitionTable(Guid docId)
		{
			if (this.m_TimeOfLastCacheQuery.AddSeconds(5.0) < DateTime.UtcNow)
			{
				using (IDisposable disposable = CoauthTransitionTable.s_UpdateFromCacheLock.TryAcquireWriterLock())
				{
					if (disposable != null)
					{
						try
						{
							if (this.m_TimeOfLastCacheQuery.AddSeconds(5.0) < DateTime.UtcNow)
							{
								IEnumerable<KeyValuePair<string, bool>> objectsInRegion = this.m_cache.GetObjectsInRegion<bool>("TransitionIds");
								Dictionary<string, bool> dictionary = objectsInRegion.ToDictionary<KeyValuePair<string, bool>, string, bool>((KeyValuePair<string, bool> pair) => pair.Key, (KeyValuePair<string, bool> pair) => pair.Value);
								using (CoauthTransitionTable.s_lock.AcquireWriterLock())
								{
									this.m_transitionIds = dictionary;
									this.m_TimeOfLastCacheQuery = DateTime.UtcNow;
								}
							}
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(17363609U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose, "TransitionTable: GetTableFromCache failed with exception {0}", new object[] { ex.ToString() });
						}
					}
				}
			}
			bool flag;
			using (CoauthTransitionTable.s_lock.AcquireReaderLock())
			{
				flag = this.m_transitionIds.ContainsKey(docId.ToString());
			}
			return flag;
		}

		// Token: 0x0600ADB2 RID: 44466 RVA: 0x0045D27C File Offset: 0x0045B47C
		private bool SaveIdToCache(Guid newTransitionId)
		{
			bool flag;
			using (CoauthTransitionTable.s_lock.AcquireWriterLock())
			{
				try
				{
					string text = newTransitionId.ToString();
					this.m_cache.Put(text, true, "TransitionIds");
					if (!this.m_transitionIds.ContainsKey(text))
					{
						this.m_transitionIds.Add(text, true);
					}
					ULS.SendTraceTag(17363610U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose, "TransitionTable: SaveIdToCache succeeded");
					flag = true;
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(17363611U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose, "TransitionTable: SaveIdToCache failed with exception {0}", new object[] { ex.ToString() });
					throw;
				}
			}
			return flag;
		}

		// Token: 0x0600ADB3 RID: 44467 RVA: 0x0045D344 File Offset: 0x0045B544
		private bool RemoveIdFromCache(Guid deletedId)
		{
			bool flag;
			using (CoauthTransitionTable.s_lock.AcquireWriterLock())
			{
				try
				{
					string text = deletedId.ToString();
					if (this.m_cache.Remove(text, "TransitionIds"))
					{
						this.m_transitionIds.Remove(text);
						ULS.SendTraceTag(17363612U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose, "TransitionTable: RemoveIdFromCache succeeded");
						return true;
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(17363613U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose, "TransitionTable: RemoveIdFromCache failed with exception {0}", new object[] { ex.ToString() });
				}
				flag = false;
			}
			return flag;
		}

		// Token: 0x040063B6 RID: 25526
		private const int s_CacheRefreshRateInSeconds = 5;

		// Token: 0x040063B7 RID: 25527
		private const string s_regionName = "TransitionIds";

		// Token: 0x040063B8 RID: 25528
		private static SPReaderWriterLock s_lock = new SPReaderWriterLock("CoauthTransitionTableLock");

		// Token: 0x040063B9 RID: 25529
		private static SPReaderWriterLock s_UpdateFromCacheLock = new SPReaderWriterLock("CoauthTransitionTableUpdateFromCacheLock", LockRecursionPolicy.NoRecursion, 0, 100);

		// Token: 0x040063BA RID: 25530
		private CobaltVelocityCaches.SharedAccessCache m_cache;

		// Token: 0x040063BB RID: 25531
		private DateTime m_TimeOfLastCacheQuery;

		// Token: 0x040063BC RID: 25532
		private Dictionary<string, bool> m_transitionIds;
	}
}
