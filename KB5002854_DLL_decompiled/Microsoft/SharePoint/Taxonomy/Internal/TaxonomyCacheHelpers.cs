using System;
using System.Collections.Generic;
using System.Threading;
using System.Web;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Taxonomy.Internal;

internal static class TaxonomyCacheHelpers
{
	private static ReaderWriterLock taxonomyCacheLock;

	private static Dictionary<Guid, TaxonomyCache> caches;

	private static bool usingForegroundFlushing;

	private static Thread backgroundThread;

	private static ReaderWriterLock threadInitializationLock;

	private static int checkForChangesInterval;

	private static bool UsingForegroundFlushing => usingForegroundFlushing;

	static TaxonomyCacheHelpers()
	{
		taxonomyCacheLock = new ReaderWriterLock();
		caches = new Dictionary<Guid, TaxonomyCache>();
		threadInitializationLock = new ReaderWriterLock();
		checkForChangesInterval = 1000;
		try
		{
			bool? flag = null;
			SPServer local = SPServer.Local;
			if ((SPPersistedObject)(object)local != (SPPersistedObject)null)
			{
				flag = (bool?)((SPPersistedObject)local).Properties["TaxonomyMinDbForegroundFlushing"];
			}
			if (flag.HasValue)
			{
				usingForegroundFlushing = flag.Value;
				ULS.SendTraceTag(7915659u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "TaxonomyCacheHelpers initialized with UsingForegroundFlushing={0} based on SPServer key", usingForegroundFlushing);
			}
			else
			{
				usingForegroundFlushing = VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.TaxonomyMinDbForegroundFlushing);
				ULS.SendTraceTag(7915660u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "TaxonomyCacheHelpers initialized with UsingForegroundFlushing={0} based on flight", usingForegroundFlushing);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(7915661u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "TaxonomyCacheHelpers failed to query UsingForegroundFlushing: {0}", ex);
			usingForegroundFlushing = false;
		}
	}

	internal static TaxonomyCache GetCache(TermStore termStore)
	{
		CommonUtilities.ConfirmNotNull(termStore, "termStore");
		taxonomyCacheLock.AcquireReaderLock(-1);
		TaxonomyCache value = null;
		try
		{
			caches.TryGetValue(termStore.SharedServiceId, out value);
		}
		finally
		{
			taxonomyCacheLock.ReleaseReaderLock();
		}
		if (value == null)
		{
			taxonomyCacheLock.AcquireWriterLock(-1);
			try
			{
				caches.TryGetValue(termStore.SharedServiceId, out value);
				if (value == null)
				{
					if (UsingForegroundFlushing)
					{
						ULS.SendTraceTag(7915662u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "Constructing a ForegroundFlushingTaxonomyCache for SharedServiceId={0}", termStore.SharedServiceId);
						value = new ForegroundFlushingTaxonomyCache(termStore.SharedServiceId);
						ULS.SendTraceTag(7915663u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "End of the construction of ForegroundFlushingTaxonomyCache.");
					}
					else
					{
						ULS.SendTraceTag(825517689u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "Constructing a BackgroundFlushingTaxonomyCache for SharedServiceId={0}", termStore.SharedServiceId);
						value = new BackgroundFlushingTaxonomyCache(termStore.SharedServiceId);
						ULS.SendTraceTag(825517690u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "End of the construction of BackgroundFlushingTaxonomyCache.");
					}
					caches[termStore.SharedServiceId] = value;
				}
			}
			finally
			{
				taxonomyCacheLock.ReleaseWriterLock();
			}
		}
		return value;
	}

	internal static UpdateToken GetUpdateTokenForTermSet(Guid sharedServiceId, Guid partitionId, Guid termSetId)
	{
		TaxonomyCache value = null;
		taxonomyCacheLock.AcquireReaderLock(-1);
		try
		{
			caches.TryGetValue(sharedServiceId, out value);
		}
		finally
		{
			taxonomyCacheLock.ReleaseReaderLock();
		}
		return value?.GetUpdateTokenForTermSet(partitionId, termSetId) ?? TaxonomyCache.UnknownStateUpdateToken;
	}

	private static void LoopForChanges()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected O, but got Unknown
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Expected O, but got Unknown
			bool flag = true;
			while (flag)
			{
				ULS.CorrelationStart();
				Thread.Sleep(checkForChangesInterval);
				SPTaskUsageMonitoredScope val = new SPTaskUsageMonitoredScope((SPDiagnosticsState)null, "TaxonomyCache LoopForChanges Scope");
				try
				{
					Dictionary<Guid, TaxonomyCache> dictionary = new Dictionary<Guid, TaxonomyCache>(caches);
					foreach (TaxonomyCache value in dictionary.Values)
					{
						try
						{
							value.ProcessBackgroundChecks();
						}
						catch (Exception ex)
						{
							if (ex is ThreadAbortException)
							{
								flag = false;
							}
							ULS.SendTraceTag(1667314546u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Monitorable, "Error encountered in background cache check {0}.", ex.ToString());
						}
					}
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
				ULS.CorrelationEnd();
			}
		});
	}

	internal static void EnsureBackgroundThread()
	{
		if (backgroundThread != null)
		{
			return;
		}
		ULS.SendTraceTag(825517942u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Check if the Taxonomy cache background thread needs to be created");
		bool flag = HttpContext.Current != null;
		ThreadStart start = LoopForChanges;
		threadInitializationLock.AcquireWriterLock(-1);
		try
		{
			if (backgroundThread == null)
			{
				if (!flag)
				{
					checkForChangesInterval = 4200000;
				}
				backgroundThread = new Thread(start);
				backgroundThread.CurrentCulture = Thread.CurrentThread.CurrentCulture;
				backgroundThread.CurrentUICulture = Thread.CurrentThread.CurrentUICulture;
				backgroundThread.Priority = ThreadPriority.BelowNormal;
				backgroundThread.IsBackground = true;
				backgroundThread.Start();
				ULS.SendTraceTag(825517943u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "Taxonomy cache background thread is created");
			}
		}
		finally
		{
			threadInitializationLock.ReleaseWriterLock();
		}
	}
}
