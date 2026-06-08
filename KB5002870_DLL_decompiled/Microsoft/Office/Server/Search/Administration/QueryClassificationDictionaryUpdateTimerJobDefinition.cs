using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Threading;
using Microsoft.Ceres.ContentEngine.ComponentClient;
using Microsoft.Ceres.ContentEngine.Services.ContentIntegrationEngine;
using Microsoft.Ceres.CoreServices.Tools.Management.Client;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.NlpBase.Diagnostics;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Taxonomy;
using Microsoft.SharePoint.Taxonomy.Internal;

namespace Microsoft.Office.Server.Search.Administration;

[Guid("BE050FD8-3E83-4BD0-B49F-EA27BBE099CB")]
[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class QueryClassificationDictionaryUpdateTimerJobDefinition : SearchJobDefinitionBase
{
	[Guid("30A21EE0-37E1-4baf-926E-244BEABCE48D")]
	internal class QueryClassificationDictionaryUpdateSettings : SPPersistedObject
	{
		[Persisted]
		private long lastUseTimeTicks;

		[Persisted]
		private long lastGetChangesTimeTicks;

		public DateTime LastUseTime
		{
			get
			{
				return new DateTime(lastUseTimeTicks);
			}
			set
			{
				lastUseTimeTicks = value.Ticks;
			}
		}

		public DateTime LastGetChangesTime
		{
			get
			{
				return new DateTime(lastGetChangesTimeTicks);
			}
			set
			{
				lastGetChangesTimeTicks = value.Ticks;
			}
		}

		public QueryClassificationDictionaryUpdateSettings(string name, SPPersistedObject parent, Guid id)
			: base(name, parent, id)
		{
		}

		public QueryClassificationDictionaryUpdateSettings()
		{
		}
	}

	private class TaxonomyDictionariesForUpdateCheck
	{
		private HashSet<Guid> sharedTermSets = new HashSet<Guid>();

		private HashSet<Tuple<Guid, Guid>> termSets = new HashSet<Tuple<Guid, Guid>>();

		public DateTime LastUseTime { get; set; }

		public void AddSharedTermSet(Guid termSetId)
		{
			sharedTermSets.Add(termSetId);
		}

		public void AddTermSet(Guid siteSubscriptionId, Guid termSetId)
		{
			Guid guid = new Guid("0C37852B-34D0-418E-91C6-2AC25AF4BE5B");
			termSets.Add(new Tuple<Guid, Guid>((siteSubscriptionId == Guid.Empty) ? guid : siteSubscriptionId, termSetId));
		}

		private bool Contains(Guid partitionId, Guid termSetId)
		{
			if (!sharedTermSets.Contains(termSetId))
			{
				return termSets.Contains(new Tuple<Guid, Guid>(partitionId, termSetId));
			}
			return true;
		}

		public bool ContainsAnyTermSetChange(IEnumerable<DataAccessManager.TermSetChange> termSetChanges)
		{
			foreach (DataAccessManager.TermSetChange termSetChange in termSetChanges)
			{
				if (Contains(termSetChange.PartitionId, termSetChange.TermSetId))
				{
					ULS.SendTraceTag(1355911u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Detected changes in TermSet ({0},{1}) at {2}.", termSetChange.PartitionId, termSetChange.TermSetId, termSetChange.ChangedTime);
					return true;
				}
				ULS.SendTraceTag(1355912u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.VerboseEx, "TermSet ({0},{1}) changed at {2} is not used for query classification.", termSetChange.PartitionId, termSetChange.TermSetId, termSetChange.ChangedTime);
			}
			return false;
		}
	}

	internal const string FlowName = "Microsoft.QueryClassificationDictionaryCompilationFlow";

	private const string DictionaryName = "QueryClassificationDictionary";

	private static readonly Guid ExecuteNonChangedVersion = new Guid("38828bac-bf88-437e-bb7a-bc108c0eecc1");

	private string logPrefix;

	private string LogPrefix
	{
		get
		{
			if (string.IsNullOrEmpty(logPrefix))
			{
				logPrefix = string.Format(CultureInfo.InvariantCulture, "QueryClassificationDictionaryUpdateTimerJob({0}): ", new object[1] { applicationId });
			}
			return logPrefix;
		}
	}

	public override string Description => StringResourceManager.GetString(LocStringId.QueryClassificationDictionaryUpdateTimerJobDescription);

	public QueryClassificationDictionaryUpdateTimerJobDefinition()
	{
	}

	public QueryClassificationDictionaryUpdateTimerJobDefinition(SearchServiceApplication application)
		: base(GetJobName(application), GetJobTitle(application), application, SearchJobDefinitionBase.GetServer(application), (SPJobLockType)0)
	{
	}

	public static QueryClassificationDictionaryUpdateTimerJobDefinition GetJob(SearchServiceApplication application)
	{
		return SearchJobDefinitionBase.GetJob<QueryClassificationDictionaryUpdateTimerJobDefinition>(GetJobName(application));
	}

	private static string GetJobName(SearchServiceApplication application)
	{
		return string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetInvariantCultureString(LocStringId.QueryClassificationDictionaryUpdateTimerJobName), new object[1] { ((SPPersistedObject)application).Id.ToString() });
	}

	private static string GetJobTitle(SearchServiceApplication application)
	{
		return string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.QueryClassificationDictionaryUpdateTimerJobName), new object[1] { ((SPPersistedObject)application).DisplayName });
	}

	private QueryClassificationDictionaryUpdateSettings GetSettings()
	{
		try
		{
			QueryClassificationDictionaryUpdateSettings queryClassificationDictionaryUpdateSettings = ((SPPersistedObject)base.SearchApplication).GetChild<QueryClassificationDictionaryUpdateSettings>(((SPPersistedObject)this).Name);
			if ((SPPersistedObject)(object)queryClassificationDictionaryUpdateSettings == (SPPersistedObject)null)
			{
				ULS.SendTraceTag(1355870u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Could not retrieve existing Query Classification settings, trying to create ...");
				queryClassificationDictionaryUpdateSettings = new QueryClassificationDictionaryUpdateSettings(((SPPersistedObject)this).Name, (SPPersistedObject)(object)base.SearchApplication, Guid.NewGuid());
				((SPPersistedObject)queryClassificationDictionaryUpdateSettings).Update();
			}
			return queryClassificationDictionaryUpdateSettings;
		}
		catch (Exception)
		{
			ULS.SendTraceTag(1355871u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Failed to create QueryClassificationDictionaryUpdateSettings");
			throw;
		}
	}

	public override void Delete()
	{
		QueryClassificationDictionaryUpdateSettings child = ((SPPersistedObject)base.SearchApplication).GetChild<QueryClassificationDictionaryUpdateSettings>(((SPPersistedObject)this).Name);
		if ((SPPersistedObject)(object)child != (SPPersistedObject)null)
		{
			((SPPersistedObject)child).Delete();
			ULS.SendTraceTag(2409302u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Deleted persisted settings for the timer job QueryClassificationDictionaryUpdateTimerJobDefinition.");
		}
		((SPJobDefinition)this).Delete();
	}

	protected override void ExecuteTimerJob()
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Invalid comparison between Unknown and I4
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0237: Unknown result type (might be due to invalid IL or missing references)
		//IL_023e: Expected O, but got Unknown
		if (!SPKillSwitch.IsActivated(ExecuteNonChangedVersion, "2017-05-30", "FASTTWSSBC_DictionaryCompilationOutage") && SearchTaxonomyStore.IsTaxonomyPushFeatureEnabled())
		{
			return;
		}
		if ((SPPersistedObject)(object)base.SearchApplication == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(889690u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, LogPrefix + "SSA not found. Finish job.");
			return;
		}
		if ((int)((SPPersistedObject)base.SearchApplication).Status != 0)
		{
			ULSEvent.eventQueryClassificationTimerJobFailed.Send(ULS.LogSourceName, applicationId, "Microsoft.QueryClassificationDictionaryCompilationFlow", ULS.CorrelationGetVisibleID(), "Search application status is not online.");
			return;
		}
		if (base.SearchApplication.IsPaused() != 0)
		{
			if (base.SearchApplication.IsPaused() != 2)
			{
				ULSEvent.eventQueryClassificationTimerJobFailed.Send(ULS.LogSourceName, applicationId, "Microsoft.QueryClassificationDictionaryCompilationFlow", ULS.CorrelationGetVisibleID(), "Search application status is paused.");
				return;
			}
			ULS.SendTraceTag(2409303u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, LogPrefix + "Search application is in backup/restore state.");
		}
		SPObjectStatus managedMetaDataServiceStatus = base.SearchApplication.GetManagedMetaDataServiceStatus();
		ULS.SendTraceTag(1622499u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "QueryClassificationDictionaryUpdateTimerJob: Managed Metadata Service status: {0}.", managedMetaDataServiceStatus);
		if ((int)managedMetaDataServiceStatus != 0)
		{
			ULSEvent.eventQueryClassificationTimerJobFailed.Send(ULS.LogSourceName, applicationId, "Microsoft.QueryClassificationDictionaryCompilationFlow", ULS.CorrelationGetVisibleID(), ((int)managedMetaDataServiceStatus == 1) ? "QueryClassificationDictionaryUpdateTimerJob: Quitting timer job since Managed Metadata Service has not been provisioned or started" : $"QueryClassificationDictionaryUpdateTimerJob: Quitting timer job since Managed Metadata Service has a status of :{managedMetaDataServiceStatus}");
			return;
		}
		if (!base.SearchApplication.GetTermStoreAvailability())
		{
			ULSEvent.eventQueryClassificationTimerJobFailed.Send(ULS.LogSourceName, applicationId, "Microsoft.QueryClassificationDictionaryCompilationFlow", ULS.CorrelationGetVisibleID(), "Quitting timer job since TermStore is not online.");
			return;
		}
		QueryClassificationDictionaryUpdateSettings settings = GetSettings();
		ULS.SendTraceTag(889693u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, LogPrefix + "Starting... SSA Name={0}, LastGetChanges={1}, LastConfigUse={2}", ((SPPersistedObject)base.SearchApplication).DisplayName, settings.LastGetChangesTime, settings.LastUseTime);
		ULSEvent.eventQueryClassificationTimerJobStarted.Send(ULS.LogSourceName, applicationId);
		if (IsCompilationNeeded(settings, out var newLastUseTime, out var newLastGetChangesTime))
		{
			ULS.SendTraceTag(1355872u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Running compilation...");
			try
			{
				SystemClient systemClient = base.SearchApplication.AnalyticsTopology.GetSystemClient();
				try
				{
					CtsConnection val = new CtsConnection(systemClient);
					try
					{
						DoExecute(val);
					}
					finally
					{
						((IDisposable)val)?.Dispose();
					}
				}
				finally
				{
					((IDisposable)systemClient)?.Dispose();
				}
			}
			catch (Exception ex)
			{
				ULSEvent.eventQueryClassificationTimerJobFailed.Send(ULS.LogSourceName, applicationId, "Microsoft.QueryClassificationDictionaryCompilationFlow", ULS.CorrelationGetVisibleID(), ex.ToString());
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString(LocStringId.DictionaryUpdateJobDefinition_Format_FlowFailed), new object[2]
				{
					"Microsoft.QueryClassificationDictionaryCompilationFlow",
					ULS.CorrelationGetVisibleID()
				}));
			}
		}
		else
		{
			ULS.SendTraceTag(1355873u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.VerboseEx, "NOT running compilation.");
		}
		ULSEvent.eventQueryClassificationTimerJobCompleted.Send(ULS.LogSourceName, applicationId);
		ULS.SendTraceTag(1355874u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.VerboseEx, "lastUseTimeTicks={0}, newLastUseTimeTicks={1}, lastGetChangesTimeTicks={2}, newLastGetChangesTimeTicks={3}", settings.LastUseTime.Ticks, newLastUseTime.Ticks, settings.LastGetChangesTime.Ticks, newLastGetChangesTime.Ticks);
		settings.LastUseTime = newLastUseTime;
		settings.LastGetChangesTime = newLastGetChangesTime;
		((SPPersistedObject)settings).Update();
		ULS.SendTraceTag(889694u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, LogPrefix + "Finished, Updated LastGetChanges={1}, Updated LastConfigUse={2}", ((SPPersistedObject)base.SearchApplication).DisplayName, settings.LastGetChangesTime, settings.LastUseTime);
	}

	private bool IsCompilationNeeded(QueryClassificationDictionaryUpdateSettings settings, out DateTime newLastUseTime, out DateTime newLastGetChangesTime)
	{
		if (!SPKillSwitch.IsActivated(ExecuteNonChangedVersion, "2017-05-30", "FASTTWSSBC_DictionaryCompilationOutage"))
		{
			return IsCompilationNeededv2(settings, out newLastUseTime, out newLastGetChangesTime);
		}
		return IsCompilationNeededv1(settings, out newLastUseTime, out newLastGetChangesTime);
	}

	private TaxonomyDictionariesForUpdateCheck GetTaxonomyDictionariesForUpdateCheck()
	{
		TaxonomyDictionariesForUpdateCheck taxonomyDictionariesForUpdateCheck = new TaxonomyDictionariesForUpdateCheck();
		using SqlCommand sqlCommand = new SqlCommand("proc_MSS_GetTaxonomyDictionariesForUpdateCheck");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add("@LastUseTime", SqlDbType.DateTime).Direction = ParameterDirection.Output;
		using (SqlDataReader sqlDataReader = base.SearchApplication.SearchSettingsStoreSqlSession.ExecuteReader(sqlCommand))
		{
			while (sqlDataReader.Read())
			{
				if (sqlDataReader.IsDBNull(0))
				{
					taxonomyDictionariesForUpdateCheck.AddSharedTermSet(sqlDataReader.GetGuid(1));
				}
				else
				{
					taxonomyDictionariesForUpdateCheck.AddTermSet(sqlDataReader.GetGuid(0), sqlDataReader.GetGuid(1));
				}
			}
		}
		taxonomyDictionariesForUpdateCheck.LastUseTime = Convert.ToDateTime(sqlCommand.Parameters["@LastUseTime"].Value);
		return taxonomyDictionariesForUpdateCheck;
	}

	private bool IsCompilationNeededv1(QueryClassificationDictionaryUpdateSettings settings, out DateTime newLastUseTime, out DateTime newLastGetChangesTime)
	{
		ULS.SendTraceTag(1355908u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Connecting to MMA...");
		MetadataWebServiceApplicationProxy proxy = base.SearchApplication.FindDefaultMMAProxy();
		newLastGetChangesTime = DateTime.UtcNow;
		TaxonomyDictionariesForUpdateCheck taxonomyDictionariesForUpdateCheck = GetTaxonomyDictionariesForUpdateCheck();
		newLastUseTime = taxonomyDictionariesForUpdateCheck.LastUseTime;
		if (newLastUseTime > settings.LastUseTime)
		{
			ULS.SendTraceTag(1355875u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Detected changes in configuration at {0}. Compilation is needed.", taxonomyDictionariesForUpdateCheck.LastUseTime);
			return true;
		}
		ULS.SendTraceTag(1355904u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "No changes in configuration.");
		if (settings.LastGetChangesTime == DateTime.MinValue)
		{
			ULS.SendTraceTag(1355905u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "No successful completion has yet persisted. Compilation is needed.");
			return true;
		}
		bool flag = HadChangesInTaxonomy(proxy, settings, taxonomyDictionariesForUpdateCheck);
		if (flag)
		{
			ULS.SendTraceTag(1355906u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Detected changes in taxonomy. Compilation is needed.");
		}
		else
		{
			ULS.SendTraceTag(1355907u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "No changes in taxonomy. Compilation is NOT needed.");
		}
		return flag;
	}

	private bool IsCompilationNeededv2(QueryClassificationDictionaryUpdateSettings settings, out DateTime newLastUseTime, out DateTime newLastGetChangesTime)
	{
		ULS.SendTraceTag(23377302u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Connecting to MMA...");
		MetadataWebServiceApplicationProxy proxy = base.SearchApplication.FindDefaultMMAProxy();
		newLastGetChangesTime = DateTime.UtcNow;
		SearchTaxonomySets taxonomyDictionariesForUpdate = SearchTaxonomySets.GetTaxonomyDictionariesForUpdate(base.SearchApplication);
		newLastUseTime = taxonomyDictionariesForUpdate.LastUseTime;
		if (newLastUseTime > settings.LastUseTime)
		{
			ULS.SendTraceTag(23377303u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Detected changes in configuration at {0}. Compilation is needed.", taxonomyDictionariesForUpdate.LastUseTime);
			return true;
		}
		ULS.SendTraceTag(23377304u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "No changes in configuration.");
		if (settings.LastGetChangesTime == DateTime.MinValue)
		{
			ULS.SendTraceTag(23377305u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "No successful completion has yet persisted. Compilation is needed.");
			return true;
		}
		bool flag = HadChangesInTaxonomy(proxy, settings, taxonomyDictionariesForUpdate);
		if (flag)
		{
			ULS.SendTraceTag(23377306u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Detected changes in taxonomy. Compilation is needed.");
		}
		else
		{
			ULS.SendTraceTag(23377307u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "No changes in taxonomy. Compilation is NOT needed.");
		}
		return flag;
	}

	private bool HadChangesInTaxonomy(MetadataWebServiceApplicationProxy proxy, QueryClassificationDictionaryUpdateSettings settings, object searchTaxonomyObject)
	{
		if (!SPKillSwitch.IsActivated(ExecuteNonChangedVersion, "2017-05-30", "FASTTWSSBC_DictionaryCompilationOutage"))
		{
			return HadChangesInTaxonomyv2(proxy, settings, searchTaxonomyObject);
		}
		return HadChangesInTaxonomyv1(proxy, settings, searchTaxonomyObject);
	}

	private bool HadChangesInTaxonomyv1(MetadataWebServiceApplicationProxy proxy, QueryClassificationDictionaryUpdateSettings settings, object taxonomyDictionariesObject)
	{
		TaxonomyDictionariesForUpdateCheck taxonomyDictionaries = taxonomyDictionariesObject as TaxonomyDictionariesForUpdateCheck;
		ULS.SendTraceTag(1355909u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Asking {0} for termsets changed since {1}...", ((SPPersistedObject)proxy).Name, settings.LastGetChangesTime);
		DataAccessManager dataAccessManager = new DataAccessManager(proxy, Guid.Empty);
		if (!proxy.GetIsServiceDataMapEnabled())
		{
			List<DataAccessManager.TermSetChange> changedTermSets = dataAccessManager.GetChangedTermSets(settings.LastGetChangesTime, null, null);
			ULS.SendTraceTag(1355910u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Received {0} records. Intersecting with termsets used for query classification...", changedTermSets.Count);
			return taxonomyDictionaries.ContainsAnyTermSetChange(changedTermSets);
		}
		bool foundChanges = false;
		SearchServiceApplication.ExecuteForEachTaxonomyDatabase(proxy, delegate(Guid databaseId)
		{
			ULS.SendTraceTag(7353440u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Querying database '{0}' for changed term sets since {1}", databaseId, settings.LastGetChangesTime);
			List<DataAccessManager.TermSetChange> changedTermSetsForDatabase = dataAccessManager.GetChangedTermSetsForDatabase(databaseId, settings.LastGetChangesTime, null, null);
			ULS.SendTraceTag(7353441u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Found {0} changed term sets in database '{1}'", changedTermSetsForDatabase.Count, databaseId);
			foundChanges = taxonomyDictionaries.ContainsAnyTermSetChange(changedTermSetsForDatabase);
			if (foundChanges)
			{
				ULS.SendTraceTag(7353442u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Found at least one changed query classification dictionary term sets in database {0}", databaseId);
			}
			else
			{
				ULS.SendTraceTag(7353443u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "No changed query classification dictionary term sets in database {0}", databaseId);
			}
			return !foundChanges;
		});
		return foundChanges;
	}

	private bool HadChangesInTaxonomyv2(MetadataWebServiceApplicationProxy proxy, QueryClassificationDictionaryUpdateSettings settings, object searchTaxonomyObject)
	{
		SearchTaxonomySets searchTaxonomy = searchTaxonomyObject as SearchTaxonomySets;
		ULS.SendTraceTag(23377308u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Asking {0} for termsets changed since {1}...", ((SPPersistedObject)proxy).Name, settings.LastGetChangesTime);
		DataAccessManager dataAccessManager = new DataAccessManager(proxy, Guid.Empty);
		if (!proxy.GetIsServiceDataMapEnabled())
		{
			List<DataAccessManager.TermSetChange> changedTermSets = dataAccessManager.GetChangedTermSets(settings.LastGetChangesTime, null, null);
			ULS.SendTraceTag(23377309u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Received {0} records. Intersecting with termsets used for query classification...", changedTermSets.Count);
			return searchTaxonomy.ContainsAnyTermSetChange(changedTermSets);
		}
		bool foundChanges = false;
		SearchServiceApplication.ExecuteForEachTaxonomyDatabase(proxy, delegate(Guid databaseId)
		{
			ULS.SendTraceTag(23377310u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Querying database '{0}' for changed term sets since {1}", databaseId, settings.LastGetChangesTime);
			List<DataAccessManager.TermSetChange> changedTermSetsForDatabase = dataAccessManager.GetChangedTermSetsForDatabase(databaseId, settings.LastGetChangesTime, null, null);
			ULS.SendTraceTag(23377311u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Found {0} changed term sets in database '{1}'", changedTermSetsForDatabase.Count, databaseId);
			foundChanges = searchTaxonomy.ContainsAnyTermSetChange(changedTermSetsForDatabase);
			if (foundChanges)
			{
				ULS.SendTraceTag(23377312u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Found at least one changed query classification dictionary term sets in database {0}", databaseId);
			}
			else
			{
				ULS.SendTraceTag(23377313u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "No changed query classification dictionary term sets in database {0}", databaseId);
			}
			return !foundChanges;
		});
		return foundChanges;
	}

	private void DoExecute(CtsConnection connection)
	{
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Invalid comparison between Unknown and I4
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Invalid comparison between Unknown and I4
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		string searchSettingsDatabaseConnectionString = base.SearchApplication.SearchSettingsDatabaseConnectionString;
		string value = applicationId.ToString();
		IDictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary["SearchServiceApplicationId"] = value;
		dictionary["ConnectionString"] = searchSettingsDatabaseConnectionString;
		dictionary["InjectSystemInfoOperators"] = "false";
		dictionary["Correlation"] = Guid.NewGuid().ToString();
		FlowExecutionInfo val = connection.StartFlow("Microsoft.QueryClassificationDictionaryCompilationFlow", dictionary);
		DataVerification.ThrowIfNull(val, "info");
		ULSEvent.eventLinguisticsDictionaryDeploymentStarted.Send(ULS.LogSourceName, dictionary["Correlation"], applicationId, "QueryClassificationDictionary", string.Empty, val.FlowIdentifier, "Microsoft.QueryClassificationDictionaryCompilationFlow");
		while ((int)val.State == 4)
		{
			Thread.Sleep(100);
			val = connection.GetFlowStatus();
			DataVerification.ThrowIfNull(val, "info");
		}
		ULS.SendTraceTag(889697u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "QueryClassificationDictionaryUpdateTimerJob: Flow evaluation finished in state '{0}'.", val.State);
		if ((int)val.State != 8)
		{
			string text = string.Format(CultureInfo.InvariantCulture, "Deployment (flow:{0}) for dictionary {1} did not complete successfully. Flow execution state was: {2}", new object[3]
			{
				"Microsoft.QueryClassificationDictionaryCompilationFlow",
				string.Empty,
				val.State
			});
			ULSEvent.eventLinguisticsDictionaryDeploymentFailed.Send(ULS.LogSourceName, dictionary["Correlation"], applicationId, "QueryClassificationDictionary", ((object)(Components)0).ToString(), text);
			throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString(LocStringId.DictionaryUpdateJobDefinition_Format_FlowFailed), new object[2]
			{
				"Microsoft.QueryClassificationDictionaryCompilationFlow",
				dictionary["Correlation"]
			}));
		}
		ULSEvent.eventLinguisticsDictionaryDeploymentCompleted.Send(ULS.LogSourceName, dictionary["Correlation"], applicationId, "QueryClassificationDictionary", string.Empty, val.FlowIdentifier, "Microsoft.QueryClassificationDictionaryCompilationFlow");
		((SPJobDefinition)this).UpdateProgress(100);
	}

	protected override void SetSchedule()
	{
		((SPJobDefinition)this).Schedule = SPSchedule.FromString("every 30 minutes between 0 and 59");
		((SPPersistedObject)this).Update(true);
	}

	public static void EnsureJob(SearchServiceApplication application)
	{
		SearchJobDefinitionBase.EnsureSearchTimerJob(application, GetJobName(application), () => new QueryClassificationDictionaryUpdateTimerJobDefinition(application));
	}

	protected override void ReportError(string message, string stackTrace)
	{
		ULS.SendTraceTag(889698u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Query Classification Dictionary Update timer job has failed. Timer job name: '{0}'. Error message: {1} Stack trace: {2}", ((SPPersistedObject)this).Name, message, stackTrace);
	}
}
