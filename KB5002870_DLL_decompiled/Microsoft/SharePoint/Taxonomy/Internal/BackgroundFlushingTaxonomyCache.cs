using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Taxonomy.Internal;

internal sealed class BackgroundFlushingTaxonomyCache : CombiningTaxonomyCache
{
	private DateTime lastChangeTime;

	private ConcurrentDictionary<Guid, DateTime> databaseLastChangeTimes = new ConcurrentDictionary<Guid, DateTime>();

	private long ticksSinceLastCheck = DateTime.UtcNow.Ticks;

	internal BackgroundFlushingTaxonomyCache(Guid sharedServiceId)
		: base(sharedServiceId)
	{
		lastChangeTime = DateTime.MinValue;
		TaxonomyCacheHelpers.EnsureBackgroundThread();
	}

	internal override void CheckDatabaseChangeLog(Guid? contentDatabaseId)
	{
		CheckForChanges(enforceUpdate: true);
	}

	internal override void ProcessForegroundChecks(Guid contentDatabaseId)
	{
	}

	internal override void ProcessBackgroundChecks()
	{
		CheckForChanges(enforceUpdate: false);
	}

	private void CheckForChanges(bool enforceUpdate)
	{
		ULS.SendTraceTag(825517923u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Checking for Term store changes and updating caches");
		MetadataWebServiceApplicationProxy metadataWebServiceApplicationProxy = MetadataWebServiceApplicationProxy.Get(base.SharedServiceId);
		if ((SPPersistedObject)(object)metadataWebServiceApplicationProxy == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(895840883u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Cannot check for changes because no EMM application proxy can be found");
			return;
		}
		bool flag = !metadataWebServiceApplicationProxy.GetIsServiceDataMapEnabled();
		if (!enforceUpdate && !TimeToCheckForUpdates(metadataWebServiceApplicationProxy))
		{
			return;
		}
		Exception exception = null;
		Guid? contentDatabaseId = null;
		bool flag2 = false;
		try
		{
			if (base.TermStoreCount > 0)
			{
				DataAccessManager dataAccessManager = new DataAccessManager(metadataWebServiceApplicationProxy, Guid.Empty);
				bool isAccessDenied = false;
				int num = 0;
				try
				{
					if (flag)
					{
						contentDatabaseId = Guid.Empty;
						if (lastChangeTime > DateTime.MinValue)
						{
							List<ChangedItem> changes = dataAccessManager.GetChanges(forAllPartitions: true, CommonValidator.GetValidDBTime(lastChangeTime), null, null, null, null, enforceUpdate);
							if (changes.Count > 0)
							{
								num = checked(num + changes.Count);
								try
								{
									base.DataLock.AcquireWriterLock(-1);
									lastChangeTime = InvalidateCacheWhileLocked(changes);
								}
								finally
								{
									base.DataLock.ReleaseWriterLock();
								}
							}
						}
						else
						{
							dataAccessManager.GetChangeTime(null, null);
						}
						flag2 = true;
					}
					else
					{
						KeyValuePair<Guid, DateTime>[] array = databaseLastChangeTimes.ToArray();
						for (int i = 0; i < array.Length; i++)
						{
							KeyValuePair<Guid, DateTime> keyValuePair = array[i];
							contentDatabaseId = keyValuePair.Key;
							DateTime value = keyValuePair.Value;
							if (!(value != DateTime.MinValue))
							{
								continue;
							}
							List<ChangedItem> changesForDatabase = dataAccessManager.GetChangesForDatabase(contentDatabaseId.Value, CommonValidator.GetValidDBTime(value), null, null, null, null, enforceUpdate);
							if (changesForDatabase.Count > 0)
							{
								num = checked(num + changesForDatabase.Count);
								base.DataLock.AcquireWriterLock(-1);
								try
								{
									DateTime dateTime = InvalidateCacheWhileLocked(changesForDatabase);
									if (databaseLastChangeTimes.TryGetValue(contentDatabaseId.Value, out var value2) && dateTime > value2)
									{
										databaseLastChangeTimes[contentDatabaseId.Value] = dateTime;
									}
								}
								finally
								{
									base.DataLock.ReleaseWriterLock();
								}
							}
							flag2 = true;
						}
						if (num > 0)
						{
							SPUserEngagement.WriteDiagnosticEvent("Taxonomy_FoundChangesForCache", new Dictionary<string, object>
							{
								{ "ChangeCount", num },
								{ "DatabaseCount", databaseLastChangeTimes.Count }
							});
						}
						if (!flag2)
						{
							dataAccessManager.GetChangeTime(null, null);
							flag2 = true;
						}
					}
					if (enforceUpdate)
					{
						SPUserEngagement.WriteDiagnosticEvent("Taxonomy_ForcedCacheUpdate", new Dictionary<string, object> { { "ChangeCount", num } });
					}
				}
				catch (Exception ex)
				{
					exception = ex;
					ULS.SendTraceTag(1667774768u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Monitorable, "Failed to get term store during cache check for changes.  Proxy '{0}'. Exception: {1}", ((SPPersistedObject)metadataWebServiceApplicationProxy).DisplayName, ex.ToString());
					if (ex is UnauthorizedAccessException)
					{
						isAccessDenied = true;
					}
					flag2 = false;
					throw;
				}
				finally
				{
					UpdateStatusForTermStores(flag2, isAccessDenied, metadataWebServiceApplicationProxy);
					SetGlobalServiceOnlineState(flag2, contentDatabaseId, exception);
				}
			}
		}
		finally
		{
			if (flag2)
			{
				FlushLocalCaches();
			}
		}
		ULS.SendTraceTag(825517930u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Caches have been updated.");
	}

	internal bool TimeToCheckForUpdates(MetadataWebServiceApplicationProxy applicationProxy)
	{
		int cacheCheckIntervalInSeconds = applicationProxy.GetCacheCheckIntervalInSeconds();
		TimeSpan timeSpan = new TimeSpan(0, 0, cacheCheckIntervalInSeconds);
		if (DateTime.UtcNow.Ticks > checked(ticksSinceLastCheck + timeSpan.Ticks))
		{
			ticksSinceLastCheck = DateTime.UtcNow.Ticks;
			return true;
		}
		return false;
	}

	protected override void OnFlushTermStoreData()
	{
		base.OnFlushTermStoreData();
		lastChangeTime = DateTime.MinValue;
		databaseLastChangeTimes.Clear();
	}

	protected override void OnAddTermStoreData(SharedTermStore sharedTermStore)
	{
		base.OnAddTermStoreData(sharedTermStore);
		if (lastChangeTime == DateTime.MinValue)
		{
			lastChangeTime = sharedTermStore.StartingLastChangeTime;
		}
		if (sharedTermStore.ContentDatabaseId.HasValue)
		{
			databaseLastChangeTimes.AddOrUpdate(sharedTermStore.ContentDatabaseId.Value, sharedTermStore.StartingLastChangeTime, (Guid key, DateTime value) => (!(value == DateTime.MinValue)) ? value : sharedTermStore.StartingLastChangeTime);
		}
	}
}
