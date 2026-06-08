using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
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
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Taxonomy;
using Microsoft.SharePoint.Taxonomy.Internal;

namespace Microsoft.Office.Server.Search.Administration;

[Guid("8FA77266-F2DA-4133-8379-1D1B40726FCF")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class CustomDictionaryDeploymentJobDefinition : SearchJobDefinitionBase
{
	[Guid("861631F5-B97F-4EFD-90BC-C97F30CF3FF4")]
	internal class PersistedCustomDictionaryDeploymentSettings : SPPersistedObject
	{
		[Persisted]
		private long lastCheckedAsTicks;

		internal static readonly DateTime InitialLastChecked = new DateTime(1754, 1, 1, 0, 0, 0, DateTimeKind.Utc);

		public DateTime LastChecked
		{
			get
			{
				DateTime result = new DateTime(lastCheckedAsTicks);
				if (lastCheckedAsTicks == 0)
				{
					return InitialLastChecked;
				}
				return result;
			}
			set
			{
				lastCheckedAsTicks = value.Ticks;
			}
		}

		public PersistedCustomDictionaryDeploymentSettings()
		{
		}

		public PersistedCustomDictionaryDeploymentSettings(string name, SPPersistedObject parent, Guid id)
			: base(name, parent, id)
		{
		}
	}

	internal const string FlowName = "Microsoft.CustomDictionaryDeployment";

	private static readonly string JobName = StringResourceManager.GetInvariantCultureString(LocStringId.CustomDictionaryDeploymentJobDefinition_Title);

	private static readonly TimeSpan PollingInterval = TimeSpan.FromMilliseconds(500.0);

	private static readonly TimeSpan MaxFlowExecutionTime = new TimeSpan(1, 0, 0);

	private static readonly IDictionary<string, string> termSetIdToDictionaryName = new Dictionary<string, string>
	{
		{ "c866ca65-f095-4a16-9249-028d500f7703", "Microsoft.UserDictionaries.EntityExtraction.Companies.Inclusions" },
		{ "d41a92ec-33dc-4720-bd03-3a00287653e4", "Microsoft.UserDictionaries.EntityExtraction.Companies.Exclusions" },
		{ "22035077-2e30-450f-99ac-889a3bec24d8", "Microsoft.UserDictionaries.Spellcheck.Inclusions" },
		{ "190a2c19-cb43-4b06-b5bb-db50945aefbf", "Microsoft.UserDictionaries.Spellcheck.DontSuggest" }
	};

	public override string DisplayName => StringResourceManager.GetString(LocStringId.CustomDictionaryDeploymentJobDefinition_Title);

	public override string Description => StringResourceManager.GetString(LocStringId.CustomDictionaryDeploymentJobDefinition_Description);

	public CustomDictionaryDeploymentJobDefinition()
	{
	}

	public CustomDictionaryDeploymentJobDefinition(SearchServiceApplication application)
		: base(GetJobName((SPPersistedObject)(object)application), GetJobTitle((SPPersistedObject)(object)application), application, SearchJobDefinitionBase.GetServer(application), (SPJobLockType)0)
	{
	}

	public static CustomDictionaryDeploymentJobDefinition GetJob(SearchServiceApplication application)
	{
		return SearchJobDefinitionBase.GetJob<CustomDictionaryDeploymentJobDefinition>(GetJobName((SPPersistedObject)(object)application));
	}

	private static string GetJobName(SPPersistedObject application)
	{
		return string.Format(CultureInfo.InvariantCulture, "{0} for Search Application {1}.", new object[2] { JobName, application.Id });
	}

	private static string GetJobTitle(SPPersistedObject application)
	{
		return string.Format(CultureInfo.InvariantCulture, "{0} for Search Application {1}.", new object[2] { JobName, application.DisplayName });
	}

	protected override void SetSchedule()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		SPMinuteSchedule val = new SPMinuteSchedule();
		val.Interval = 10;
		val.BeginSecond = 0;
		val.EndSecond = 59;
		((SPJobDefinition)this).Schedule = (SPSchedule)(object)val;
	}

	public override void Delete()
	{
		PersistedCustomDictionaryDeploymentSettings child = ((SPPersistedObject)base.SearchApplication).GetChild<PersistedCustomDictionaryDeploymentSettings>(((SPPersistedObject)this).Name);
		if ((SPPersistedObject)(object)child != (SPPersistedObject)null)
		{
			((SPPersistedObject)child).Delete();
			ULS.SendTraceTag(2409300u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Deleted persisted settings for the timer job CustomDictionaryDeploymentJobDefinition.");
		}
		((SPJobDefinition)this).Delete();
	}

	protected override void ExecuteTimerJob()
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Invalid comparison between Unknown and I4
		//IL_0284: Unknown result type (might be due to invalid IL or missing references)
		//IL_028a: Expected O, but got Unknown
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Invalid comparison between Unknown and I4
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		if ((SPPersistedObject)(object)base.SearchApplication == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(927632u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "CustomDictionaryDeploymentJobDefinition: Search application with ID='{0}' wasn't found.", applicationId);
			return;
		}
		if ((int)((SPPersistedObject)base.SearchApplication).Status != 0)
		{
			ULSEvent.eventLinguisticsDictionaryDeploymentTimerJobFailed.Send(ULS.LogSourceName, applicationId, "Microsoft.CustomDictionaryDeployment", ULS.CorrelationGetVisibleID(), "Search application status is not online.");
			ULSEvent.eventLinguisticsDictionaryDeploymentTimerJobFailedMonitoring.Send(ULS.LogSourceName, applicationId, "Microsoft.CustomDictionaryDeployment", ULS.CorrelationGetVisibleID(), "Search application status is not online.");
			return;
		}
		if (base.SearchApplication.IsPaused() != 0)
		{
			if (base.SearchApplication.IsPaused() != 2)
			{
				ULSEvent.eventLinguisticsDictionaryDeploymentTimerJobFailed.Send(ULS.LogSourceName, applicationId, "Microsoft.CustomDictionaryDeployment", ULS.CorrelationGetVisibleID(), "Search application status is paused.");
				ULSEvent.eventLinguisticsDictionaryDeploymentTimerJobFailedMonitoring.Send(ULS.LogSourceName, applicationId, "Microsoft.CustomDictionaryDeployment", ULS.CorrelationGetVisibleID(), "Search application status is paused.");
				return;
			}
			ULS.SendTraceTag(2409301u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "{0}: Search application is in backup/restore state.", JobName);
		}
		if (!SearchTaxonomyStore.IsTaxonomyPushFeatureEnabled())
		{
			SPObjectStatus managedMetaDataServiceStatus = base.SearchApplication.GetManagedMetaDataServiceStatus();
			ULS.SendTraceTag(1622498u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Custom Dictionary Deployment timer job: Managed Metadata Service status: {0}.", managedMetaDataServiceStatus);
			if ((int)managedMetaDataServiceStatus != 0)
			{
				ULSEvent.eventLinguisticsDictionaryDeploymentTimerJobFailed.Send(ULS.LogSourceName, applicationId, "Microsoft.CustomDictionaryDeployment", ULS.CorrelationGetVisibleID(), ((int)managedMetaDataServiceStatus == 1) ? "Quitting timer job since Managed Metadata Service has not been provisioned or started" : string.Format(CultureInfo.CurrentCulture, "Quitting timer job since Managed Metadata Service has a status of :{0}", new object[1] { managedMetaDataServiceStatus }));
				ULSEvent.eventLinguisticsDictionaryDeploymentTimerJobFailedMonitoring.Send(ULS.LogSourceName, applicationId, "Microsoft.CustomDictionaryDeployment", ULS.CorrelationGetVisibleID(), ((int)managedMetaDataServiceStatus == 1) ? "Quitting timer job since Managed Metadata Service has not been provisioned or started" : string.Format(CultureInfo.CurrentCulture, "Quitting timer job since Managed Metadata Service has a status of :{0}", new object[1] { managedMetaDataServiceStatus }));
				return;
			}
			if (!base.SearchApplication.GetTermStoreAvailability())
			{
				ULSEvent.eventLinguisticsDictionaryDeploymentTimerJobFailed.Send(ULS.LogSourceName, applicationId, "Microsoft.CustomDictionaryDeployment", ULS.CorrelationGetVisibleID(), "Quitting timer job since TermStore is not online.");
				ULSEvent.eventLinguisticsDictionaryDeploymentTimerJobFailedMonitoring.Send(ULS.LogSourceName, applicationId, "Microsoft.CustomDictionaryDeployment", ULS.CorrelationGetVisibleID(), "Quitting timer job since TermStore is not online.");
				return;
			}
		}
		ULSEvent.eventLinguisticsDictionaryDeploymentTimerJobStarted.Send(ULS.LogSourceName, applicationId);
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
			ULSEvent.eventLinguisticsDictionaryDeploymentTimerJobFailed.Send(ULS.LogSourceName, applicationId, "Microsoft.CustomDictionaryDeployment", ULS.CorrelationGetVisibleID(), ex.ToString());
			ULSEvent.eventLinguisticsDictionaryDeploymentTimerJobFailedMonitoring.Send(ULS.LogSourceName, applicationId, "Microsoft.CustomDictionaryDeployment", ULS.CorrelationGetVisibleID(), ex.ToString());
			throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString(LocStringId.DictionaryUpdateJobDefinition_Format_FlowFailed), new object[2]
			{
				"Microsoft.CustomDictionaryDeployment",
				ULS.CorrelationGetVisibleID()
			}));
		}
		ULSEvent.eventLinguisticsDictionaryDeploymentTimerJobCompleted.Send(ULS.LogSourceName, applicationId);
	}

	private void DoExecute(CtsConnection connection)
	{
		//IL_0456: Unknown result type (might be due to invalid IL or missing references)
		//IL_045c: Invalid comparison between Unknown and I4
		//IL_0479: Unknown result type (might be due to invalid IL or missing references)
		//IL_047f: Invalid comparison between Unknown and I4
		//IL_04aa: Unknown result type (might be due to invalid IL or missing references)
		DateTime utcNow = DateTime.UtcNow;
		PersistedCustomDictionaryDeploymentSettings settings = GetSettings();
		IDictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary["SearchServiceApplicationId"] = applicationId.ToString();
		dictionary["InjectSystemInfoOperators"] = "false";
		int num = 0;
		IEnumerable<string> source = termSetIdToDictionaryName.Keys;
		if (!SearchTaxonomyStore.IsTaxonomyPushFeatureEnabled())
		{
			if (settings.LastChecked == PersistedCustomDictionaryDeploymentSettings.InitialLastChecked)
			{
				ULS.SendTraceTag(4823248u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "CustomDictionaryDeployment: Bootstrapping custom dictionaries by compiling all dictionaries.");
				source = termSetIdToDictionaryName.Keys;
			}
			else
			{
				source = GetChangedDictionaryTermSetIds(settings.LastChecked);
			}
		}
		else
		{
			SearchTaxonomyStore searchTaxonomyStore = new SearchTaxonomyStore(((SPPersistedObject)base.SearchApplication).Id);
			DateTime latestChangeTimestamp = searchTaxonomyStore.GetLatestChangeTimestamp();
			if (settings.LastChecked >= latestChangeTimestamp)
			{
				source = new List<string>();
			}
			else
			{
				ULS.SendTraceTag(24126366u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "CustomDictionaryDeployment: Found updates in term store at {0}", latestChangeTimestamp);
			}
		}
		IList<string> list = source.ToList();
		if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose))
		{
			ULS.SendTraceTag(2365593u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "CustomDictionaryDeployment: {0} changed term sets detected since {1}, out of which {2} are unique.", source.Count(), settings.LastChecked, list.Count);
		}
		using (IEnumerator<string> enumerator = list.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				string text = (dictionary["TermSetId"] = enumerator.Current);
				dictionary["DictionaryName"] = termSetIdToDictionaryName[text];
				dictionary["InjectSystemInfoOperators"] = "false";
				dictionary["Correlation"] = Guid.NewGuid().ToString();
				dictionary["TransformationType"] = (IsQscDictionary(text) ? "UnicodeTransformationsAndLowercase" : "UnicodeTransformations");
				FlowExecutionInfo val = connection.StartFlow("Microsoft.CustomDictionaryDeployment", dictionary);
				if (val == null)
				{
					string text2 = StringResourceManager.GetString(LocStringId.DictionaryUpdateJobDefinition_CouldNotStartDeploymentFlow);
					ULSEvent.eventLinguisticsDictionaryDeploymentFailed.Send(ULS.LogSourceName, dictionary["Correlation"], applicationId, dictionary["DictionaryName"], ((object)(Components)0).ToString(), text2);
					ULSEvent.eventLinguisticsDictionaryDeploymentFailedMonitoring.Send(ULS.LogSourceName, dictionary["Correlation"], applicationId, dictionary["DictionaryName"], ((object)(Components)0).ToString(), text2);
					throw new ArgumentException(text2);
				}
				ULSEvent.eventLinguisticsDictionaryDeploymentStarted.Send(ULS.LogSourceName, dictionary["Correlation"], applicationId, dictionary["DictionaryName"], text, val.FlowIdentifier, "Microsoft.CustomDictionaryDeployment");
				ULSEvent.eventLinguisticsDictionaryDeploymentStartedMonitoring.Send(ULS.LogSourceName, dictionary["Correlation"], applicationId, dictionary["DictionaryName"], text, val.FlowIdentifier, "Microsoft.CustomDictionaryDeployment");
				ULS.PerfmonInstanceIncrement(PerformanceCounters.PerfCounterInstance, (PCIDBase)(object)PCID.DictionaryDeploymentRuns, 1L);
				DateTime utcNow2 = DateTime.UtcNow;
				while ((int)val.State == 4)
				{
					TimeSpan timeSpan = DateTime.UtcNow - utcNow2;
					if (timeSpan > MaxFlowExecutionTime)
					{
						string text3 = string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString(LocStringId.DictionaryUpdateJobDefinition_Format_FlowExceededMaximumProcessingTime), new object[2] { val.Name, MaxFlowExecutionTime });
						text3 = ((!connection.AbortFlow(val)) ? (text3 + string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString(LocStringId.DictionaryUpdateJobDefinition_Format_FailedToStopFlow), new object[1] { val.FlowIdentifier })) : (text3 + StringResourceManager.GetString(LocStringId.DictionaryUpdateJobDefinition_FlowAborted)));
						ULSEvent.eventLinguisticsDictionaryDeploymentFailed.Send(ULS.LogSourceName, dictionary["Correlation"], applicationId, dictionary["DictionaryName"], ((object)(Components)0).ToString(), text3);
						ULSEvent.eventLinguisticsDictionaryDeploymentFailedMonitoring.Send(ULS.LogSourceName, dictionary["Correlation"], applicationId, dictionary["DictionaryName"], ((object)(Components)0).ToString(), text3);
						throw new InvalidOperationException(text3);
					}
					Thread.Sleep(PollingInterval);
					val = connection.GetFlowStatus();
					DataVerification.ThrowIfNull(val, "info");
				}
				((SPJobDefinition)this).UpdateProgress(++num * 100 / list.Count);
				if ((int)val.State != 8)
				{
					string text4 = string.Format(CultureInfo.InvariantCulture, "Deployment (flow:{0}) for custom dictionary {1} did not complete successfully. Flow execution state was: {2}. Failure: {3}, Cause: {4}.", "Microsoft.CustomDictionaryDeployment", text, val.State, val.FailMessage, val.FailCause);
					ULSEvent.eventLinguisticsDictionaryDeploymentFailed.Send(ULS.LogSourceName, dictionary["Correlation"], applicationId, dictionary["DictionaryName"], ((object)(Components)0).ToString(), text4);
					ULSEvent.eventLinguisticsDictionaryDeploymentFailedMonitoring.Send(ULS.LogSourceName, dictionary["Correlation"], applicationId, dictionary["DictionaryName"], ((object)(Components)0).ToString(), text4);
					throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString(LocStringId.DictionaryUpdateJobDefinition_Format_FlowFailed), new object[2]
					{
						"Microsoft.CustomDictionaryDeployment",
						dictionary["Correlation"]
					}));
				}
				ULSEvent.eventLinguisticsDictionaryDeploymentCompleted.Send(ULS.LogSourceName, dictionary["Correlation"], applicationId, dictionary["DictionaryName"], text, val.FlowIdentifier, "Microsoft.CustomDictionaryDeployment");
				ULSEvent.eventLinguisticsDictionaryDeploymentCompletedMonitoring.Send(ULS.LogSourceName, dictionary["Correlation"], applicationId, dictionary["DictionaryName"], text, val.FlowIdentifier, "Microsoft.CustomDictionaryDeployment");
			}
		}
		settings.LastChecked = utcNow;
		((SPPersistedObject)settings).Update();
		((SPJobDefinition)this).UpdateProgress(100);
	}

	public static void EnsureJob(SearchServiceApplication application)
	{
		SearchJobDefinitionBase.EnsureSearchTimerJob(application, JobName, () => new CustomDictionaryDeploymentJobDefinition(application));
	}

	private IEnumerable<string> GetChangedDictionaryTermSetIds(DateTime lastChecked)
	{
		MetadataWebServiceApplicationProxy proxy = base.SearchApplication.FindDefaultMMAProxy();
		IEnumerable<Guid> changedTermSetsWithCustomProperty = GetChangedTermSetsWithCustomProperty(proxy, GetSqlSafeTimeStamp(lastChecked), "IsCustomDictionary", "true");
		return changedTermSetsWithCustomProperty.Select((Guid id) => id.ToString());
	}

	internal IEnumerable<Guid> GetChangedTermSetsWithCustomProperty(MetadataWebServiceApplicationProxy proxy, DateTime sinceTime, string propertyName, string propertyValue)
	{
		DataAccessManager dataAccessManager = new DataAccessManager(proxy, Guid.Empty);
		List<Guid> termSetIdsToFind = termSetIdToDictionaryName.Keys.Select((string key) => new Guid(key)).ToList();
		if (!proxy.GetIsServiceDataMapEnabled())
		{
			List<DataAccessManager.TermSetChange> changedTermSets = dataAccessManager.GetChangedTermSets(sinceTime, propertyName, propertyValue);
			return changedTermSets.Select((DataAccessManager.TermSetChange termSet) => termSet.TermSetId).Distinct().Intersect(termSetIdsToFind);
		}
		List<Guid> termSetIds = new List<Guid>();
		ULS.SendTraceTag(7353438u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Looking for changes in {0} term sets since {1} with property name '{2}' and value '{3}'", termSetIdsToFind.Count, sinceTime, propertyName, propertyValue);
		SearchServiceApplication.ExecuteForEachTaxonomyDatabase(proxy, delegate(Guid databaseId)
		{
			List<DataAccessManager.TermSetChange> changedTermSetsForDatabase = dataAccessManager.GetChangedTermSetsForDatabase(databaseId, sinceTime, propertyName, propertyValue);
			List<Guid> list = changedTermSetsForDatabase.Select((DataAccessManager.TermSetChange change) => change.TermSetId).Distinct().Intersect(termSetIdsToFind)
				.Except(termSetIds)
				.ToList();
			ULS.SendTraceTag(7353439u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Found {0} changed term sets matching the given filter in content database '{1}'", list.Count, databaseId);
			list.ForEach(delegate(Guid id)
			{
				termSetIds.Add(id);
				termSetIdsToFind.Remove(id);
			});
			return termSetIdsToFind.Count > 0;
		});
		return termSetIds;
	}

	private static bool IsQscDictionary(string termSetId)
	{
		List<string> list = new List<string>();
		list.Add("22035077-2e30-450f-99ac-889a3bec24d8");
		list.Add("190a2c19-cb43-4b06-b5bb-db50945aefbf");
		List<string> list2 = list;
		return list2.Contains(termSetId);
	}

	private static DateTime GetSqlSafeTimeStamp(DateTime lastChecked)
	{
		if (1754 > lastChecked.Year)
		{
			return new DateTime(1754, 1, 1, 0, 0, 0, DateTimeKind.Utc);
		}
		return lastChecked;
	}

	private PersistedCustomDictionaryDeploymentSettings GetSettings()
	{
		try
		{
			PersistedCustomDictionaryDeploymentSettings persistedCustomDictionaryDeploymentSettings = ((SPPersistedObject)base.SearchApplication).GetChild<PersistedCustomDictionaryDeploymentSettings>(((SPPersistedObject)this).Name);
			if ((SPPersistedObject)(object)persistedCustomDictionaryDeploymentSettings == (SPPersistedObject)null)
			{
				ULS.SendTraceTag(927641u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Could not retrieve existing custom dictionary deployment settings, trying to create ...");
				persistedCustomDictionaryDeploymentSettings = new PersistedCustomDictionaryDeploymentSettings(((SPPersistedObject)this).Name, (SPPersistedObject)(object)base.SearchApplication, Guid.NewGuid());
				((SPPersistedObject)persistedCustomDictionaryDeploymentSettings).Update();
			}
			else
			{
				ULS.SendTraceTag(927642u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Found settings: Dictionaries last checked for changes {0}", persistedCustomDictionaryDeploymentSettings.LastChecked);
			}
			return persistedCustomDictionaryDeploymentSettings;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(927643u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Failed to create persisted custom dictionary deployment settings: {0}", ex);
			throw;
		}
	}
}
