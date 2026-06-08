using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Text;
using System.Threading;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Taxonomy.Internal;

namespace Microsoft.SharePoint.Taxonomy;

[Guid("851F7E4C-B5E2-4376-8D2B-FC1B240A79CD")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class UpdateHiddenListJobDefinition : SPJobDefinition
{
	private const int PARTITION = 0;

	private const int SITE = 1;

	private const int TERMSET = 2;

	private const int SETTINGS = 3;

	internal const string PROPERTY_BAG_TIMESTAMP_KEY = "TimeOfLastTaxonomyUpdate";

	internal const string PROPERTY_BAG_TIMESTAMP_MILLISECONDS_KEY = "TimeOfLastTaxonomyUpdateMilliseconds";

	internal const string PROPERTY_BAG_EXTENSION_TIMESTAMP_KEY = "TimeOfLastTaxonomyExtensionUpdate-";

	private const int BATCH_SIZE = 100;

	private const int V_MAX_VALUES_CHILDREN = 50;

	private const int V_MAX_QUERY_DEPTH = 150;

	private List<int> listItemIdsForCatalogPush;

	private TermStore termStore;

	private Guid termGuid;

	private Guid termSetGuid;

	private SPListItem[] batchTermSetItems;

	private SPListItem[] batchKeywordItems;

	private Dictionary<Guid, List<Guid>> termSetGuids;

	private Guid[] keywordGuids;

	private int termSetIndex;

	private int keywordIndex;

	private Dictionary<Guid, Tuple<SPContentDatabase, DateTime>> contentDatabaseLastUpdateTimes = new Dictionary<Guid, Tuple<SPContentDatabase, DateTime>>();

	private static readonly Guid KeywordTermSetId = Guid.Empty;

	public override string DisplayName => Resources.GetString("TaxonomyTimerJobName");

	public override bool EnableBackup => true;

	public override string Description => Resources.GetString("UpdateHiddenListTimerJob_Description");

	public UpdateHiddenListJobDefinition()
	{
	}

	public UpdateHiddenListJobDefinition(string name, SPWebApplication spWebApp, SPServer spServer, SPJobLockType lockType)
		: base(name, spWebApp, spServer, lockType)
	{
	}//IL_000f: Unknown result type (might be due to invalid IL or missing references)


	public UpdateHiddenListJobDefinition(string name, SPService spService, SPServer spServer, SPJobLockType lockType)
		: base(name, spService, spServer, lockType)
	{
	}//IL_000f: Unknown result type (might be due to invalid IL or missing references)


	public override void Execute(Guid targetInstanceId)
	{
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Invalid comparison between Unknown and I4
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("UpdateHiddenListJobDefinition.Execute", TaggingUtilities.ReserveTag(7693065u), TaggingUtilities.ReserveTag(7693066u), TaggingUtilities.ReserveTag(7693067u), (SPLogType)0);
		try
		{
			SPServiceContext context = SPServiceContext.GetContext(((SPJobDefinition)this).WebApplication.Sites[0]);
			MetadataWebServiceApplicationProxy.EnsureHubTimerJob(context);
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(7693068u), string.Format(CultureInfo.InvariantCulture, "Exception occured while updating the metadata hub timer job: {0}", new object[1] { ex }));
		}
		try
		{
			EnsureHiddenListFullSyncTimerJob(((SPJobDefinition)this).WebApplication);
			if ((int)((SPPersistedObject)((SPJobDefinition)this).WebApplication).Status == 2 || ((SPBaseCollection)((SPJobDefinition)this).WebApplication.Sites).Count == 0)
			{
				return;
			}
			ULS.SendTraceTag(845376364u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "UpdateHiddenList timer job executing");
			SPServiceContext context2 = SPServiceContext.GetContext(((SPJobDefinition)this).WebApplication.Sites[0]);
			IEnumerable<SPServiceApplicationProxy> proxies = context2.GetProxies(typeof(MetadataWebServiceApplicationProxy));
			foreach (MetadataWebServiceApplicationProxy item in proxies)
			{
				ProcessProxy(item);
			}
			sPReliabilityMonitor.Success();
		}
		catch (Exception ex2)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(7693069u), string.Format(CultureInfo.InvariantCulture, "Exception occured while hidden list being updated: {0}", new object[1] { ex2 }));
		}
	}

	public static void EnsureHiddenListFullSyncTimerJob(SPWebApplication webApplication)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Expected O, but got Unknown
		ULS.SendTraceTag(1718969137u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Hidden list full sync timer job is being created and associated with the web application {0}.", ((SPPersistedObject)webApplication).Name);
		if ((SPPersistedObject)(object)webApplication != (SPPersistedObject)null)
		{
			HiddenListFullSyncJobDefinition value = ((SPPersistedObjectCollection<SPJobDefinition>)(object)webApplication.JobDefinitions).GetValue<HiddenListFullSyncJobDefinition>("HiddenListFullSyncTimerJob");
			if ((SPPersistedObject)(object)value == (SPPersistedObject)null)
			{
				value = new HiddenListFullSyncJobDefinition(webApplication);
				SPHourlySchedule val = new SPHourlySchedule();
				val.BeginMinute = 0;
				val.EndMinute = 59;
				((SPJobDefinition)value).Schedule = (SPSchedule)(object)val;
				((SPPersistedObject)value).Update();
				ULS.SendTraceTag(1718969138u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Hidden list full sync timer job is created and associated with the web application {0}.", ((SPPersistedObject)webApplication).Name);
			}
			else
			{
				ULS.SendTraceTag(1718969139u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Hidden list full sync timer job was not created and associated with the web application {0}.  jobDefinition was already set.", ((SPPersistedObject)webApplication).Name);
			}
		}
	}

	private DateTime GetLastServiceDatabaseUpdate(Guid allPartitionTermStoreId)
	{
		DateTime result = DateTime.MinValue;
		PersistedTimeStamp child = ((SPPersistedObject)((SPJobDefinition)this).WebApplication).GetChild<PersistedTimeStamp>("TimeOfLastTaxonomyUpdate" + allPartitionTermStoreId.ToString());
		if ((SPPersistedObject)(object)child != (SPPersistedObject)null)
		{
			result = child.LastUpdate;
		}
		return result;
	}

	private void SetLastServiceDatabaseUpdate(Guid allPartitionTermStoreId, DateTime lastUpdate)
	{
		PersistedTimeStamp persistedTimeStamp = ((SPPersistedObject)((SPJobDefinition)this).WebApplication).GetChild<PersistedTimeStamp>("TimeOfLastTaxonomyUpdate" + allPartitionTermStoreId.ToString());
		if ((SPPersistedObject)(object)persistedTimeStamp == (SPPersistedObject)null)
		{
			persistedTimeStamp = new PersistedTimeStamp("TimeOfLastTaxonomyUpdate" + allPartitionTermStoreId.ToString(), (SPPersistedObject)(object)((SPJobDefinition)this).WebApplication, Guid.NewGuid());
		}
		persistedTimeStamp.LastUpdate = lastUpdate;
		((SPPersistedObject)persistedTimeStamp).Update();
	}

	private static DateTime GetLastContentDatabaseUpdate(Guid proxyId, SPContentDatabase contentDatabase)
	{
		DateTime result = DateTime.MinValue;
		PersistedTimeStamp child = ((SPPersistedObject)contentDatabase).GetChild<PersistedTimeStamp>("TimeOfLastTaxonomyExtensionUpdate-" + proxyId.ToString());
		if ((SPPersistedObject)(object)child != (SPPersistedObject)null)
		{
			result = child.LastUpdate;
		}
		return result;
	}

	private static void SetLastContentDatabaseUpdate(Guid proxyId, SPContentDatabase contentDatabase, DateTime lastUpdate)
	{
		PersistedTimeStamp persistedTimeStamp = ((SPPersistedObject)contentDatabase).GetChild<PersistedTimeStamp>("TimeOfLastTaxonomyExtensionUpdate-" + proxyId.ToString());
		if ((SPPersistedObject)(object)persistedTimeStamp == (SPPersistedObject)null)
		{
			persistedTimeStamp = new PersistedTimeStamp("TimeOfLastTaxonomyExtensionUpdate-" + proxyId.ToString(), (SPPersistedObject)(object)contentDatabase, Guid.NewGuid());
		}
		persistedTimeStamp.LastUpdate = lastUpdate;
		((SPPersistedObject)persistedTimeStamp).Update();
	}

	private SPChangeToken GetChangeToken(SPContentDatabase contentDB, Guid allPartitionTermStoreId)
	{
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Expected O, but got Unknown
		SPChangeToken result = null;
		if ((SPPersistedObject)(object)((SPJobDefinition)this).WebApplication != (SPPersistedObject)null && (SPPersistedObject)(object)contentDB != (SPPersistedObject)null)
		{
			string text = SPJobStateManager.ReadToken(contentDB, "TAX_TimeOfLastTaxonomyUpdate" + allPartitionTermStoreId.ToString());
			if (string.IsNullOrEmpty(text))
			{
				PersistedChangeToken child = ((SPPersistedObject)((SPJobDefinition)this).WebApplication).GetChild<PersistedChangeToken>(string.Concat(((SPPersistedObject)contentDB).Id, "TimeOfLastTaxonomyUpdate", allPartitionTermStoreId.ToString()));
				if ((SPPersistedObject)(object)child != (SPPersistedObject)null)
				{
					text = child.ChangeToken;
				}
			}
			if (!string.IsNullOrEmpty(text))
			{
				result = new SPChangeToken(text);
			}
		}
		return result;
	}

	private static void SetChangeToken(SPContentDatabase contentDB, Guid allPartitionTermStoreId, string value)
	{
		SPJobStateManager.WriteToken(contentDB, "TAX_TimeOfLastTaxonomyUpdate" + allPartitionTermStoreId.ToString(), value);
	}

	private static DateTime GetLatestChangedTime(DateTime currentLatest, List<DictionaryEntry> changes)
	{
		if (changes != null)
		{
			foreach (DictionaryEntry change in changes)
			{
				if (change.Value is ChangedItem changedItem && changedItem.ChangedTime > currentLatest)
				{
					currentLatest = changedItem.ChangedTime;
				}
			}
		}
		return currentLatest;
	}

	private static List<DictionaryEntry> GetChanges(MetadataWebServiceApplicationProxy proxy, DateTime sinceTime, Guid webAppId, out DateTime lastStoreChangeTime)
	{
		DataAccessManager dataAccessManager = new DataAccessManager(proxy, Guid.Empty);
		lastStoreChangeTime = dataAccessManager.GetChangeTime(null, null);
		List<DictionaryEntry> changesForListSync = dataAccessManager.GetChangesForListSync(sinceTime, webAppId);
		if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.UpdateHiddenListTimeStamps))
		{
			lastStoreChangeTime = GetLatestChangedTime(lastStoreChangeTime, changesForListSync);
		}
		return changesForListSync;
	}

	private static List<DictionaryEntry> GetChangesForDatabase(SPContentDatabase database, MetadataWebServiceApplicationProxy proxy, DateTime sinceTime, Guid webAppId, out DateTime lastStoreChangeTime)
	{
		DataAccessManager dataAccessManager = new DataAccessManager(proxy, Guid.Empty);
		lastStoreChangeTime = dataAccessManager.GetChangeTimeForDatabase(((SPPersistedObject)database).Id, null, null);
		List<DictionaryEntry> changesForListSyncForDatabase = dataAccessManager.GetChangesForListSyncForDatabase(((SPPersistedObject)database).Id, sinceTime, webAppId);
		if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.UpdateHiddenListTimeStamps))
		{
			lastStoreChangeTime = GetLatestChangedTime(lastStoreChangeTime, changesForListSyncForDatabase);
		}
		return changesForListSyncForDatabase;
	}

	private void CheckForSiteRestore(MetadataWebServiceApplicationProxy proxy, Guid allPartitionTermStoreId, out Dictionary<SPContentDatabase, string> databaseChangeTokens)
	{
		//IL_0127: Expected O, but got Unknown
		//IL_00b8: Expected O, but got Unknown
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Expected O, but got Unknown
		//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c8: Expected O, but got Unknown
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Expected O, but got Unknown
		List<Guid> list = new List<Guid>();
		databaseChangeTokens = new Dictionary<SPContentDatabase, string>();
		ULS.SendTraceTag(1668112946u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Checking for restored site collection in web app {0} for term store {1} in UpdateHiddenList timer job", ((SPPersistedObject)((SPJobDefinition)this).WebApplication).Id, ((SPPersistedObject)proxy).Name);
		foreach (SPContentDatabase contentDatabase in ((SPJobDefinition)this).WebApplication.ContentDatabases)
		{
			try
			{
				SPChangeToken changeToken = GetChangeToken(contentDatabase, allPartitionTermStoreId);
				SPChangeQuery val = new SPChangeQuery(false, false);
				val.Restore = true;
				val.Site = true;
				val.ChangeTokenEnd = contentDatabase.CurrentChangeToken;
				if (changeToken != (SPChangeToken)null)
				{
					val.ChangeTokenStart = changeToken;
				}
				SPChangeCollection val2 = null;
				try
				{
					val2 = contentDatabase.GetChanges(val);
				}
				catch (SPException ex)
				{
					SPException ex2 = ex;
					ULS.SendTraceTag(1673280u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Failed to get changes in content db {0} web app {1} for term store {2} in UpdateHiddenList timer job.", ((SPPersistedObject)contentDatabase).Id, ((SPPersistedObject)((SPJobDefinition)this).WebApplication).Id, ((SPPersistedObject)proxy).Name);
					if (ex2.ErrorCode == 188)
					{
						val.ChangeTokenStart = null;
						try
						{
							val2 = contentDatabase.GetChanges(val);
							goto end_IL_00b6;
						}
						catch (SPException ex3)
						{
							SPException ex4 = ex3;
							if (ex4.ErrorCode == 188)
							{
								ULS.SendTraceTag(1673281u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Failed to get changes in content db {0} web app {1} for term store {2} in UpdateHiddenList timer job after clearing out change token.  No changes exist - skipping Content DB.", ((SPPersistedObject)contentDatabase).Id, ((SPPersistedObject)((SPJobDefinition)this).WebApplication).Id, ((SPPersistedObject)proxy).Name);
								continue;
							}
							throw;
						}
					}
					throw;
					end_IL_00b6:;
				}
				foreach (SPChange item in (SPBaseCollection)val2)
				{
					SPChange val3 = item;
					SPChangeSite val4 = (SPChangeSite)(object)((val3 is SPChangeSite) ? val3 : null);
					if (val4 != null && ((SPChange)val4).SiteId != Guid.Empty)
					{
						list.Add(((SPChange)val4).SiteId);
						ULS.SendTraceTag(1668112947u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Found change log for restored site collection {0} in web app {1} for term store {2} in UpdateHiddenList timer job", ((SPChange)val4).SiteId, ((SPPersistedObject)((SPJobDefinition)this).WebApplication).Id, ((SPPersistedObject)proxy).Name);
					}
				}
				databaseChangeTokens[contentDatabase] = ((object)val.ChangeTokenEnd).ToString();
			}
			catch (Exception ex5)
			{
				ULS.SendExceptionTag(1673282u, ULSCat.msoulscat_OSRV_Taxonomy, ex5, "Failed to get restore event for content db {0}.  Skipping", ((SPPersistedObject)contentDatabase).Id);
			}
		}
		foreach (Guid item2 in list)
		{
			try
			{
				SPSite val5 = new SPSite(item2);
				try
				{
					ULS.SendTraceTag(1668112948u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Full hidden list sync starting on site {0} in web app {1} for term store {2} in UpdateHiddenList timer job", val5.Url, ((SPPersistedObject)((SPJobDefinition)this).WebApplication).Id, ((SPPersistedObject)proxy).Name);
					if (val5.SiteSubscription == null && proxy.GetIsServiceApplicationPartitioned())
					{
						ULS.SendTraceTag(1668112949u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Not syncing on site {0} in web app {1} for term store {2} in UpdateHiddenList timer job.  Proxy is partitioned, site is not.", val5.Url, ((SPPersistedObject)((SPJobDefinition)this).WebApplication).Id, ((SPPersistedObject)proxy).Name);
					}
					else
					{
						TermStore termStore = new TermStore(proxy, val5);
						termStore.UpdateUsedTermsOnSite(val5);
					}
					ULS.SendTraceTag(1668112950u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Full hidden list sync completed on site {0} in web app {1} for term store {2} in UpdateHiddenList timer job", val5.Url, ((SPPersistedObject)((SPJobDefinition)this).WebApplication).Id, ((SPPersistedObject)proxy).Name);
				}
				finally
				{
					((IDisposable)val5)?.Dispose();
				}
			}
			catch (FileNotFoundException)
			{
				ULS.SendTraceTag(1668112951u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Could not find site ID {0} in web app {1} for term store {2} while updating taxonomy lists", item2, ((SPPersistedObject)((SPJobDefinition)this).WebApplication).Id, ((SPPersistedObject)proxy).Name);
			}
			catch (Exception ex7)
			{
				ULS.SendTraceTag(1668112952u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Error encountered while updating site ID {0} in web app {1} for Term Store {2}.  Error was {3}", item2, ((SPPersistedObject)((SPJobDefinition)this).WebApplication).Id, ((SPPersistedObject)proxy).Name, ex7.ToString());
			}
		}
	}

	private void GetTermstoreChanges(MetadataWebServiceApplicationProxy proxy, Guid allPartitionTermStoreId, out Dictionary<Guid, Dictionary<Guid, Dictionary<Guid, Dictionary<Guid, bool>>>> partitionToSiteToTermSetToTermMappings, out DateTime previousUpdate, out DateTime currentUpdate)
	{
		partitionToSiteToTermSetToTermMappings = new Dictionary<Guid, Dictionary<Guid, Dictionary<Guid, Dictionary<Guid, bool>>>>();
		DateTime dateTime = (previousUpdate = GetLastServiceDatabaseUpdate(allPartitionTermStoreId));
		if (dateTime == DateTime.MinValue)
		{
			dateTime = DateTime.UtcNow.AddDays(-1.0);
		}
		DateTime lastStoreChangeTime;
		List<DictionaryEntry> changes = GetChanges(proxy, dateTime, ((SPPersistedObject)((SPJobDefinition)this).WebApplication).Id, out lastStoreChangeTime);
		bool flag = VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.UpdateHiddenListTimeStamps);
		if (flag)
		{
			currentUpdate = lastStoreChangeTime;
		}
		else
		{
			currentUpdate = DateTime.MinValue;
		}
		if (proxy.GetIsServiceDataMapEnabled())
		{
			foreach (SPContentDatabase item in SPServiceDataMap.GetAllServiceDataDsn((ServiceExtensionType)64, (ServiceExtensionOption)0))
			{
				ULS.SendTraceTag(7201417u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Content database {0} is a taxonomy mapped database. Adding to mapped database set.", ((SPPersistedObject)item).Id);
				using (SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("QueryChangesInTaxonomyExtension", TaggingUtilities.ReserveTag(7201418u), TaggingUtilities.ReserveTag(7201419u), TaggingUtilities.ReserveTag(7201420u), (SPLogType)0))
				{
					try
					{
						DateTime dateTime2 = GetLastContentDatabaseUpdate(((SPPersistedObject)proxy).Id, item);
						DateTime dateTime3 = dateTime2;
						if (dateTime2 == DateTime.MinValue)
						{
							dateTime2 = DateTime.UtcNow.AddDays(-1.0);
						}
						DateTime lastStoreChangeTime2;
						List<DictionaryEntry> changesForDatabase = GetChangesForDatabase(item, proxy, dateTime2, ((SPPersistedObject)((SPJobDefinition)this).WebApplication).Id, out lastStoreChangeTime2);
						if ((!flag) ? (changesForDatabase.Count > 0) : (lastStoreChangeTime2 > dateTime3))
						{
							contentDatabaseLastUpdateTimes.Add(((SPPersistedObject)item).Id, new Tuple<SPContentDatabase, DateTime>(item, lastStoreChangeTime2));
						}
						changes.AddRange(changesForDatabase);
						sPReliabilityMonitor.Success();
					}
					catch (Exception ex)
					{
						contentDatabaseLastUpdateTimes.Remove(((SPPersistedObject)item).Id);
						ULS.SendExceptionTag(7201421u, ULSCat.msoulscat_OSRV_Taxonomy, ex, "UpdateHiddenListJob: Error getting taxonomy changes in content database {0}. Database will be skipped.", ((SPPersistedObject)item).Id);
						sPReliabilityMonitor.UnexpectedFailure(ex);
					}
				}
				using SPReliabilityMonitor sPReliabilityMonitor2 = new SPReliabilityMonitor("CleanupChangesInTaxonomyExtension", TaggingUtilities.ReserveTag(7201422u), TaggingUtilities.ReserveTag(7201423u), TaggingUtilities.ReserveTag(7201424u), (SPLogType)0);
				try
				{
					CleanUpECMChangeLogInContentDatabase(proxy, ((SPPersistedObject)item).Id);
					sPReliabilityMonitor2.Success();
				}
				catch (Exception ex2)
				{
					ULS.SendExceptionTag(7201425u, ULSCat.msoulscat_OSRV_Taxonomy, ex2, "UpdateHiddenListJob: Error cleaning up taxonomy changes in content database {0}. Database will be skipped.", ((SPPersistedObject)item).Id);
					sPReliabilityMonitor2.UnexpectedFailure(ex2);
				}
			}
		}
		Guid guid = Guid.NewGuid();
		Guid guid2 = Guid.NewGuid();
		Dictionary<Guid, Dictionary<Guid, Dictionary<Guid, bool>>> dictionary = null;
		Dictionary<Guid, Dictionary<Guid, bool>> dictionary2 = null;
		Dictionary<Guid, bool> dictionary3 = null;
		foreach (DictionaryEntry item2 in changes)
		{
			ChangedTerm changedTerm = item2.Value as ChangedTerm;
			ChangedItem changedItem = item2.Value as ChangedItem;
			if (changedTerm == null)
			{
				continue;
			}
			ULS.SendTraceTag(1731358569u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Found change term of {0} value {1}", changes.Count, changedTerm.Id.ToString());
			string[] array = item2.Key.ToString().Split('|');
			Guid guid3 = new Guid(array[0]);
			if (guid3 != guid)
			{
				if (partitionToSiteToTermSetToTermMappings.ContainsKey(guid3))
				{
					dictionary = partitionToSiteToTermSetToTermMappings[guid3];
				}
				else
				{
					ULS.SendTraceTag(1731358570u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Creating new partition map for partition {0}.", guid3.ToString());
					dictionary = new Dictionary<Guid, Dictionary<Guid, Dictionary<Guid, bool>>>();
					partitionToSiteToTermSetToTermMappings.Add(guid3, dictionary);
				}
			}
			guid = guid3;
			Guid guid4 = new Guid(array[1]);
			if (guid4 != guid2)
			{
				if (dictionary.ContainsKey(guid4))
				{
					dictionary2 = dictionary[guid4];
				}
				else
				{
					ULS.SendTraceTag(1731358571u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Creating new Site map for partition {0}, Site {1}.", guid3.ToString(), guid4.ToString());
					dictionary2 = new Dictionary<Guid, Dictionary<Guid, bool>>();
					dictionary.Add(guid4, dictionary2);
				}
			}
			guid2 = guid4;
			Guid key = new Guid(array[2]);
			if (dictionary2.ContainsKey(key))
			{
				dictionary3 = dictionary2[key];
			}
			else
			{
				ULS.SendTraceTag(1731358572u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Creating new termSet map for partition {0}, Site {1}, TermSet {2}.", guid3.ToString(), guid4.ToString(), key.ToString());
				dictionary3 = new Dictionary<Guid, bool>();
				dictionary2.Add(key, dictionary3);
			}
			ULS.SendTraceTag(1731358573u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Adding term for partition {0}, Site {1}, TermSet {2}, Term {3}.", guid3.ToString(), guid4.ToString(), key.ToString(), changedTerm.Id.ToString());
			dictionary3[changedTerm.Id] = true;
			if (!flag)
			{
				DateTime changedTime = changedItem.ChangedTime;
				if (changedTime > currentUpdate)
				{
					currentUpdate = changedTime;
				}
			}
		}
		if (!flag && lastStoreChangeTime > currentUpdate)
		{
			currentUpdate = lastStoreChangeTime;
		}
	}

	private static void CleanUpECMChangeLog(MetadataWebServiceApplicationProxy proxy)
	{
		ULS.SendTraceTag(5293954u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Calling CleanUpECMChangeLog");
		DataAccessManager dataAccessManager = new DataAccessManager(proxy, Guid.Empty);
		dataAccessManager.CleanUpECMChangeLog();
	}

	private void CleanUpECMChangeLogInContentDatabase(MetadataWebServiceApplicationProxy proxy, Guid contentDatabaseId)
	{
		ULS.SendTraceTag(7201426u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Calling CleanUpECMChangeLogForDatabase");
		DataAccessManager dataAccessManager = new DataAccessManager(proxy, Guid.Empty);
		dataAccessManager.CleanUpECMChangeLogForDatabase(contentDatabaseId);
	}

	private void ProcessProxy(MetadataWebServiceApplicationProxy proxy)
	{
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Expected O, but got Unknown
		termStore = null;
		int num = 0;
		Guid termStoreId;
		while (true)
		{
			try
			{
				PartitionSettings partitionSettings = proxy.ReadServiceApplicationSettings();
				termStoreId = partitionSettings.termStoreId;
			}
			catch (TimeoutException)
			{
				num = checked(num + 1);
				if (num >= 5)
				{
					ULS.SendTraceTag(7997120u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Gave up trying to access Managed Metadata service application proxy '{0}'", ((SPPersistedObject)proxy).Name);
					return;
				}
				ULS.SendTraceTag(2212509u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Monitorable, "Timed out trying to connect to Managed Metadata service application proxy '{0}'.  Retrying.", ((SPPersistedObject)proxy).Name);
				Thread.Sleep(20000);
				continue;
			}
			break;
		}
		Dictionary<SPContentDatabase, string> databaseChangeTokens = null;
		CheckForSiteRestore(proxy, termStoreId, out databaseChangeTokens);
		ULS.SendTraceTag(1668113202u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Checking for term store changes in web app {0} for Term Store {1} in UpdateHiddenList timer job", ((SPPersistedObject)((SPJobDefinition)this).WebApplication).Id, ((SPPersistedObject)proxy).Name);
		Dictionary<Guid, Dictionary<Guid, Dictionary<Guid, Dictionary<Guid, bool>>>> partitionToSiteToTermSetToTermMappings = null;
		GetTermstoreChanges(proxy, termStoreId, out partitionToSiteToTermSetToTermMappings, out var previousUpdate, out var currentUpdate);
		Dictionary<Guid, bool> dictionary = new Dictionary<Guid, bool>();
		if (partitionToSiteToTermSetToTermMappings.Count == 0 && (databaseChangeTokens == null || databaseChangeTokens.Count == 0))
		{
			CleanUpECMChangeLog(proxy);
			return;
		}
		foreach (KeyValuePair<Guid, Dictionary<Guid, Dictionary<Guid, Dictionary<Guid, bool>>>> item in partitionToSiteToTermSetToTermMappings)
		{
			termStore = null;
			foreach (KeyValuePair<Guid, Dictionary<Guid, Dictionary<Guid, bool>>> item2 in item.Value)
			{
				Guid key = item2.Key;
				if (!dictionary.ContainsKey(key))
				{
					try
					{
						SPSite val = new SPSite(key);
						try
						{
							listItemIdsForCatalogPush = new List<int>();
							SPList lookupList = TaxonomyField.GetLookupList(val);
							if (lookupList == null)
							{
								ULS.SendTraceTag(845376369u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Trying to update a site but the hidden list is null");
								continue;
							}
							if (val.SiteSubscription == null && proxy.GetIsServiceApplicationPartitioned())
							{
								break;
							}
							if (termStore == null)
							{
								termStore = new TermStore(proxy, val);
							}
							Dictionary<Guid, Dictionary<Guid, bool>> value = item2.Value;
							if (value != null)
							{
								foreach (Guid key2 in value.Keys)
								{
									try
									{
										ULS.SendTraceTag(845376368u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Hidden list is being updated for a site ID {0}", val.ID);
										bool isThrottled = lookupList.IsThrottled;
										List<string> list = BuildCamlQueries(value[key2], isThrottled);
										foreach (string item3 in list)
										{
											ULS.SendTraceTag(1731358574u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Search query is {0}", item3);
											UpdateSiteHiddenList(val, lookupList, item3, termStore);
										}
									}
									catch (Exception ex2)
									{
										ULS.SendTraceTag(1668113203u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Error updating site during taxonomy hidden list timer job.  Site - {0}, Proxy {1}, error {2}", val.Url, ((SPPersistedObject)proxy).Name, ex2.ToString());
									}
								}
							}
							TaxonomyField.UpdateCatalogListItems(val, listItemIdsForCatalogPush);
							goto IL_035c;
						}
						finally
						{
							((IDisposable)val)?.Dispose();
						}
					}
					catch (Exception ex3)
					{
						ULS.SendTraceTag(1107537u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "Error updating site during taxonomy hidden list timer job.  Site - {0}, Proxy {1}, error {2}.  This may be expected if the site has been deleted.", key, ((SPPersistedObject)proxy).Name, ex3.ToString());
						goto IL_035c;
					}
				}
				goto IL_035c;
				IL_035c:
				termStore = null;
			}
		}
		bool flag = VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.UpdateHiddenListTimeStamps);
		bool flag2;
		bool flag3;
		if (flag)
		{
			flag2 = currentUpdate > previousUpdate;
			flag3 = true;
		}
		else
		{
			flag2 = (currentUpdate != DateTime.MinValue && partitionToSiteToTermSetToTermMappings.Count > 0) || currentUpdate > previousUpdate.AddDays(1.0);
			flag3 = flag2;
		}
		if (flag2)
		{
			try
			{
				SetLastServiceDatabaseUpdate(termStoreId, currentUpdate);
			}
			catch (Exception ex4)
			{
				ULS.SendTraceTag(8246040u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Error updating service database last update timestamp.  Error: {0}", ex4.ToString());
				if (!flag)
				{
					throw;
				}
			}
		}
		if (flag3 && proxy.GetIsServiceDataMapEnabled())
		{
			foreach (Tuple<SPContentDatabase, DateTime> value2 in contentDatabaseLastUpdateTimes.Values)
			{
				try
				{
					SetLastContentDatabaseUpdate(((SPPersistedObject)proxy).Id, value2.Item1, value2.Item2);
				}
				catch (Exception ex5)
				{
					ULS.SendTraceTag(8246041u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Error updating content database last update timestamp.  Proxy: {0} Db: {1} Error: {2}", ((SPPersistedObject)proxy).Id, ((SPPersistedObject)(object)value2.Item1 != (SPPersistedObject)null) ? ((SPPersistedObject)value2.Item1).Id.ToString() : "Db null", ex5.ToString());
					if (!flag)
					{
						throw;
					}
				}
			}
		}
		foreach (KeyValuePair<SPContentDatabase, string> item4 in databaseChangeTokens)
		{
			SetChangeToken(item4.Key, termStoreId, item4.Value);
		}
		CleanUpECMChangeLog(proxy);
		contentDatabaseLastUpdateTimes.Clear();
	}

	private static void BatchUpdateBoundTermSetItems(SPListItem[] items, Dictionary<Guid, List<Guid>> termSetGuids, int size, TermStore termStore, ref List<int> listItemIdsForCatalogPush)
	{
		ULS.SendTraceTag(1701720115u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "UpdateHiddenList job - BatchUpdateBoundTermSetItems starting.  size = {0}", size);
		Dictionary<Guid, int> dictionary = new Dictionary<Guid, int>();
		List<TermCollection> terms = termStore.GetTerms(termSetGuids, getAllSiteCollectionTermSets: true);
		checked
		{
			for (int i = 0; i < terms.Count; i++)
			{
				TermCollection termCollection = terms[i];
				if (termCollection.Count != 0 && termCollection[0] != null && termCollection[0].TermSet != null)
				{
					dictionary[termCollection[0].TermSet.Id] = i;
				}
			}
			for (int j = 0; j < size; j++)
			{
				try
				{
					SPListItem val = items[j];
					Guid guid = new Guid((string)((SPItem)val)["IdForTerm"]);
					Guid guid2 = new Guid((string)((SPItem)val)["IdForTermSet"]);
					if (dictionary.TryGetValue(guid2, out var value))
					{
						ULS.SendTraceTag(1731358575u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "UpdateHiddenList job - BatchUpdateBoundTermSetItems trying to update item TSID {0}, TID {1}", guid2, guid);
						Term term = terms[value][guid];
						TaxonomyField.UpdateHiddenListItem(val, term, isKeywordField: false, ref listItemIdsForCatalogPush);
					}
					else
					{
						ULS.SendTraceTag(1731358576u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "UpdateHiddenList job - BatchUpdateBoundTermSetItems trying couldn't find item TSID {0}, TID {1}", guid2, guid);
					}
				}
				catch (ArgumentOutOfRangeException)
				{
					ULS.SendTraceTag(1701720116u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "UpdateHiddenList job - BatchUpdateBoundTermSetItems - ArgumentOutOfRange exception.  Expected if the item has been deleted.");
				}
			}
			ULS.SendTraceTag(1701720117u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "UpdateHiddenList job - BatchUpdateBoundTermSetItems finishing");
		}
	}

	private static void BatchUpdateKeywordItems(SPListItem[] items, Guid[] keywordGuids, int size, TermStore termStore, ref List<int> listItemIdsForCatalogPush)
	{
		ULS.SendTraceTag(1701720118u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "UpdateHiddenList job - BatchUpdateKeywordItems starting.  Size = {0}", size);
		Dictionary<Guid, bool> dictionary = new Dictionary<Guid, bool>();
		List<Guid> list = new List<Guid>();
		checked
		{
			for (int i = 0; i < size; i++)
			{
				if (!dictionary.ContainsKey(keywordGuids[i]))
				{
					dictionary.Add(keywordGuids[i], value: true);
					list.Add(keywordGuids[i]);
				}
				else
				{
					ULS.SendTraceTag(1731358577u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "UpdateHiddenList job - BatchUpdateKeywordItems starting. Couldn't find {0}", keywordGuids[i]);
				}
			}
			TermCollection terms = termStore.GetTerms(list.ToArray(), getAllSiteCollectionTermSets: true);
			for (int j = 0; j < size; j++)
			{
				try
				{
					Term term = terms[keywordGuids[j]];
					SPListItem item = items[j];
					TaxonomyField.UpdateHiddenListItem(item, term, isKeywordField: true, ref listItemIdsForCatalogPush);
					ULS.SendTraceTag(1731358578u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "UpdateHiddenList job - BatchUpdateKeywordItems starting. Updating {0} with value ", term.Id, term.Name);
				}
				catch (ArgumentOutOfRangeException)
				{
					ULS.SendTraceTag(1701720119u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "UpdateHiddenList job - BatchUpdateKeywordItems - ArgumentOutOfRange exception.  Expected if the item has been deleted.");
				}
			}
			ULS.SendTraceTag(1701720120u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "UpdateHiddenList job - BatchUpdateKeywordItems finished");
		}
	}

	public static bool ProcessItemsError(SPListItem item, Exception err)
	{
		ULS.SendTraceTag(964065654u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Exception occured while processing items");
		return true;
	}

	public void ProcessItems(SPListItem currentItem)
	{
		bool flag = false;
		termSetGuid = Guid.Empty;
		termGuid = Guid.Empty;
		try
		{
			termSetGuid = new Guid((string)((SPItem)currentItem)["IdForTermSet"]);
			termGuid = new Guid((string)((SPItem)currentItem)["IdForTerm"]);
			flag = true;
		}
		catch (FormatException)
		{
			ULS.SendTraceTag(845511019u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Found bad data in the hidden list, a Guid was not formatted correctly");
		}
		if (!flag)
		{
			return;
		}
		ULS.SendTraceTag(1731358579u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Processing list TID {0} TSID {1}", termGuid, termSetGuid);
		checked
		{
			if (termSetGuid != KeywordTermSetId)
			{
				if (termSetIndex == 100)
				{
					BatchUpdateBoundTermSetItems(batchTermSetItems, termSetGuids, 100, termStore, ref listItemIdsForCatalogPush);
					termSetIndex = 0;
					termSetGuids.Clear();
				}
				if (termSetGuids.ContainsKey(termSetGuid))
				{
					termSetGuids[termSetGuid].Add(termGuid);
				}
				else
				{
					termSetGuids.Add(termSetGuid, new List<Guid>());
					termSetGuids[termSetGuid].Add(termGuid);
				}
				batchTermSetItems[termSetIndex] = currentItem;
				termSetIndex++;
			}
			else
			{
				if (keywordIndex == 100)
				{
					BatchUpdateKeywordItems(batchKeywordItems, keywordGuids, 100, termStore, ref listItemIdsForCatalogPush);
					keywordIndex = 0;
				}
				batchKeywordItems[keywordIndex] = currentItem;
				ref Guid reference = ref keywordGuids[keywordIndex];
				reference = termGuid;
				keywordIndex++;
			}
		}
	}

	private void UpdateSiteHiddenList(SPSite site, SPList hiddenList, string queryForGettingUpdateItems, TermStore localTermStore)
	{
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Expected O, but got Unknown
		if (site != null && hiddenList != null)
		{
			termStore = localTermStore;
			batchTermSetItems = (SPListItem[])(object)new SPListItem[100];
			batchKeywordItems = (SPListItem[])(object)new SPListItem[100];
			termSetGuids = new Dictionary<Guid, List<Guid>>();
			keywordGuids = new Guid[100];
			termSetIndex = 0;
			keywordIndex = 0;
			ContentIterator.ItemProcessor itemProcessor = ProcessItems;
			ContentIterator.ItemProcessorErrorCallout errorCallout = ProcessItemsError;
			if (string.IsNullOrEmpty(queryForGettingUpdateItems))
			{
				ContentIterator contentIterator = new ContentIterator();
				contentIterator.ProcessListItems(hiddenList, itemProcessor, errorCallout);
			}
			else
			{
				SPQuery val = new SPQuery();
				val.ViewXml = queryForGettingUpdateItems;
				ContentIterator contentIterator2 = new ContentIterator();
				contentIterator2.ProcessListItems(hiddenList, val, itemProcessor, errorCallout);
			}
			if (keywordIndex != 0)
			{
				BatchUpdateKeywordItems(batchKeywordItems, keywordGuids, keywordIndex, termStore, ref listItemIdsForCatalogPush);
			}
			if (termSetIndex != 0)
			{
				BatchUpdateBoundTermSetItems(batchTermSetItems, termSetGuids, termSetIndex, termStore, ref listItemIdsForCatalogPush);
			}
		}
		else
		{
			ULS.SendTraceTag(1701720121u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Trying to update a site but the hidden list is null");
		}
		ULS.SendTraceTag(1701720161u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Hidden list is finished being updated for a site ID {0}", site.ID);
	}

	private static bool BuildAndQuery(ref Dictionary<Guid, bool>.Enumerator enumerator, StringBuilder strView)
	{
		bool result = false;
		strView.Append("<In><FieldRef Name=\"");
		strView.Append("IdForTerm");
		strView.Append("\"></FieldRef><Values>");
		for (int i = 0; i < 50; i = checked(i + 1))
		{
			if (enumerator.MoveNext())
			{
				strView.Append("<Value Type=\"Text\">");
				strView.Append(enumerator.Current.Key.ToString());
				strView.Append("</Value>");
				continue;
			}
			result = true;
			break;
		}
		strView.Append("</Values></In>");
		return result;
	}

	private static List<string> BuildCamlQueries(Dictionary<Guid, bool> terms, bool useIndex)
	{
		List<string> list = new List<string>();
		Dictionary<Guid, bool>.Enumerator enumerator = terms.GetEnumerator();
		bool flag = false;
		while (!flag)
		{
			StringBuilder stringBuilder = new StringBuilder("<View Scope=\"RecursiveAll\"><Query><Where>");
			flag = BuildAndQuery(ref enumerator, stringBuilder);
			stringBuilder.Append("</Where>");
			stringBuilder.Append(useIndex ? ContentIterator.ItemEnumerationOrderByNVPField : ContentIterator.ItemEnumerationOrderByID);
			stringBuilder.Append("</Query></View>");
			list.Add(stringBuilder.ToString());
		}
		return list;
	}
}
