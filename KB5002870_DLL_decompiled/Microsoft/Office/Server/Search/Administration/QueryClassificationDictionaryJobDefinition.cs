using System;
using System.Collections.Generic;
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
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[Guid("d722a40f-3568-432f-91a8-e57de8aa5b7a")]
[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class QueryClassificationDictionaryJobDefinition : SearchJobDefinitionBase
{
	internal class QueryClassificationDictionarySettings : SPPersistedObject
	{
		[Persisted]
		private long lastUpdateTimeTicks;

		public DateTime LastUpdateTime
		{
			get
			{
				return new DateTime(lastUpdateTimeTicks);
			}
			set
			{
				lastUpdateTimeTicks = value.Ticks;
			}
		}

		public QueryClassificationDictionarySettings(string name, SPPersistedObject parent, Guid id)
			: base(name, parent, id)
		{
		}

		public QueryClassificationDictionarySettings()
		{
		}
	}

	private const string FlowName = "Microsoft.QueryClassificationDictionaryCompilationFlow";

	private const string DictionaryName = "QueryClassificationDictionary";

	private string logPrefix;

	private string LogPrefix
	{
		get
		{
			if (string.IsNullOrEmpty(logPrefix))
			{
				logPrefix = string.Format(CultureInfo.InvariantCulture, "QueryClassificationDictionaryTimerJob({0}): ", new object[1] { applicationId });
			}
			return logPrefix;
		}
	}

	public override string Description => StringResourceManager.GetString(LocStringId.QueryClassificationDictionaryUpdateTimerJobDescription);

	public QueryClassificationDictionaryJobDefinition()
	{
	}

	public QueryClassificationDictionaryJobDefinition(SearchServiceApplication application)
		: base(GetJobName(application), GetJobTitle(application), application, SearchJobDefinitionBase.GetServer(application), (SPJobLockType)0)
	{
	}

	public static QueryClassificationDictionaryJobDefinition GetJob(SearchServiceApplication application)
	{
		return SearchJobDefinitionBase.GetJob<QueryClassificationDictionaryJobDefinition>(GetJobName(application));
	}

	private static string GetJobName(SearchServiceApplication application)
	{
		return string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetInvariantCultureString(LocStringId.QueryClassificationDictionaryUpdateTimerJobName), new object[1] { string.Format(CultureInfo.InvariantCulture, "[{0}]", new object[1] { ((SPPersistedObject)application).Id }) });
	}

	private static string GetJobTitle(SearchServiceApplication application)
	{
		return string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.QueryClassificationDictionaryUpdateTimerJobName), new object[1] { ((SPPersistedObject)application).DisplayName });
	}

	private QueryClassificationDictionarySettings GetSettings()
	{
		try
		{
			QueryClassificationDictionarySettings queryClassificationDictionarySettings = ((SPPersistedObject)base.SearchApplication).GetChild<QueryClassificationDictionarySettings>(((SPPersistedObject)this).Name);
			if ((SPPersistedObject)(object)queryClassificationDictionarySettings == (SPPersistedObject)null)
			{
				ULS.SendTraceTag(23377236u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Could not retrieve existing Query Classification settings, trying to create ...");
				queryClassificationDictionarySettings = new QueryClassificationDictionarySettings(((SPPersistedObject)this).Name, (SPPersistedObject)(object)base.SearchApplication, Guid.NewGuid());
				((SPPersistedObject)queryClassificationDictionarySettings).Update();
			}
			return queryClassificationDictionarySettings;
		}
		catch (Exception)
		{
			ULS.SendTraceTag(23377237u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Failed to create QueryClassificationDictionaryUpdateSettings");
			throw;
		}
	}

	public override void Delete()
	{
		QueryClassificationDictionarySettings child = ((SPPersistedObject)base.SearchApplication).GetChild<QueryClassificationDictionarySettings>(((SPPersistedObject)this).Name);
		if ((SPPersistedObject)(object)child != (SPPersistedObject)null)
		{
			((SPPersistedObject)child).Delete();
			ULS.SendTraceTag(23377238u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Deleted persisted settings for the timer job QueryClassificationDictionaryUpdateTimerJobDefinition.");
		}
		((SPJobDefinition)this).Delete();
	}

	protected override void ExecuteTimerJob()
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Expected O, but got Unknown
		if (!SearchTaxonomyStore.IsTaxonomyPushFeatureEnabled())
		{
			return;
		}
		if ((SPPersistedObject)(object)base.SearchApplication == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(23377239u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, LogPrefix + "SSA not found. Finish job.");
			return;
		}
		if ((int)((SPPersistedObject)base.SearchApplication).Status != 0)
		{
			ULSEvent.eventQueryClassificationTimerJobFailed.Send(ULS.LogSourceName, applicationId, "Microsoft.QueryClassificationDictionaryCompilationFlow", ULS.CorrelationGetVisibleID(), "Search application status is not online.");
			return;
		}
		if (base.SearchApplication.IsPaused() != 0)
		{
			ULSEvent.eventQueryClassificationTimerJobFailed.Send(ULS.LogSourceName, applicationId, "Microsoft.QueryClassificationDictionaryCompilationFlow", ULS.CorrelationGetVisibleID(), "Search application status is not running.");
			return;
		}
		QueryClassificationDictionarySettings settings = GetSettings();
		SearchTaxonomyStore searchTaxonomyStore = new SearchTaxonomyStore(((SPPersistedObject)base.SearchApplication).Id);
		DateTime latestChangeTimestamp = searchTaxonomyStore.GetLatestChangeTimestamp();
		ULS.SendTraceTag(23377240u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, LogPrefix + "Starting... SSA Name={0}, LastGetChanges={1}, LastConfigUse={2}", ((SPPersistedObject)base.SearchApplication).DisplayName, settings.LastUpdateTime);
		ULSEvent.eventQueryClassificationTimerJobStarted.Send(ULS.LogSourceName, applicationId);
		if (settings.LastUpdateTime < latestChangeTimestamp)
		{
			ULS.SendTraceTag(23377241u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Running compilation...");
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
				settings.LastUpdateTime = latestChangeTimestamp;
				((SPPersistedObject)settings).Update();
				ULSEvent.eventQueryClassificationTimerJobCompleted.Send(ULS.LogSourceName, applicationId);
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
			ULS.SendTraceTag(23377242u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.VerboseEx, "NOT running compilation.");
		}
		ULS.SendTraceTag(23377243u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, LogPrefix + "Finished", ((SPPersistedObject)base.SearchApplication).DisplayName);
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
		ULS.SendTraceTag(23377244u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "QueryClassificationDictionary: Flow evaluation finished in state '{0}'.", val.State);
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
		ULS.SendTraceTag(23377245u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Query Classification Dictionary timer job provisioned");
		SearchJobDefinitionBase.EnsureSearchTimerJob(application, GetJobName(application), () => new QueryClassificationDictionaryJobDefinition(application));
	}

	protected override void ReportError(string message, string stackTrace)
	{
		ULS.SendTraceTag(23377246u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Query Classification Dictionary timer job has failed. Timer job name: '{0}'. Error message: {1} Stack trace: {2}", ((SPPersistedObject)this).Name, message, stackTrace);
	}
}
