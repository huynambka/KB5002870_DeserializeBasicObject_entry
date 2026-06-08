using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using Microsoft.Ceres.ContentEngine.ComponentClient;
using Microsoft.Ceres.ContentEngine.Services.ContentIntegrationEngine;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.NlpBase.Diagnostics;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.lib.OM.Administration;

internal class QueryLogsQuerySuggestionProvider : IQuerySuggestionProvider
{
	private const string FlowName = "Microsoft.QuerySuggestionsQueryLogsFlow";

	private const string DictionaryName = "Microsoft.QuerySuggestions.QueryLogs";

	private IDictionary<string, string> parameters = new Dictionary<string, string>();

	private SearchServiceApplication searchServiceApplication;

	private static readonly TimeSpan MaxFlowExecutionTime = new TimeSpan(1, 0, 0);

	private static readonly TimeSpan PollingInterval = TimeSpan.FromMilliseconds(500.0);

	private bool isConfigured;

	private FlowExecutionInfo lastExecutionInfo;

	public bool Enabled { get; set; }

	public string GetFlowName()
	{
		return "Microsoft.QuerySuggestionsQueryLogsFlow";
	}

	public string GetDictionaryName()
	{
		return "Microsoft.QuerySuggestions.QueryLogs";
	}

	public FlowExecutionInfo GetLastExecutionInfo()
	{
		return lastExecutionInfo;
	}

	public void Execute(CtsConnection connection)
	{
		//IL_0229: Unknown result type (might be due to invalid IL or missing references)
		//IL_022f: Invalid comparison between Unknown and I4
		//IL_0235: Unknown result type (might be due to invalid IL or missing references)
		//IL_023b: Invalid comparison between Unknown and I4
		//IL_0268: Unknown result type (might be due to invalid IL or missing references)
		lastExecutionInfo = null;
		if (!isConfigured)
		{
			ULS.SendTraceTag(3678417u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "QS: Cannot execute query suggestion provider: 'QueryLogsQuerySuggestionProvider' since it has not been configured yet.");
			return;
		}
		ULS.SendTraceTag(3678418u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Entering query logs query suggestion provider.");
		parameters["Correlation"] = Guid.NewGuid().ToString();
		FlowExecutionInfo val = connection.StartFlow("Microsoft.QuerySuggestionsQueryLogsFlow", parameters);
		if (val == null)
		{
			string text = StringResourceManager.GetString(LocStringId.DictionaryUpdateJobDefinition_CouldNotStartDeploymentFlow);
			ULSEvent.eventLinguisticsDictionaryDeploymentFailed.Send(ULS.LogSourceName, parameters["Correlation"], ((SPPersistedObject)searchServiceApplication).Id, parameters["DictionaryName"], ((object)(Components)0).ToString(), text);
			return;
		}
		ULSEvent.eventLinguisticsDictionaryDeploymentStarted.Send(ULS.LogSourceName, parameters["Correlation"], ((SPPersistedObject)searchServiceApplication).Id, parameters["DictionaryName"], "", val.FlowIdentifier, "Microsoft.QuerySuggestionsQueryLogsFlow");
		DateTime utcNow = DateTime.UtcNow;
		while ((int)val.State == 4)
		{
			TimeSpan timeSpan = DateTime.UtcNow - utcNow;
			if (timeSpan > MaxFlowExecutionTime)
			{
				string text2 = string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString(LocStringId.DictionaryUpdateJobDefinition_Format_FlowExceededMaximumProcessingTime), new object[2] { val.Name, MaxFlowExecutionTime });
				text2 = ((!connection.AbortFlow(val)) ? (text2 + string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString(LocStringId.DictionaryUpdateJobDefinition_Format_FailedToStopFlow), new object[1] { val.FlowIdentifier })) : (text2 + StringResourceManager.GetString(LocStringId.DictionaryUpdateJobDefinition_FlowAborted)));
				ULSEvent.eventLinguisticsDictionaryDeploymentFailed.Send(ULS.LogSourceName, parameters["Correlation"], ((SPPersistedObject)searchServiceApplication).Id, parameters["DictionaryName"], ((object)(Components)0).ToString(), text2);
				return;
			}
			Thread.Sleep(PollingInterval);
			val = connection.GetFlowStatus();
			DataVerification.ThrowIfNull(val, "info");
		}
		if ((int)val.State != 8)
		{
			string text3 = string.Format(CultureInfo.InvariantCulture, "Deployment (flow:{0}) for query suggestion dictionary {1} did not complete successfully. Flow execution state was: {2}. Failure: {3}, Cause: {4}.", "Microsoft.QuerySuggestionsQueryLogsFlow", "Microsoft.QuerySuggestions.QueryLogs", val.State, val.FailMessage, val.FailCause);
			ULSEvent.eventLinguisticsDictionaryDeploymentFailed.Send(ULS.LogSourceName, parameters["Correlation"], ((SPPersistedObject)searchServiceApplication).Id, parameters["DictionaryName"], ((object)(Components)0).ToString(), text3);
		}
		else
		{
			lastExecutionInfo = val;
			ULSEvent.eventLinguisticsDictionaryDeploymentCompleted.Send(ULS.LogSourceName, parameters["Correlation"], ((SPPersistedObject)searchServiceApplication).Id, parameters["DictionaryName"], "", val.FlowIdentifier, "Microsoft.QuerySuggestionsQueryLogsFlow");
			ULS.SendTraceTag(3678419u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Leaving query logs query suggestion provider.");
		}
	}

	public void Configure(SearchServiceApplication ssa)
	{
		searchServiceApplication = ssa;
		parameters["ConnectionString"] = ssa.SearchSettingsDatabaseConnectionString;
		parameters["SearchServiceApplicationId"] = ((SPPersistedObject)ssa).Id.ToString();
		parameters["InjectSystemInfoOperators"] = "false";
		parameters["DictionaryName"] = "Microsoft.QuerySuggestions.QueryLogs";
		isConfigured = true;
	}
}
