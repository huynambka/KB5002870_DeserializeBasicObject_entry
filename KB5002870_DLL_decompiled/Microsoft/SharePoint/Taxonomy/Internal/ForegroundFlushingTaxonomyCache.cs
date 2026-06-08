using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Taxonomy.Internal;

internal sealed class ForegroundFlushingTaxonomyCache : CombiningTaxonomyCache
{
	private class TrackedDatabase
	{
		internal readonly Guid ContentDatabaseId;

		internal readonly object AccessLock = new object();

		internal readonly object ServiceRequestLock = new object();

		internal DateTime LastChangeTime = DateTime.MinValue;

		internal int TickCountOfLastCheck;

		internal TrackedDatabase(Guid contentDatabaseId)
		{
			ContentDatabaseId = contentDatabaseId;
		}
	}

	private const int ServiceRequestLockMaxWaitMs = 20000;

	private Dictionary<Guid, TrackedDatabase> trackedDatabases = new Dictionary<Guid, TrackedDatabase>();

	private object trackedDatabasesLock = new object();

	internal ForegroundFlushingTaxonomyCache(Guid sharedServiceId)
		: base(sharedServiceId)
	{
	}

	internal override void CheckDatabaseChangeLog(Guid? contentDatabaseId)
	{
		if (contentDatabaseId.HasValue)
		{
			CheckDatabaseChangeLogIfNeeded(contentDatabaseId.Value, forceImmediateCheck: true);
		}
		else
		{
			ULS.SendTraceTag(7915618u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Ignoring TermStore.UpdateCache() called on a placeholder object");
		}
	}

	internal override void ProcessForegroundChecks(Guid contentDatabaseId)
	{
		CheckDatabaseChangeLogIfNeeded(contentDatabaseId, forceImmediateCheck: false);
	}

	internal override void ProcessBackgroundChecks()
	{
		ULS.SendTraceTag(7915619u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Unexpected call to ProcessBackgroundChecks() for the ForegroundFlushingTaxonomyCache");
	}

	private void CheckDatabaseChangeLogIfNeeded(Guid contentDatabaseId, bool forceImmediateCheck)
	{
		ULS.SendTraceTag(7915648u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Checking for term store changes and updating caches");
		MetadataWebServiceApplicationProxy metadataWebServiceApplicationProxy = MetadataWebServiceApplicationProxy.Get(base.SharedServiceId);
		if ((SPPersistedObject)(object)metadataWebServiceApplicationProxy == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(7915649u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Cannot check for changes because the MetadataWebServiceApplicationProxy was not found");
			return;
		}
		if (base.TermStoreCount == 0)
		{
			ULS.SendTraceTag(7915650u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Cannot check for changes because there are no term stores yet");
			return;
		}
		TrackedDatabase orCreateTrackedDatabase = GetOrCreateTrackedDatabase(contentDatabaseId);
		int num = checked(MetadataWebServiceApplication.IsServiceDatabaseEnabled ? (metadataWebServiceApplicationProxy.GetCacheCheckIntervalInSeconds() * 1000) : (PartitionSettings.DefaultCacheCheckInterval * 1000));
		int num2 = Environment.TickCount;
		DateTime lastChangeTime;
		int tickCountOfLastCheck;
		lock (orCreateTrackedDatabase.AccessLock)
		{
			lastChangeTime = orCreateTrackedDatabase.LastChangeTime;
			tickCountOfLastCheck = orCreateTrackedDatabase.TickCountOfLastCheck;
		}
		if (!forceImmediateCheck && tickCountOfLastCheck != 0 && num2 - tickCountOfLastCheck < num)
		{
			return;
		}
		bool flag = false;
		Exception exception = null;
		DataAccessManager dataAccessManager = new DataAccessManager(metadataWebServiceApplicationProxy, Guid.Empty);
		bool isAccessDenied = false;
		int num3 = 0;
		if (!Monitor.TryEnter(orCreateTrackedDatabase.ServiceRequestLock, 20000))
		{
			ULS.SendTraceTag(7915651u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Gave up waiting for ServiceRequestLock because existing request was taking too long.  ContentDatabaseId={0}, Proxy='{1}'", contentDatabaseId, ((SPPersistedObject)metadataWebServiceApplicationProxy).DisplayName);
			throw new TimeoutException();
		}
		try
		{
			lock (orCreateTrackedDatabase.AccessLock)
			{
				if (orCreateTrackedDatabase.TickCountOfLastCheck != tickCountOfLastCheck)
				{
					ULS.SendTraceTag(7915652u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Skipping check for changes because it was already performed by another thread.  ContentDatabaseId={0}, Proxy='{1}'", contentDatabaseId, ((SPPersistedObject)metadataWebServiceApplicationProxy).DisplayName);
					return;
				}
			}
			try
			{
				if (lastChangeTime != DateTime.MinValue)
				{
					if (contentDatabaseId == Guid.Empty)
					{
						ULS.SendTraceTag(7915653u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Calling GetChangesForDatabase on service database, Proxy='{0}', forceImmediateCheck={1}", ((SPPersistedObject)metadataWebServiceApplicationProxy).DisplayName, forceImmediateCheck);
					}
					else
					{
						ULS.SendTraceTag(7915654u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Calling GetChangesForDatabase on ContentDatabaseId={0}, Proxy='{1}', forceImmediateCheck={2}", contentDatabaseId, ((SPPersistedObject)metadataWebServiceApplicationProxy).DisplayName, forceImmediateCheck);
					}
					Stopwatch stopwatch = Stopwatch.StartNew();
					List<ChangedItem> changesForDatabase = dataAccessManager.GetChangesForDatabase(contentDatabaseId, CommonValidator.GetValidDBTime(lastChangeTime), null, null, null, null, forceImmediateCheck);
					stopwatch.Stop();
					if (changesForDatabase.Count > 0)
					{
						num3 = checked(num3 + changesForDatabase.Count);
						base.DataLock.AcquireWriterLock(-1);
						DateTime lastChangeTime2;
						try
						{
							lastChangeTime2 = InvalidateCacheWhileLocked(changesForDatabase);
						}
						finally
						{
							base.DataLock.ReleaseWriterLock();
						}
						lock (orCreateTrackedDatabase.AccessLock)
						{
							orCreateTrackedDatabase.LastChangeTime = lastChangeTime2;
						}
						SPUserEngagement.WriteDiagnosticEvent("Taxonomy_FoundChangesForCache2", new Dictionary<string, object>
						{
							{ "ContentDatabaseId", contentDatabaseId },
							{ "ChangeCount", num3 },
							{ "DurationMs", stopwatch.ElapsedMilliseconds }
						});
					}
				}
				else
				{
					ULS.SendTraceTag(7915655u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Calling GetChangeTimeForDatabase with ContentDatabaseId={0}, Proxy='{1}', forceImmediateCheck={2}", contentDatabaseId, ((SPPersistedObject)metadataWebServiceApplicationProxy).DisplayName, forceImmediateCheck);
					dataAccessManager.GetChangeTimeForDatabase(contentDatabaseId, null, null);
				}
				int tickCount = Environment.TickCount;
				if (num2 != 0 && tickCount - num2 > num)
				{
					ULS.SendTraceTag(7915656u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Throttling TickCountOfLastCheck because the check took {0} ms to fetch {1} changes.  ContentDatabaseId={2}, Proxy='{3}', forceImmediateCheck={4}", tickCount - num2, num3, contentDatabaseId, ((SPPersistedObject)metadataWebServiceApplicationProxy).DisplayName, forceImmediateCheck);
					num2 = tickCount;
				}
				lock (orCreateTrackedDatabase.AccessLock)
				{
					orCreateTrackedDatabase.TickCountOfLastCheck = num2;
				}
				flag = true;
				if (forceImmediateCheck)
				{
					SPUserEngagement.WriteDiagnosticEvent("Taxonomy_ForcedCacheUpdate2", new Dictionary<string, object>
					{
						{ "ContentDatabaseId", contentDatabaseId },
						{ "ChangeCount", num3 }
					});
				}
			}
			catch (Exception ex)
			{
				exception = ex;
				ULS.SendTraceTag(7915657u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Monitorable, "Failed to check term store for changes.  ContentDatabaseId={0}, Proxy='{1}', Exception: {2}", contentDatabaseId, ((SPPersistedObject)metadataWebServiceApplicationProxy).DisplayName, ex.ToString());
				if (ex is UnauthorizedAccessException)
				{
					isAccessDenied = true;
				}
				flag = false;
				throw;
			}
			finally
			{
				UpdateStatusForTermStores(flag, isAccessDenied, metadataWebServiceApplicationProxy);
				SetGlobalServiceOnlineState(flag, contentDatabaseId, exception);
				if (flag)
				{
					FlushLocalCaches();
				}
			}
		}
		finally
		{
			Monitor.Exit(orCreateTrackedDatabase.ServiceRequestLock);
		}
		ULS.SendTraceTag(7915658u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Caches have been updated.");
	}

	protected override void OnFlushTermStoreData()
	{
		base.OnFlushTermStoreData();
		lock (trackedDatabasesLock)
		{
			trackedDatabases.Clear();
		}
	}

	protected override void OnAddTermStoreData(SharedTermStore sharedTermStore)
	{
		base.OnAddTermStoreData(sharedTermStore);
		if (!sharedTermStore.ContentDatabaseId.HasValue)
		{
			return;
		}
		TrackedDatabase orCreateTrackedDatabase = GetOrCreateTrackedDatabase(sharedTermStore.ContentDatabaseId.Value);
		lock (orCreateTrackedDatabase.AccessLock)
		{
			if (orCreateTrackedDatabase.LastChangeTime == DateTime.MinValue)
			{
				orCreateTrackedDatabase.LastChangeTime = sharedTermStore.StartingLastChangeTime;
				orCreateTrackedDatabase.TickCountOfLastCheck = Environment.TickCount;
			}
		}
	}

	private TrackedDatabase GetOrCreateTrackedDatabase(Guid contentDatabaseId)
	{
		TrackedDatabase value = null;
		lock (trackedDatabasesLock)
		{
			if (!trackedDatabases.TryGetValue(contentDatabaseId, out value))
			{
				value = new TrackedDatabase(contentDatabaseId);
				trackedDatabases.Add(contentDatabaseId, value);
			}
		}
		return value;
	}
}
