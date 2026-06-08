using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Threading;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Taxonomy;
using Microsoft.SharePoint.Taxonomy.Internal;

namespace Microsoft.Office.Server.Search.Administration;

[Guid("ad18e25f-07ff-4b18-bb04-bc908153031f")]
[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class QueryClassificationDictionaryPushJobDefinition : SearchProxyJobDefinitionBase
{
	[Guid("10d18a89-9130-4d87-a72d-479c36ce5a13")]
	internal class QueryClassificationDictionaryPushSettings : SPPersistedObject
	{
		[Persisted]
		private long lastVerified;

		[Persisted]
		private long lastUpdated;

		[Persisted]
		public string LastError;

		[Persisted]
		public int PushedTerms;

		[Persisted]
		public int TotalKnownTerms;

		[Persisted]
		private int chunkSize;

		[Persisted]
		public long avgChunkProcessingTime;

		public DateTime LastVerified
		{
			get
			{
				return new DateTime(lastVerified);
			}
			set
			{
				lastVerified = value.Ticks;
			}
		}

		public DateTime LastUpdated
		{
			get
			{
				return new DateTime(lastUpdated);
			}
			set
			{
				lastUpdated = value.Ticks;
			}
		}

		public int ChunkSize
		{
			get
			{
				if (chunkSize != 0)
				{
					return chunkSize;
				}
				return 20;
			}
			set
			{
				chunkSize = value;
			}
		}

		public QueryClassificationDictionaryPushSettings(string name, SPPersistedObject parent, Guid id)
			: base(name, parent, id)
		{
		}

		public QueryClassificationDictionaryPushSettings()
		{
		}
	}

	private const string DictionaryName = "QueryClassificationDictionary";

	private static List<Guid> KnownSearchTaxonomyTermSets = new List<Guid>
	{
		new Guid("C866CA65-F095-4A16-9249-028D500F7703"),
		new Guid("D41A92EC-33DC-4720-BD03-3A00287653E4"),
		new Guid("22035077-2E30-450F-99AC-889A3BEC24D8"),
		new Guid("190A2C19-CB43-4B06-B5BB-DB50945AEFBF")
	};

	private string logPrefix;

	private string LogPrefix
	{
		get
		{
			if (string.IsNullOrEmpty(logPrefix))
			{
				logPrefix = string.Format(CultureInfo.InvariantCulture, "QueryClassificationDictionaryPushTimerJob({0}): ", new object[1] { ((SPPersistedObject)base.SearchApplicationProxy).Id });
			}
			return logPrefix;
		}
	}

	public override string Description => StringResourceManager.GetString(LocStringId.QueryClassificationDictionaryUpdateTimerJobDescription);

	private static void Do(Action action, TimeSpan retryInterval, int retryCount = 5)
	{
		Do(delegate
		{
			action();
			return (object)null;
		}, retryInterval, retryCount);
	}

	private static T Do<T>(Func<T> action, TimeSpan retryInterval, int retryCount = 5)
	{
		List<Exception> list = new List<Exception>();
		for (int i = 0; i < retryCount; i++)
		{
			try
			{
				if (i > 0)
				{
					Thread.Sleep(retryInterval);
				}
				return action();
			}
			catch (Exception item)
			{
				list.Add(item);
			}
		}
		throw new AggregateException(list);
	}

	private static IEnumerable<List<T>> Split<T>(List<T> source, int nSize = 20)
	{
		for (int i = 0; i < source.Count; i += nSize)
		{
			yield return source.GetRange(i, Math.Min(nSize, source.Count - i));
		}
	}

	public QueryClassificationDictionaryPushJobDefinition()
	{
	}

	public QueryClassificationDictionaryPushJobDefinition(SearchServiceApplicationProxy applicationProxy)
		: base(GetJobName(applicationProxy), GetJobTitle(applicationProxy), applicationProxy, (SPJobLockType)2)
	{
	}

	public static QueryClassificationDictionaryPushJobDefinition GetJob(SearchServiceApplicationProxy applicationProxy)
	{
		return SearchProxyJobDefinitionBase.GetJob<QueryClassificationDictionaryPushJobDefinition>(GetJobName(applicationProxy));
	}

	private static string GetJobName(SearchServiceApplicationProxy applicationProxy)
	{
		return string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetInvariantCultureString(LocStringId.QueryClassificationDictionaryUpdateTimerJobName), new object[1] { ((SPPersistedObject)applicationProxy).Id.ToString() });
	}

	private static string GetJobTitle(SearchServiceApplicationProxy applicationProxy)
	{
		return string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.QueryClassificationDictionaryUpdateTimerJobName), new object[1] { ((SPPersistedObject)applicationProxy).DisplayName });
	}

	private QueryClassificationDictionaryPushSettings GetSettings()
	{
		try
		{
			QueryClassificationDictionaryPushSettings queryClassificationDictionaryPushSettings = ((SPPersistedObject)base.SearchApplicationProxy).GetChild<QueryClassificationDictionaryPushSettings>(((SPPersistedObject)this).Name);
			if ((SPPersistedObject)(object)queryClassificationDictionaryPushSettings == (SPPersistedObject)null)
			{
				ULS.SendTraceTag(23377247u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Could not retrieve existing Query Classification settings, trying to create ...");
				queryClassificationDictionaryPushSettings = new QueryClassificationDictionaryPushSettings(((SPPersistedObject)this).Name, (SPPersistedObject)(object)base.SearchApplicationProxy, Guid.NewGuid());
				((SPPersistedObject)queryClassificationDictionaryPushSettings).Update();
			}
			return queryClassificationDictionaryPushSettings;
		}
		catch (Exception)
		{
			ULS.SendTraceTag(23377248u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Failed to create QueryClassificationDictionaryPushSettings");
			throw;
		}
	}

	public override void Delete()
	{
		if ((SPPersistedObject)(object)base.SearchApplicationProxy != (SPPersistedObject)null)
		{
			QueryClassificationDictionaryPushSettings child = ((SPPersistedObject)base.SearchApplicationProxy).GetChild<QueryClassificationDictionaryPushSettings>(((SPPersistedObject)this).Name);
			if ((SPPersistedObject)(object)child != (SPPersistedObject)null)
			{
				((SPPersistedObject)child).Delete();
				ULS.SendTraceTag(23377249u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Deleted persisted settings for the timer job QueryClassificationDictionaryPushJobDefinition.");
			}
		}
		((SPJobDefinition)this).Delete();
	}

	protected override void ExecuteTimerJob()
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0263: Unknown result type (might be due to invalid IL or missing references)
		//IL_026a: Expected O, but got Unknown
		if (!SearchTaxonomyStore.IsTaxonomyPushFeatureEnabled())
		{
			return;
		}
		if ((SPPersistedObject)(object)base.SearchApplicationProxy == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(23377250u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, LogPrefix + "SSA proxy was not found. Finish job.");
			return;
		}
		if ((int)((SPPersistedObject)base.SearchApplicationProxy).Status != 0)
		{
			ULSEvent.eventQueryClassificationTimerJobFailed.Send(ULS.LogSourceName, ((SPPersistedObject)base.SearchApplicationProxy).Id, "QueryClassificationDictionary", ULS.CorrelationGetVisibleID(), "Search application proxy status is not online.");
			return;
		}
		MetadataWebServiceApplicationProxy metadataWebServiceApplicationProxy = MetadataWebServiceApplicationProxy.GetProxies().FirstOrDefault((MetadataWebServiceApplicationProxy p) => (int)((SPPersistedObject)p).Status == 0);
		if ((SPPersistedObject)(object)metadataWebServiceApplicationProxy == (SPPersistedObject)null || (int)((SPPersistedObject)metadataWebServiceApplicationProxy).Status != 0)
		{
			ULSEvent.eventQueryClassificationTimerJobFailed.Send(ULS.LogSourceName, ((SPPersistedObject)base.SearchApplicationProxy).Id, "QueryClassificationDictionary", ULS.CorrelationGetVisibleID(), "QueryClassificationDictionaryPushTimerJob: Quitting timer job since Managed Metadata Service has not been provisioned or started");
			return;
		}
		if (!GetTermStoreAvailability())
		{
			ULSEvent.eventQueryClassificationTimerJobFailed.Send(ULS.LogSourceName, ((SPPersistedObject)base.SearchApplicationProxy).Id, "QueryClassificationDictionary", ULS.CorrelationGetVisibleID(), "Quitting timer job since TermStore is not online.");
			return;
		}
		QueryClassificationDictionaryPushSettings settings = GetSettings();
		try
		{
			ULS.SendTraceTag(23377251u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, LogPrefix + "Starting... SSA Proxy Name={0}, LastGetChanges={1}", ((SPPersistedObject)base.SearchApplicationProxy).DisplayName, settings.LastVerified);
			DateTime utcNow = DateTime.UtcNow;
			ULSEvent.eventQueryClassificationTimerJobStarted.Send(ULS.LogSourceName, ((SPPersistedObject)base.SearchApplicationProxy).Id);
			SearchTaxonomySets searchTaxonomySets = base.SearchApplicationProxy.GetSearchTaxonomySets();
			KnownSearchTaxonomyTermSets.ForEach(delegate(Guid term)
			{
				searchTaxonomySets.AddSharedTermSet(term);
			});
			ULS.SendTraceTag(23377280u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, LogPrefix + "taxonomy sets recevied: {0}", searchTaxonomySets.TotalCount);
			if (IsCompilationNeeded(metadataWebServiceApplicationProxy, searchTaxonomySets, settings))
			{
				ULS.SendTraceTag(23377281u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Pushing terms to Search");
				SPSiteSubscriptionCollection siteSubscriptions = SPFarm.Local.SiteSubscriptions;
				TaxonomyProxyAccess proxy = new TaxonomyProxyAccess(metadataWebServiceApplicationProxy);
				List<SearchTaxonomyUpdate> list = new List<SearchTaxonomyUpdate>();
				List<Guid> list2 = new List<Guid>();
				if (metadataWebServiceApplicationProxy.IsPartitioned)
				{
					foreach (SPSiteSubscription item in (SPBaseCollection)siteSubscriptions)
					{
						SPSiteSubscription val = item;
						Guid rawPartitionId = metadataWebServiceApplicationProxy.GetRawPartitionId(val);
						ULS.SendTraceTag(23377282u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.VerboseEx, LogPrefix + "SPSiteSupbsctiption: {0} => {1}", val.Id, rawPartitionId);
						list2.Add(rawPartitionId);
					}
				}
				if (!list2.Any())
				{
					list2.Add(Guid.Empty);
				}
				foreach (Guid partitionId in list2)
				{
					foreach (Guid termSetId in searchTaxonomySets.GetTermsSetIds(partitionId))
					{
						try
						{
							string text = Do(() => proxy.GetTermSetWithAllTerms(partitionId, termSetId, includeDeprecated: false, limitMembership: true), TimeSpan.FromSeconds(10.0));
							if (!string.IsNullOrEmpty(text))
							{
								list.Add(new SearchTaxonomyUpdate(partitionId, termSetId, text));
							}
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(23883862u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, LogPrefix + "Skipping SPSiteSupbsctiption: {0} failed to get TermSets {1}. Exception: {2}", partitionId, termSetId, ex);
						}
					}
				}
				ULS.SendTraceTag(23377283u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, LogPrefix + "Found {0} updates", list.Count);
				settings.TotalKnownTerms = list.Count;
				settings.PushedTerms = 0;
				IEnumerable<List<SearchTaxonomyUpdate>> enumerable = Split(list, settings.ChunkSize);
				List<TimeSpan> list3 = new List<TimeSpan>();
				TimeSpan retryTimout = TimeSpan.FromSeconds(10.0);
				foreach (List<SearchTaxonomyUpdate> chunk in enumerable)
				{
					DateTime utcNow2 = DateTime.UtcNow;
					Action action = delegate
					{
						base.SearchApplicationProxy.PushSearchTaxonomyUpdate(chunk);
					};
					Do(action, retryTimout);
					list3.Add(DateTime.UtcNow - utcNow2);
					settings.PushedTerms += chunk.Count;
				}
				settings.avgChunkProcessingTime = Convert.ToInt64((from m in list3
					where m < retryTimout
					select m.TotalMilliseconds).Average());
				settings.LastUpdated = DateTime.UtcNow;
			}
			else
			{
				ULS.SendTraceTag(23377284u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.VerboseEx, "NO changes were found. NOT pushing terms to Search.");
			}
			settings.LastVerified = utcNow;
			Do(delegate
			{
				base.SearchApplicationProxy.RemoveOldTaxonomyTerms();
			}, TimeSpan.FromSeconds(30.0));
			ULSEvent.eventQueryClassificationTimerJobCompleted.Send(ULS.LogSourceName, ((SPPersistedObject)base.SearchApplicationProxy).Id);
		}
		catch (Exception ex2)
		{
			settings.LastError = ex2.ToString();
			ULS.SendTraceTag(23377285u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, LogPrefix + "Exception occured: {0}", ex2);
		}
		((SPPersistedObject)settings).Update();
		ULS.SendTraceTag(23377286u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, LogPrefix + "Finished, Updated LastGetChanges={0}", settings.LastVerified);
	}

	private bool IsCompilationNeeded(MetadataWebServiceApplicationProxy proxy, SearchTaxonomySets searchTaxonomy, QueryClassificationDictionaryPushSettings settings)
	{
		if (DateTime.UtcNow - settings.LastUpdated > SearchTaxonomySets.TermRefreshTime)
		{
			return true;
		}
		if (searchTaxonomy.LastUseTime > settings.LastVerified)
		{
			ULS.SendTraceTag(23377287u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Detected changes in configuration at {0}. Compilation is needed.", searchTaxonomy.LastUseTime);
			return true;
		}
		ULS.SendTraceTag(23377288u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "No changes in configuration. timer job time: {0}, searchTaxonomy: {1}", settings.LastVerified.ToString(CultureInfo.InvariantCulture), searchTaxonomy.LastUseTime.ToString(CultureInfo.InvariantCulture));
		if (settings.LastVerified == DateTime.MinValue)
		{
			ULS.SendTraceTag(23377289u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "No successful completion has yet persisted. Compilation is needed.");
			return true;
		}
		bool flag = HadChangesInTaxonomy(proxy, settings, searchTaxonomy);
		if (flag)
		{
			ULS.SendTraceTag(23377290u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Detected changes in taxonomy. Compilation is needed.");
		}
		else
		{
			ULS.SendTraceTag(23377291u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "No changes in taxonomy. Compilation is NOT needed.");
		}
		return flag;
	}

	private bool HadChangesInTaxonomy(MetadataWebServiceApplicationProxy proxy, QueryClassificationDictionaryPushSettings settings, SearchTaxonomySets searchTaxonomy)
	{
		ULS.SendTraceTag(23377292u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Asking {0} for termsets changed since {1}...", ((SPPersistedObject)proxy).Name, settings.LastVerified);
		DataAccessManager dataAccessManager = new DataAccessManager(proxy, Guid.Empty);
		if (!proxy.GetIsServiceDataMapEnabled())
		{
			List<DataAccessManager.TermSetChange> changedTermSets = dataAccessManager.GetChangedTermSets(settings.LastVerified, null, null);
			ULS.SendTraceTag(23377293u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Received {0} records. Intersecting with termsets used for query classification...", changedTermSets.Count);
			return searchTaxonomy.ContainsAnyTermSetChange(changedTermSets);
		}
		bool foundChanges = false;
		SearchServiceApplication.ExecuteForEachTaxonomyDatabase(proxy, delegate(Guid databaseId)
		{
			ULS.SendTraceTag(23377294u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Querying database '{0}' for changed term sets since {1}", databaseId, settings.LastVerified);
			List<DataAccessManager.TermSetChange> changedTermSetsForDatabase = dataAccessManager.GetChangedTermSetsForDatabase(databaseId, settings.LastVerified, null, null);
			ULS.SendTraceTag(23377295u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Found {0} changed term sets in database '{1}'", changedTermSetsForDatabase.Count, databaseId);
			foundChanges = searchTaxonomy.ContainsAnyTermSetChange(changedTermSetsForDatabase);
			if (foundChanges)
			{
				ULS.SendTraceTag(23377296u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Found at least one changed query classification dictionary term sets in database {0}", databaseId);
			}
			else
			{
				ULS.SendTraceTag(23377297u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "No changed query classification dictionary term sets in database {0}", databaseId);
			}
			return !foundChanges;
		});
		return foundChanges;
	}

	protected override void SetSchedule()
	{
		((SPJobDefinition)this).Schedule = SPSchedule.FromString("every 30 minutes between 0 and 59");
		((SPPersistedObject)this).Update(true);
	}

	public static void EnsureJob(SearchServiceApplicationProxy applicationProxy)
	{
		SearchProxyJobDefinitionBase.EnsureSearchTimerJob(applicationProxy, GetJobName(applicationProxy), () => new QueryClassificationDictionaryPushJobDefinition(applicationProxy));
	}

	protected override void ReportError(string message, string stackTrace)
	{
		ULS.SendTraceTag(23377298u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Query Classification Dictionary Push timer job has failed. Timer job name: '{0}'. Error message: {1} Stack trace: {2}", ((SPPersistedObject)this).Name, message, stackTrace);
	}

	internal bool GetTermStoreAvailability()
	{
		SPAdministrationWebApplication local = SPAdministrationWebApplication.Local;
		if ((SPPersistedObject)(object)local == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(23377299u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Administration web application doesn't exist.");
		}
		else
		{
			SPSite val = ((SPWebApplication)local).Sites["/"];
			try
			{
				if (val != null)
				{
					TaxonomySession taxonomySession = new TaxonomySession(val);
					if (taxonomySession.OfflineTermStoreNames.Count > 0)
					{
						ULS.SendTraceTag(23377301u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "At least one TermStore is offline. TermStore: {0}", taxonomySession.OfflineTermStoreNames[0]);
						return false;
					}
					return true;
				}
				ULS.SendTraceTag(23377300u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "The central admin site does not exist.");
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		return false;
	}
}
