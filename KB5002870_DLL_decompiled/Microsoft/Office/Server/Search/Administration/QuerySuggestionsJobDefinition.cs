using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.Ceres.ContentEngine.ComponentClient;
using Microsoft.Ceres.CoreServices.Tools.Management.Client;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Flighting;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.lib.OM.Administration;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[Guid("401F0D58-F594-4D57-9B96-8E88AD101CA8")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class QuerySuggestionsJobDefinition : SearchJobDefinitionBase
{
	internal class PersistedQuerySuggestionsSettings : SPPersistedObject
	{
		[Persisted]
		private long lastCheckedAsTicks;

		private static readonly DateTime InitialLastChecked = new DateTime(1754, 1, 1, 0, 0, 0, DateTimeKind.Utc);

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

		public PersistedQuerySuggestionsSettings()
		{
		}

		public PersistedQuerySuggestionsSettings(string name, SPPersistedObject parent, Guid id)
			: base(name, parent, id)
		{
		}
	}

	private const string FeatureName = "QuerySuggestionsDictionaries";

	private static readonly string JobName = StringResourceManager.GetInvariantCultureString(LocStringId.QuerySuggestionsJobDefinition_Title);

	private List<IQuerySuggestionProvider> providers = new List<IQuerySuggestionProvider>();

	private bool providersRegistered;

	public override string DisplayName => StringResourceManager.GetString(LocStringId.QuerySuggestionsJobDefinition_Title);

	public override string Description => StringResourceManager.GetString(LocStringId.QuerySuggestionsJobDefinition_Description);

	public QuerySuggestionsJobDefinition()
	{
	}

	public QuerySuggestionsJobDefinition(SearchServiceApplication application)
		: base(GetJobName((SPPersistedObject)(object)application), GetJobTitle((SPPersistedObject)(object)application), application, SearchJobDefinitionBase.GetServer(application), (SPJobLockType)0)
	{
	}

	public static QuerySuggestionsJobDefinition GetJob(SearchServiceApplication application)
	{
		return SearchJobDefinitionBase.GetJob<QuerySuggestionsJobDefinition>(GetJobName((SPPersistedObject)(object)application));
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
		val.BeginHour = 3;
		val.BeginMinute = 0;
		val.EndHour = 6;
		val.EndMinute = 0;
		((SPJobDefinition)this).Schedule = (SPSchedule)(object)val;
	}

	public override void Delete()
	{
		PersistedQuerySuggestionsSettings child = ((SPPersistedObject)base.SearchApplication).GetChild<PersistedQuerySuggestionsSettings>(((SPPersistedObject)this).Name);
		if ((SPPersistedObject)(object)child != (SPPersistedObject)null)
		{
			((SPPersistedObject)child).Delete();
			ULS.SendTraceTag(3678421u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Deleted persisted settings for the timer job QuerySuggestionsJobDefinition.");
		}
		((SPJobDefinition)this).Delete();
	}

	private void RegisterQuerySuggestionProviders()
	{
		providers.Add(new QueryLogsQuerySuggestionProvider());
		foreach (IQuerySuggestionProvider provider in providers)
		{
			provider.Configure(base.SearchApplication);
			ULS.SendTraceTag(3678422u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Registered query suggestion provider: {0}.", provider.GetDictionaryName());
		}
	}

	protected override void ExecuteTimerJob()
	{
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Expected O, but got Unknown
		bool flag = VariantConfiguration.IsFeatureEnabled((ExpFeatureId)14);
		ULS.SendTraceTag(3678423u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "QuerySuggestionsJobDefinition: Enabled: {0}", flag);
		if (!flag)
		{
			return;
		}
		if (!providersRegistered)
		{
			RegisterQuerySuggestionProviders();
			providersRegistered = true;
		}
		if ((SPPersistedObject)(object)base.SearchApplication == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(3678424u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "QuerySuggestionsJobDefinition: Search application with ID='{0}' wasn't found.", applicationId);
			return;
		}
		if ((int)((SPPersistedObject)base.SearchApplication).Status != 0)
		{
			ULSEvent.eventLinguisticsQuerySuggestionsTimerJobFailed.Send(ULS.LogSourceName, applicationId, "QuerySuggestionsDictionaries", ULS.CorrelationGetVisibleID(), "Search application status is not online.");
			return;
		}
		if (base.SearchApplication.IsPaused() != 0)
		{
			if (base.SearchApplication.IsPaused() != 2)
			{
				ULSEvent.eventLinguisticsQuerySuggestionsTimerJobFailed.Send(ULS.LogSourceName, applicationId, "QuerySuggestionsDictionaries", ULS.CorrelationGetVisibleID(), "Search application status is paused.");
				return;
			}
			ULS.SendTraceTag(3678425u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "{0}: Search application is in backup/restore state.", JobName);
		}
		ULSEvent.eventLinguisticsQuerySuggestionsTimerJobStarted.Send(ULS.LogSourceName, applicationId);
		try
		{
			SystemClient systemClient = base.SearchApplication.GetSystemClient();
			try
			{
				CtsConnection val = new CtsConnection(systemClient);
				try
				{
					foreach (IQuerySuggestionProvider provider in providers)
					{
						provider.Execute(val);
					}
					providers.Count((IQuerySuggestionProvider querySuggestionProvider) => querySuggestionProvider.GetLastExecutionInfo() != null && (int)querySuggestionProvider.GetLastExecutionInfo().State == 8);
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
			ULSEvent.eventLinguisticsQuerySuggestionsTimerJobFailed.Send(ULS.LogSourceName, applicationId, "QuerySuggestionsDictionaries", ULS.CorrelationGetVisibleID(), ex.ToString());
			throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString(LocStringId.DictionaryUpdateJobDefinition_Format_FlowFailed), new object[2]
			{
				"QuerySuggestionsDictionaries",
				ULS.CorrelationGetVisibleID()
			}));
		}
		ULSEvent.eventLinguisticsQuerySuggestionsTimerJobCompleted.Send(ULS.LogSourceName, applicationId);
	}

	public static void EnsureJob(SearchServiceApplication application)
	{
		SearchJobDefinitionBase.EnsureSearchTimerJob(application, JobName, () => new QuerySuggestionsJobDefinition(application));
	}
}
