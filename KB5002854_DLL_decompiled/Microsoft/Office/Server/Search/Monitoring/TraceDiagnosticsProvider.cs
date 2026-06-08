using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Diagnostics.Events;
using System.Diagnostics.SFEvents;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Threading;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Query;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Monitoring;

[Guid("EEE6E445-463C-470A-A8D1-5ECB8367B983")]
[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class TraceDiagnosticsProvider : SPDiagnosticsProvider
{
	private const string SessionName = "OfficeSearchHealthSession";

	internal const string QueryTagsOrigin_Proxy = "Proxy";

	internal const string QueryTagsOrigin_OM = "OM";

	internal const string QueryTagsOrigin_IMS = "IMS";

	internal const string QueryHealthMonitoringLatencyTrendUseAggregation = "qhm_LatencyTrendUseAggregation";

	internal const string QueryHealthMonitoringLatencyTrendBucketMs = "qhm_LatencyTrendBucketMs";

	internal const string QueryHealthMonitoringLatencyTrendReportComponent = "qhm_LatencyTrendReportComponent";

	internal const string QueryHealthMonitoringBufferFlushThreshold = "qhm_BufferFlushThreshold";

	internal const string QueryHealthMonitoringAggregationIntervalMinutes = "qhm_AggregationIntervalMinutes";

	internal const string QueryHealthMonitoringAggregationFilters = "qhm_AggregationFilters";

	internal const string QueryHealthMonitoringMaxSizeMb = "qhm_MaxSizeMB";

	internal const string QueryHealthMonitoringRetentionPeriodDays = "qhm_RetentionPeriodDays";

	internal const string QueryHealthMonitoringPersistDiagnosticsCounters = "qhm_PersistDiagnosticsCounters";

	internal const string QueryHealthMonitoringSubFlowCategories = "qhm_SubFlowCategories";

	internal const string QueryHealthMonitoringOverallQueryLatencySuffix = "Overall";

	internal const string QueryHealthMonitoringQueryLatencyTrendSuffix = "Trend";

	internal const string QueryHealthMonitoringFederatedQueryLatencySuffix = "Flow";

	internal const string QueryHealthMonitoringSubFlowSuffix = "SubFlow";

	internal const string QueryHealthMonitoringIndexEngineQueryLatencySuffix = "IndexEngine";

	internal const string QueryHealthMonitoringQueryTagsSuffix = "QueryTags";

	internal const string QueryHealthMonitoringFeedRateSuffix = "FeedRate";

	internal const string QueryHealthMonitoringDiagnosticsCountersSuffix = "Counters";

	private const int SettingsUpdateTimeIntervalMinutes = 30;

	private readonly Guid SearchEtwProviderGuid = new Guid("C8263AFE-83A5-448C-878C-1E5F5D1C4252");

	private readonly Guid SfSearchEtwProviderGuid = new Guid("6aa8a41d-229d-42e8-a45e-49dd4f7f6e09");

	private static List<ITraceAggregator> aggregators = new List<ITraceAggregator>();

	private static readonly HashSet<Type> SfAggregatorTypes = new HashSet<Type>
	{
		typeof(FlowTraceAggregator),
		typeof(SubFlowTraceAggregator),
		typeof(IndexLookupQueryTraceAggregator),
		typeof(IndexEngineQueryTraceAggregator),
		typeof(FeedRateTraceAggregator),
		typeof(DictionaryDeploymentEventAggregator),
		typeof(WordBreakerMonitoringEventAggregator)
	};

	private static bool aggregatorsCreated = false;

	private static bool isListening = false;

	private static Dictionary<NGenWrapper<Guid>, NGenWrapper<bool>> verboseQueryMonitoringMap = new Dictionary<NGenWrapper<Guid>, NGenWrapper<bool>>();

	private static Dictionary<NGenWrapper<Guid>, NGenWrapper<bool>> verboseSubFlowTimingMap = new Dictionary<NGenWrapper<Guid>, NGenWrapper<bool>>();

	private static object verboseQueryMonitoringMapLock = new object();

	private static object verboseSubFlowTimingMapLock = new object();

	private DateTime m_lastFlushDurationWarningTime = DateTime.Now;

	internal static readonly string[] QueryHealthMonitoringConfigurableComponents = new string[6] { "Overall", "Trend", "Flow", "SubFlow", "IndexEngine", "Counters" };

	internal static readonly string[] QueryHealthMonitoringComponents = new string[7] { "Overall", "Trend", "Flow", "SubFlow", "IndexEngine", "QueryTags", "Counters" };

	private static Dictionary<Guid, Dictionary<string, QueryHealthMonitoringSettings>> settingsMap = new Dictionary<Guid, Dictionary<string, QueryHealthMonitoringSettings>>();

	private static object settingsMapLock = new object();

	private static DateTime lastSettingUpdateTime = DateTime.MinValue;

	private static ConcurrentDictionary<Guid, bool> persistDiagnosticsCountersMap = new ConcurrentDictionary<Guid, bool>();

	private static ConcurrentDictionary<Guid, HashSet<string>> querySubFlowLoggingMap = new ConcurrentDictionary<Guid, HashSet<string>>();

	private List<SPColumnDefinition> dummyColumns;

	public static string QueryHealthMonitoringVerbose => "qhm_VerboseMonitoring";

	public static string QueryHealthMonitoringVerboseFilterValues => "qhm_VerboseMonitoringFilterValues";

	public static string QueryHealthMonitoringVerboseLatencyThresholdMs => "qhm_VerboseLatencyThresholdMs";

	public override string TableName => "TraceDiagnosticsDummy";

	public override IList<SPColumnDefinition> Columns
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			if (dummyColumns == null)
			{
				dummyColumns = new List<SPColumnDefinition>();
				dummyColumns.Add(new SPColumnDefinition("dummy", SqlDbType.Int));
			}
			return dummyColumns;
		}
	}

	private static string JobName => "Search Health Monitoring - Trace Events";

	public TraceDiagnosticsProvider()
	{
		Init();
	}

	public TraceDiagnosticsProvider(string title, string name, string schedule, SPService service)
		: base(title, name, schedule, service, (SPJobLockType)0)
	{
		Init();
	}

	private void Init()
	{
		((SPDiagnosticsProvider)this).MaxTotalSizeInBytes = 12900000000L;
		((SPJobDefinition)this).IsDisabled = false;
	}

	public override void Sync()
	{
		if (!SPKillSwitch.IsActivated(new Guid("03714E4E-0D19-4025-BFA1-F694DFB1087B"), "5/24/2018", "SearchAnalytics_EnsureSearchObjectsCreated"))
		{
			((SPDiagnosticsProvider)this).Ensure();
		}
		ensureListening();
		foreach (SearchServiceApplication activeSearchServiceApplication in getActiveSearchServiceApplications())
		{
			lock (verboseQueryMonitoringMapLock)
			{
				verboseQueryMonitoringMap[((SPPersistedObject)activeSearchServiceApplication).Id] = activeSearchServiceApplication.VerboseQueryMonitoring;
			}
			lock (verboseSubFlowTimingMapLock)
			{
				Guid guid = new Guid(activeSearchServiceApplication.ApplicationName);
				verboseSubFlowTimingMap[guid] = activeSearchServiceApplication.VerboseSubFlowTiming;
			}
		}
		if (SyncAggregatorSettings())
		{
			foreach (ITraceAggregator aggregator in aggregators)
			{
				aggregator.UpdateSettings((ILoggingProvider)(object)this);
			}
		}
		if (aggregators == null)
		{
			return;
		}
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Start();
		foreach (ITraceAggregator aggregator2 in aggregators)
		{
			try
			{
				aggregator2.Flush((ILoggingProvider)(object)this);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1644381u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Trace aggregator enountered an exception while attempting to flush data: {0}", ex.ToString());
			}
		}
		stopwatch.Stop();
		if (stopwatch.ElapsedMilliseconds > 120000)
		{
			DateTime now = DateTime.Now;
			TimeSpan timeSpan = TimeSpan.FromMinutes(10.0);
			if (now.Subtract(m_lastFlushDurationWarningTime) > timeSpan)
			{
				ULS.SendTraceTag(906386u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, $"TraceDiagnosticsprovider Flush took too long - {stopwatch.ElapsedMilliseconds} ms. Consider turning off verbose monitoring to reduce amount of data to be persisted to the logging db");
			}
		}
	}

	internal static bool SyncAggregatorSettings()
	{
		DateTime now = DateTime.Now;
		lock (settingsMapLock)
		{
			if (now.Subtract(lastSettingUpdateTime).TotalMinutes < 30.0)
			{
				return false;
			}
		}
		try
		{
			foreach (SearchServiceApplication activeSearchServiceApplication in getActiveSearchServiceApplications())
			{
				ReadAggregatorSettings(activeSearchServiceApplication);
			}
			foreach (SearchServiceApplicationProxy searchServiceApplicationProxy in getSearchServiceApplicationProxies())
			{
				ReadAggregatorSettings(searchServiceApplicationProxy);
			}
			lock (settingsMapLock)
			{
				lastSettingUpdateTime = now;
			}
			return true;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1451401u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Exception when reading aggregator settings: {0}", ex.ToString());
			lock (settingsMapLock)
			{
				lastSettingUpdateTime = now.AddMinutes(-25.0);
			}
		}
		return false;
	}

	private static void ReadAggregatorSettings(SearchServiceApplication searchApp)
	{
		ReadAggregatorSettings(searchApp, ((SPPersistedObject)searchApp).Id);
		bool persistDiagnosticsCounters = (bool)searchApp.GetSetting(string.Format("Config:{0}", "qhm_PersistDiagnosticsCounters"));
		persistDiagnosticsCountersMap.AddOrUpdate(((SPPersistedObject)searchApp).Id, persistDiagnosticsCounters, (Guid key, bool oldValue) => persistDiagnosticsCounters);
		string text = (string)searchApp.GetSetting(string.Format("Config:{0}", "qhm_SubFlowCategories"));
		if (string.IsNullOrWhiteSpace(text))
		{
			return;
		}
		HashSet<string> subFlowSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		string[] array = text.Split(';');
		foreach (string text2 in array)
		{
			if (!string.IsNullOrWhiteSpace(text2))
			{
				subFlowSet.Add(text2);
			}
		}
		querySubFlowLoggingMap.AddOrUpdate(((SPPersistedObject)searchApp).Id, subFlowSet, (Guid key, HashSet<string> oldValue) => subFlowSet);
	}

	private static void ReadAggregatorSettings(SearchServiceApplicationProxy searchAppProxy)
	{
		ReadAggregatorSettings(searchAppProxy, ((SPPersistedObject)searchAppProxy).Id);
	}

	private static void ReadAggregatorSettings(ISearchHealthMonitoringServiceApplication searchApp, Guid id)
	{
		Dictionary<string, QueryHealthMonitoringSettings> queryHealthMonitoringSettingsForComponents = searchApp.GetQueryHealthMonitoringSettingsForComponents(QueryHealthMonitoringComponents);
		string[] queryHealthMonitoringComponents = QueryHealthMonitoringComponents;
		foreach (string text in queryHealthMonitoringComponents)
		{
			QueryHealthMonitoringSettings settings = queryHealthMonitoringSettingsForComponents[text];
			UpdateAggregatorSettings(id, text, settings);
		}
	}

	internal static void UpdateAggregatorSettings(Guid applicationId, string componentName, QueryHealthMonitoringSettings settings)
	{
		if (settings == null)
		{
			return;
		}
		lock (settingsMapLock)
		{
			if (!settingsMap.ContainsKey(applicationId))
			{
				settingsMap[applicationId] = new Dictionary<string, QueryHealthMonitoringSettings>();
			}
			settingsMap[applicationId][componentName] = settings;
		}
	}

	internal static QueryHealthMonitoringSettings GetAggregatorSettings(Guid applicationId, string componentName)
	{
		SyncAggregatorSettings();
		QueryHealthMonitoringSettings value = new QueryHealthMonitoringSettings();
		lock (settingsMapLock)
		{
			if (settingsMap.TryGetValue(applicationId, out var value2))
			{
				value2.TryGetValue(componentName, out value);
			}
		}
		return value;
	}

	internal static HashSet<string> GetSubFlowLoggingCategories(Guid applicationId)
	{
		if (!querySubFlowLoggingMap.TryGetValue(applicationId, out var value))
		{
			return null;
		}
		return value;
	}

	internal void UpdateServiceApplicationHealthStats()
	{
		new List<SearchServiceApplication>();
		foreach (SearchServiceApplication activeSearchServiceApplication in getActiveSearchServiceApplications())
		{
			DataAccess.GetApplicationHealth((ILoggingProvider)(object)this, ((SPPersistedObject)activeSearchServiceApplication).Id, out var queriesPerMinute, out var crawlDocsPerSecond);
			SearchServiceApplicationMonitoring monitoring = activeSearchServiceApplication.Monitoring;
			monitoring.QueriesPerMinute = queriesPerMinute;
			monitoring.CrawlDocumentsPerSecond = crawlDocsPerSecond;
			try
			{
				((SPPersistedObject)monitoring).Update();
			}
			catch (SPConcurrencyException)
			{
				ULS.SendTraceTag(1684830008u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Monitorable, "Skipping health stats update on SearchServiceApplication {0} because of a conflicting concurrency on the Monitoring object.", ((SPPersistedObject)activeSearchServiceApplication).Id);
			}
		}
	}

	public static bool IsVerboseQueryMonitoringEnabled(Guid applicationId)
	{
		bool result = false;
		lock (verboseQueryMonitoringMapLock)
		{
			if (verboseQueryMonitoringMap.ContainsKey(applicationId))
			{
				result = verboseQueryMonitoringMap[applicationId];
			}
		}
		return result;
	}

	public static bool AreDiagnosticCountersEnabled(Guid applicationId)
	{
		bool value = false;
		if (persistDiagnosticsCountersMap.TryGetValue(applicationId, out value))
		{
			return value;
		}
		return false;
	}

	public static bool IsVerboseSubFlowTimingEnabled(Guid applicationId)
	{
		bool result = false;
		lock (verboseSubFlowTimingMapLock)
		{
			if (verboseSubFlowTimingMap.ContainsKey(applicationId))
			{
				result = verboseSubFlowTimingMap[applicationId];
			}
		}
		return result;
	}

	internal static void ProvisionJob(SearchService searchService)
	{
		TraceDiagnosticsProvider jobDefinition = GetJobDefinition(searchService);
		if ((SPPersistedObject)(object)jobDefinition == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(1684830009u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Ensuring that an SPUsageApplication exists for TraceDiagnosticsProvider and Health Monitoring.");
			SPUsageService.EnsureApplication();
			jobDefinition = new TraceDiagnosticsProvider(StringResourceManager.GetString(LocStringId.TraceDiagnosticsProviderJob_Title), JobName, "every 1 minutes between 0 and 59", (SPService)(object)searchService);
			((SPPersistedObject)jobDefinition).Update(true);
			HealthStatUpdateJobDefinition.ProvisionJob(searchService);
		}
	}

	internal static void UnprovisionJob(SearchService searchService)
	{
		TraceDiagnosticsProvider jobDefinition = GetJobDefinition(searchService);
		if ((SPPersistedObject)(object)jobDefinition != (SPPersistedObject)null)
		{
			((SPPersistedObject)jobDefinition).Delete();
		}
	}

	private static TraceDiagnosticsProvider GetJobDefinition(SearchService searchService)
	{
		return ((SPPersistedObjectCollection<SPJobDefinition>)(object)((SPService)searchService).JobDefinitions).GetValue<TraceDiagnosticsProvider>(JobName);
	}

	public override void OnProvisioning()
	{
		((SPDiagnosticsProvider)this).OnProvisioning();
		ensureAggregatorsCreated();
		foreach (ITraceAggregator aggregator in aggregators)
		{
			aggregator.ProvisionSchema((ILoggingProvider)(object)this);
		}
		DataAccess.ProvisionGetCrawlPipeline((ILoggingProvider)(object)this);
		DataAccess.ProvisionGetCrawlProcessingPerActivity((ILoggingProvider)(object)this);
		DataAccess.ProvisionGetCrawlProcessingPerComponent((ILoggingProvider)(object)this);
		DataAccess.ProvisionGetCrawlLatency((ILoggingProvider)(object)this);
		DataAccess.ProvisionGetRepositoryTimePerCrawl((ILoggingProvider)(object)this);
		DataAccess.ProvisionGetHighPriorityTransactions((ILoggingProvider)(object)this);
		DataAccess.ProvisionGetCrawlLoad((ILoggingProvider)(object)this);
		DataAccess.ProvisionGetCrawlLatencySummary((ILoggingProvider)(object)this);
		DataAccess.ProvisionGetCrawlQueue((ILoggingProvider)(object)this);
		DataAccess.ProvisionGetCrawlRatePerContentSource((ILoggingProvider)(object)this);
		DataAccess.ProvisionGetCrawlRatePerContentSourceSummary((ILoggingProvider)(object)this);
		DataAccess.ProvisionGetCrawlRatePerType((ILoggingProvider)(object)this);
		DataAccess.ProvisionGetCrawlRatePerTypeSummary((ILoggingProvider)(object)this);
		DataAccess.ProvisionGetDocumentProcessingActivity((ILoggingProvider)(object)this);
		DataAccess.ProvisionGetQueryLatency((ILoggingProvider)(object)this);
		DataAccess.ProvisionGetQueryLatencyTrend((ILoggingProvider)(object)this);
		DataAccess.ProvisionGetRecentStats((ILoggingProvider)(object)this);
		DataAccess.ProvisionGetFederationQueryLatency((ILoggingProvider)(object)this);
		DataAccess.ProvisionGetSubFlowQueryLatency((ILoggingProvider)(object)this);
		DataAccess.ProvisionGetIndexEngineQueryLatency((ILoggingProvider)(object)this);
		DataAccess.ProvisionGetCrawlFreshness((ILoggingProvider)(object)this);
		DataAccess.ProvisionGetQueryTags((ILoggingProvider)(object)this);
		DataAccess.ProvisionGetDictionaryMonitoringPerFlowData((ILoggingProvider)(object)this);
		DataAccess.ProvisionGetDictionaryMonitoringLastRunData((ILoggingProvider)(object)this);
		DataAccess.ProvisionGetCPUUsage((ILoggingProvider)(object)this);
		DataAccess.ProvisionGetMemoryUsage((ILoggingProvider)(object)this);
		DataAccess.ProvisionGetCPUMemoryCombinedUsage((ILoggingProvider)(object)this);
		DataAccess.ProvisionGetCrawlFreshnessSummary((ILoggingProvider)(object)this);
	}

	private void ensureListening()
	{
		ensureAggregatorsCreated();
		lock (aggregators)
		{
			if (!isListening)
			{
				if (!ThreadPool.QueueUserWorkItem(delegate
				{
					//IL_0006: Unknown result type (might be due to invalid IL or missing references)
					//IL_000c: Expected O, but got Unknown
					//IL_0012: Unknown result type (might be due to invalid IL or missing references)
					//IL_0018: Expected O, but got Unknown
					//IL_0037: Unknown result type (might be due to invalid IL or missing references)
					//IL_003d: Expected O, but got Unknown
					//IL_003e: Unknown result type (might be due to invalid IL or missing references)
					//IL_0044: Expected O, but got Unknown
					try
					{
						TraceEventSession val = new TraceEventSession("OfficeSearchHealthSession", (string)null);
						try
						{
							ETWTraceEventSource val2 = new ETWTraceEventSource("OfficeSearchHealthSession", (TraceEventSourceType)2);
							val.EnableProvider(SearchEtwProviderGuid, 0, (TraceEventLevel)5);
							val.EnableProvider(SfSearchEtwProviderGuid, 0, (TraceEventLevel)5);
							MicrosoftSharePointProductsSharePointServerSearchTraceEventParser eventParser = new MicrosoftSharePointProductsSharePointServerSearchTraceEventParser((TraceEventSource)(object)val2);
							MicrosoftOfficeServerSearchTraceEventParser eventParser2 = new MicrosoftOfficeServerSearchTraceEventParser((TraceEventSource)(object)val2);
							foreach (ITraceAggregator aggregator in aggregators)
							{
								if (aggregator != null)
								{
									if (SfAggregatorTypes.Contains(aggregator.GetType()))
									{
										aggregator.SetEventParser((TraceEventParser)(object)eventParser2);
									}
									else
									{
										aggregator.SetEventParser((TraceEventParser)(object)eventParser);
									}
								}
							}
							try
							{
								((TraceEventDispatcher)val2).Process();
							}
							finally
							{
								lock (aggregators)
								{
									isListening = false;
								}
							}
						}
						finally
						{
							((IDisposable)val)?.Dispose();
						}
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(1684830256u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "An exception occurred on the TraceDiagnosticsProvider trace session listening thread: {0} {1}.", ex.Message, ex.StackTrace);
					}
				}))
				{
					throw new ApplicationException("Failed to start ETW listening thread");
				}
				isListening = true;
			}
		}
	}

	private void ensureAggregatorsCreated()
	{
		lock (aggregators)
		{
			if (!aggregatorsCreated)
			{
				List<ITraceAggregator> list = new List<ITraceAggregator>();
				QueryTagTraceAggregator queryTagTraceAggregator = new QueryTagTraceAggregator();
				list.Add(queryTagTraceAggregator);
				list.Add(new UIQueryTraceAggregator());
				list.Add(new UIQueryTraceAggregatorProxy(queryTagTraceAggregator));
				list.Add(new WebPartQueryTraceAggregator());
				list.Add(new WebPartQueryTraceAggregatorProxy());
				list.Add(new OMQueryTraceAggregator());
				list.Add(new OMQueryTraceAggregatorProxy(queryTagTraceAggregator));
				list.Add(new QueryErrorTraceAggregator());
				list.Add(new QueryErrorTraceAggregatorProxy());
				list.Add(new CrawlDocumentStatsTraceAggregator());
				list.Add(new CrawlProgressTraceAggregator());
				list.Add(new CrawlerHitTraceAggregator());
				list.Add(new FlowTraceAggregator(queryTagTraceAggregator));
				list.Add(new IndexLookupQueryTraceAggregator(queryTagTraceAggregator));
				list.Add(new IndexEngineQueryTraceAggregator(queryTagTraceAggregator));
				list.Add(new CrawlCurrentLoadTraceAggregator());
				list.Add(new SubFlowTraceAggregator(queryTagTraceAggregator));
				list.Add(new FeedRateTraceAggregator());
				list.Add(new DiagnosticsCounterTraceAggregator());
				list.Add(new DictionaryDeploymentEventAggregator());
				list.Add(new WordBreakerMonitoringEventAggregator());
				list.Add(new SystemMetricsTraceAggregator());
				aggregators = list;
				aggregatorsCreated = true;
			}
		}
	}

	internal static IEnumerable<SearchServiceApplication> getActiveSearchServiceApplications()
	{
		SearchService searchService = SearchService.GetService(SPFarm.Local);
		if ((SPPersistedObject)(object)searchService == (SPPersistedObject)null)
		{
			throw new InvalidOperationException(StringResourceManager.GetString(LocStringId.Administration_NoSearchService));
		}
		foreach (SPServiceApplication app in (SPPersistedObjectCollection<SPServiceApplication>)(object)searchService.SearchApplications)
		{
			SearchServiceApplication searchApp = app as SearchServiceApplication;
			if (!((SPPersistedObject)(object)searchApp == (SPPersistedObject)null))
			{
				yield return searchApp;
			}
		}
	}

	internal static IEnumerable<SearchServiceApplicationProxy> getSearchServiceApplicationProxies()
	{
		SPFarm farm = SPFarm.Local;
		if (!((SPPersistedObject)(object)farm != (SPPersistedObject)null))
		{
			yield break;
		}
		SearchQueryAndSiteSettingsServiceProxy webServiceProxy = ((SPPersistedObjectCollection<SPServiceProxy>)(object)farm.ServiceProxies).GetValue<SearchQueryAndSiteSettingsServiceProxy>();
		if (!((SPPersistedObject)(object)webServiceProxy != (SPPersistedObject)null))
		{
			yield break;
		}
		foreach (SPServiceApplicationProxy appProxy in (SPPersistedObjectCollection<SPServiceApplicationProxy>)(object)((SPServiceProxy)webServiceProxy).ApplicationProxies)
		{
			yield return appProxy as SearchServiceApplicationProxy;
		}
	}
}
