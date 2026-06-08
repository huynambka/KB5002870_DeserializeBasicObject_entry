using System;
using System.Collections.Generic;
using System.Globalization;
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

[Guid("47F68B2A-1145-42F5-99D3-D018D13F853E")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SpellingDictionaryUpdateJobDefinition : SearchJobDefinitionBase
{
	private const int WaitForFlowSleepTime = 10000;

	private const string DictionaryName = "Microsoft.System_Dictionaries_Spellcheck_align";

	internal const string FlowName = "Microsoft.ContentAlignmentFlow";

	private static readonly string JobName = StringResourceManager.GetInvariantCultureString(LocStringId.SpellingDictionaryUpdateJobDefinition_Title);

	private TimeSpan MaxFlowExecutionTime { get; set; }

	public override string DisplayName => StringResourceManager.GetString(LocStringId.SpellingDictionaryUpdateJobDefinition_Title);

	public override string Description => StringResourceManager.GetString(LocStringId.SpellingDictionaryUpdateJobDefinition_Description);

	public SpellingDictionaryUpdateJobDefinition()
	{
	}

	public SpellingDictionaryUpdateJobDefinition(SearchServiceApplication application)
		: base(GetJobName((SPPersistedObject)(object)application), GetJobTitle((SPPersistedObject)(object)application), application, SearchJobDefinitionBase.GetServer(application), (SPJobLockType)2)
	{
	}

	public static SpellingDictionaryUpdateJobDefinition GetJob(SearchServiceApplication application)
	{
		return SearchJobDefinitionBase.GetJob<SpellingDictionaryUpdateJobDefinition>(GetJobName((SPPersistedObject)(object)application));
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
		SPDailySchedule val = new SPDailySchedule();
		val.BeginHour = 1;
		val.BeginMinute = 0;
		val.EndHour = 3;
		val.EndMinute = 30;
		((SPJobDefinition)this).Schedule = (SPSchedule)(object)val;
	}

	internal static void EnsureJob(SearchServiceApplication application)
	{
		SearchJobDefinitionBase.EnsureSearchTimerJob(application, JobName, () => new SpellingDictionaryUpdateJobDefinition(application));
	}

	public override void Provision()
	{
		ULSEvent.eventLinguisticsSpellingDictionaryUpdateTimerJobStatusChanged.Send(ULS.LogSourceName, "provisioned");
		((SPPersistedObject)this).Provision();
	}

	public override void Unprovision()
	{
		ULSEvent.eventLinguisticsSpellingDictionaryUpdateTimerJobStatusChanged.Send(ULS.LogSourceName, "unprovisioned");
		((SPPersistedObject)this).Unprovision();
	}

	public override void Delete()
	{
		PersistedSpellingDictionaryUpdateSettings child = ((SPPersistedObject)base.SearchApplication).GetChild<PersistedSpellingDictionaryUpdateSettings>(((SPPersistedObject)this).Name);
		if ((SPPersistedObject)(object)child != (SPPersistedObject)null)
		{
			((SPPersistedObject)child).Delete();
			ULS.SendTraceTag(2409308u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Deleted persisted settings for the timer job SpellingDictionaryUpdateJobDefinition.");
		}
		((SPJobDefinition)this).Delete();
	}

	protected override void ExecuteTimerJob()
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_037a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0381: Expected O, but got Unknown
		if ((SPPersistedObject)(object)base.SearchApplication == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(1393041u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "{0}: Search application with ID='{1}' wasn't found.", JobName, applicationId);
			return;
		}
		if ((int)((SPPersistedObject)base.SearchApplication).Status != 0)
		{
			ULSEvent.eventLinguisticsSpellingDictionaryUpdateTimerJobFailed.Send(ULS.LogSourceName, applicationId, "Microsoft.ContentAlignmentFlow", ULS.CorrelationGetVisibleID(), "Search application status is not online.");
			ULSEvent.eventLinguisticsSpellingDictionaryUpdateTimerJobFailedMonitoring.Send(ULS.LogSourceName, applicationId, "Microsoft.ContentAlignmentFlow", ULS.CorrelationGetVisibleID(), "Search application status is not online.");
			return;
		}
		if (base.SearchApplication.IsPaused() != 0)
		{
			if (base.SearchApplication.IsPaused() != 2)
			{
				ULSEvent.eventLinguisticsSpellingDictionaryUpdateTimerJobFailed.Send(ULS.LogSourceName, applicationId, "Microsoft.ContentAlignmentFlow", ULS.CorrelationGetVisibleID(), "Search application status is paused.");
				ULSEvent.eventLinguisticsSpellingDictionaryUpdateTimerJobFailedMonitoring.Send(ULS.LogSourceName, applicationId, "Microsoft.ContentAlignmentFlow", ULS.CorrelationGetVisibleID(), "Search application status is paused.");
				return;
			}
			ULS.SendTraceTag(1393044u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "{0}: Search application is in backup/restore state.", JobName);
		}
		ULS.SendTraceTag(1393045u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "{0}: Started for SearchApplication '{1}'.", JobName, ((SPPersistedObject)base.SearchApplication).DisplayName);
		ULSEvent.eventLinguisticsSpellingDictionaryUpdateTimerJobStarted.Send(ULS.LogSourceName, applicationId);
		LinguisticComponentsStatusProperties linguisticComponentsStatusProperties = new LinguisticComponentsStatusProperties(base.SearchApplication);
		if (linguisticComponentsStatusProperties.FailedToRetrieve)
		{
			string text = StringResourceManager.GetString(LocStringId.LinguisticComponentsStatusProperties_FailedToRetrieveProperties);
			ULSEvent.eventLinguisticsSpellingDictionaryUpdateTimerJobFailed.Send(ULS.LogSourceName, applicationId, "Microsoft.ContentAlignmentFlow", ULS.CorrelationGetVisibleID(), text);
			ULSEvent.eventLinguisticsSpellingDictionaryUpdateTimerJobFailedMonitoring.Send(ULS.LogSourceName, applicationId, "Microsoft.ContentAlignmentFlow", ULS.CorrelationGetVisibleID(), text);
			throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString(LocStringId.SpellingDictionaryUpdateJobDefinition_Format_FailedToRetrieveProperties), new object[2]
			{
				text,
				ULS.CorrelationGetVisibleID()
			}));
		}
		if (!linguisticComponentsStatusProperties.QuerySpellingEnabled)
		{
			ULS.SendTraceTag(2101703u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "{0}: Query spelling correction is not enabled in LinguisticComponentsStatusProperties (value: {1}), not running flow.", JobName, linguisticComponentsStatusProperties.QuerySpellingEnabled);
			ULSEvent.eventLinguisticsSpellingDictionaryUpdateTimerJobCompleted.Send(ULS.LogSourceName, applicationId);
			return;
		}
		QuerySpellingCorrectionProperties querySpellingCorrectionProperties = new QuerySpellingCorrectionProperties(base.SearchApplication);
		if (querySpellingCorrectionProperties.FailedToRetrieve)
		{
			string text2 = StringResourceManager.GetString(LocStringId.QuerySpellingCorrectionProperties_FailedToRetrieveProperties);
			ULSEvent.eventLinguisticsSpellingDictionaryUpdateTimerJobFailed.Send(ULS.LogSourceName, applicationId, "Microsoft.ContentAlignmentFlow", ULS.CorrelationGetVisibleID(), text2);
			ULSEvent.eventLinguisticsSpellingDictionaryUpdateTimerJobFailedMonitoring.Send(ULS.LogSourceName, applicationId, "Microsoft.ContentAlignmentFlow", ULS.CorrelationGetVisibleID(), text2);
			throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString(LocStringId.SpellingDictionaryUpdateJobDefinition_Format_FailedToRetrieveProperties), new object[2]
			{
				text2,
				ULS.CorrelationGetVisibleID()
			}));
		}
		if (!querySpellingCorrectionProperties.ContentAlignmentEnabled)
		{
			ULS.SendTraceTag(1626247u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "{0}: Content alignment is not enabled in QuerySpellingCorrectionProperties (value: {1}), not running flow.", JobName, querySpellingCorrectionProperties.ContentAlignmentEnabled);
			ULSEvent.eventLinguisticsSpellingDictionaryUpdateTimerJobCompleted.Send(ULS.LogSourceName, applicationId);
			return;
		}
		MaxFlowExecutionTime = querySpellingCorrectionProperties.MaxProcessingTime;
		try
		{
			SystemClient systemClient = base.SearchApplication.AnalyticsTopology.GetSystemClient();
			try
			{
				CtsConnection val = new CtsConnection(systemClient);
				try
				{
					ULS.SendTraceTag(1439173u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "{0}: Connected to client", JobName);
					RunFlow(val, querySpellingCorrectionProperties);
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
			ULSEvent.eventLinguisticsSpellingDictionaryUpdateTimerJobFailed.Send(ULS.LogSourceName, applicationId, "Microsoft.ContentAlignmentFlow", ULS.CorrelationGetVisibleID(), ex.ToString());
			ULSEvent.eventLinguisticsSpellingDictionaryUpdateTimerJobFailedMonitoring.Send(ULS.LogSourceName, applicationId, "Microsoft.ContentAlignmentFlow", ULS.CorrelationGetVisibleID(), ex.ToString());
			throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString(LocStringId.DictionaryUpdateJobDefinition_Format_FlowFailed), new object[2]
			{
				"Microsoft.ContentAlignmentFlow",
				ULS.CorrelationGetVisibleID()
			}));
		}
		ULSEvent.eventLinguisticsSpellingDictionaryUpdateTimerJobCompleted.Send(ULS.LogSourceName, applicationId);
	}

	private void RunFlow(CtsConnection connection, QuerySpellingCorrectionProperties properties)
	{
		//IL_02e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02eb: Invalid comparison between Unknown and I4
		//IL_02f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f7: Invalid comparison between Unknown and I4
		//IL_0472: Unknown result type (might be due to invalid IL or missing references)
		//IL_0312: Unknown result type (might be due to invalid IL or missing references)
		PersistedSpellingDictionaryUpdateSettings settings = GetSettings();
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("InjectSystemInfoOperators", "false");
		dictionary.Add("InjectEventOperators", "false");
		dictionary.Add("Correlation", Guid.NewGuid().ToString());
		dictionary.Add("Transformation", properties.DiacriticsInSuggestionsEnabled ? "UnicodeTransformationsAndLowercase" : "UnicodeTransformationsAndLowercaseDiacriticsRemove");
		Dictionary<string, string> dictionary2 = dictionary;
		FlowExecutionInfo val = connection.StartFlow("Microsoft.ContentAlignmentFlow", (IDictionary<string, string>)dictionary2);
		if (val == null)
		{
			string text = StringResourceManager.GetString(LocStringId.DictionaryUpdateJobDefinition_CouldNotStartDeploymentFlow);
			ULSEvent.eventLinguisticsDictionaryDeploymentFailed.Send(ULS.LogSourceName, dictionary2["Correlation"], applicationId, "Microsoft.System_Dictionaries_Spellcheck_align", ((object)(Components)0).ToString(), text);
			ULSEvent.eventLinguisticsDictionaryDeploymentFailedMonitoring.Send(ULS.LogSourceName, dictionary2["Correlation"], applicationId, "Microsoft.System_Dictionaries_Spellcheck_align", ((object)(Components)0).ToString(), text);
			throw new ArgumentException(text);
		}
		ULSEvent.eventLinguisticsDictionaryDeploymentStarted.Send(ULS.LogSourceName, dictionary2["Correlation"], applicationId, "Microsoft.System_Dictionaries_Spellcheck_align", string.Empty, val.FlowIdentifier, "Microsoft.ContentAlignmentFlow");
		ULSEvent.eventLinguisticsDictionaryDeploymentStartedMonitoring.Send(ULS.LogSourceName, dictionary2["Correlation"], applicationId, "Microsoft.System_Dictionaries_Spellcheck_align", string.Empty, val.FlowIdentifier, "Microsoft.ContentAlignmentFlow");
		ULS.SendTraceTag(1393047u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "{0}: Flow execution started; last runtime: {1}", JobName, settings.LastRunTime);
		DateTime utcNow = DateTime.UtcNow;
		while ((int)val.State == 4)
		{
			if (DateTime.UtcNow - utcNow > MaxFlowExecutionTime)
			{
				string text2 = string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString(LocStringId.DictionaryUpdateJobDefinition_Format_FlowExceededMaximumProcessingTime), new object[2] { val.Name, MaxFlowExecutionTime });
				text2 = ((!connection.AbortFlow(val)) ? (text2 + string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString(LocStringId.DictionaryUpdateJobDefinition_Format_FailedToStopFlow), new object[1] { val.FlowIdentifier })) : (text2 + StringResourceManager.GetString(LocStringId.DictionaryUpdateJobDefinition_FlowAborted)));
				ULSEvent.eventLinguisticsDictionaryDeploymentFailed.Send(ULS.LogSourceName, dictionary2["Correlation"], applicationId, "Microsoft.System_Dictionaries_Spellcheck_align", ((object)(Components)0).ToString(), text2);
				ULSEvent.eventLinguisticsDictionaryDeploymentFailedMonitoring.Send(ULS.LogSourceName, dictionary2["Correlation"], applicationId, "Microsoft.System_Dictionaries_Spellcheck_align", ((object)(Components)0).ToString(), text2);
				throw new InvalidOperationException(text2);
			}
			Thread.Sleep(10000);
			val = connection.GetFlowStatus(true);
			int progressInfo = GetProgressInfo(settings, utcNow);
			if (progressInfo < 100)
			{
				((SPJobDefinition)this).UpdateProgress(progressInfo);
			}
		}
		if ((int)val.State != 8)
		{
			string text3 = string.Format(CultureInfo.InvariantCulture, "Spelling dictionary update failed with flow status: {0}. Failure: {1}, Cause: {2}.", new object[3] { val.State, val.FailMessage, val.FailCause });
			ULSEvent.eventLinguisticsDictionaryDeploymentFailed.Send(ULS.LogSourceName, dictionary2["Correlation"], applicationId, "Microsoft.System_Dictionaries_Spellcheck_align", ((object)(Components)0).ToString(), text3);
			ULSEvent.eventLinguisticsDictionaryDeploymentFailedMonitoring.Send(ULS.LogSourceName, dictionary2["Correlation"], applicationId, "Microsoft.System_Dictionaries_Spellcheck_align", ((object)(Components)0).ToString(), text3);
			throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString(LocStringId.DictionaryUpdateJobDefinition_Format_FlowFailed), new object[2]
			{
				"Microsoft.ContentAlignmentFlow",
				dictionary2["Correlation"]
			}));
		}
		ULSEvent.eventLinguisticsDictionaryDeploymentCompleted.Send(ULS.LogSourceName, dictionary2["Correlation"], applicationId, "Microsoft.System_Dictionaries_Spellcheck_align", string.Empty, val.FlowIdentifier, "Microsoft.ContentAlignmentFlow");
		ULSEvent.eventLinguisticsDictionaryDeploymentCompletedMonitoring.Send(ULS.LogSourceName, dictionary2["Correlation"], applicationId, "Microsoft.System_Dictionaries_Spellcheck_align", string.Empty, val.FlowIdentifier, "Microsoft.ContentAlignmentFlow");
		((SPJobDefinition)this).UpdateProgress(100);
		ULS.SendTraceTag(1393048u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "{0}: Flow execution finished with status {1} at {2}, duration was: {3}", JobName, val.State, val.StopTime, val.StopTime - val.StartTime);
		TimeSpan? timeSpan = val.StopTime - val.StartTime;
		if (!timeSpan.HasValue)
		{
			return;
		}
		settings.LastRunTime = timeSpan.Value.TotalMilliseconds;
		((SPPersistedObject)settings).Update();
		long num = (long)Math.Round(settings.LastRunTime / 1000.0);
		long num2 = 0L;
		long num3 = 0L;
		ULSPerfmonQuery val2 = ULSPerfmonQuery.OpenQuery((PCIDBase)(object)PCID.QuerySpellingDictionaryUpdateDuration, PerformanceCounters.PerfCounterInstance);
		try
		{
			if (val2 != null)
			{
				val2.GetLongValue(ref num2);
			}
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
		ULSPerfmonQuery val3 = ULSPerfmonQuery.OpenQuery((PCIDBase)(object)PCID.QuerySpellingDictionaryUpdates, PerformanceCounters.PerfCounterInstance);
		try
		{
			if (val3 != null)
			{
				val3.GetLongValue(ref num3);
			}
		}
		finally
		{
			((IDisposable)val3)?.Dispose();
		}
		long num4 = (num2 * num3 + num) / (num3 + 1);
		ULS.SendTraceTag(2101704u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "{0}: Updating average runtime in seconds: Old value = {1}, last runtime = {2}, new value = {3}", JobName, num2, num, num4);
		ULS.PerfmonInstanceSet(PerformanceCounters.PerfCounterInstance, (PCIDBase)(object)PCID.QuerySpellingDictionaryUpdateDuration, num4);
		ULS.PerfmonInstanceIncrement(PerformanceCounters.PerfCounterInstance, (PCIDBase)(object)PCID.QuerySpellingDictionaryUpdates, 1L);
	}

	private static int GetProgressInfo(PersistedSpellingDictionaryUpdateSettings persistedSettings, DateTime startTime)
	{
		if (persistedSettings.LastRunTime > 0.0)
		{
			int num = (int)Math.Round((DateTime.UtcNow - startTime).TotalMilliseconds / persistedSettings.LastRunTime * 100.0);
			ULS.SendTraceTag(1393049u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "{0}: Waiting for flow to finish; progress: {1}", JobName, num);
			return num;
		}
		return 50;
	}

	private PersistedSpellingDictionaryUpdateSettings GetSettings()
	{
		try
		{
			PersistedSpellingDictionaryUpdateSettings persistedSpellingDictionaryUpdateSettings = ((SPPersistedObject)base.SearchApplication).GetChild<PersistedSpellingDictionaryUpdateSettings>(JobName);
			if ((SPPersistedObject)(object)persistedSpellingDictionaryUpdateSettings == (SPPersistedObject)null)
			{
				ULS.SendTraceTag(1393050u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "{0}: Could not retrieve existing settings, trying to create ...", JobName);
				persistedSpellingDictionaryUpdateSettings = new PersistedSpellingDictionaryUpdateSettings(JobName, (SPPersistedObject)(object)base.SearchApplication, Guid.NewGuid());
				((SPPersistedObject)persistedSpellingDictionaryUpdateSettings).Update();
			}
			else
			{
				ULS.SendTraceTag(1393051u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "{0}: Found settings; last run time: {1}", JobName, persistedSpellingDictionaryUpdateSettings.LastRunTime);
			}
			return persistedSpellingDictionaryUpdateSettings;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1393052u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "{0}: Failed to create persisted spelling dictionary update settings: {1}", JobName, ex);
			throw;
		}
	}
}
