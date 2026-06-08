using System;
using System.Data;
using System.Data.SqlClient;
using System.Runtime.InteropServices;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.RankerTuning;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Administration;

[Guid("898f4530-07c7-4ae2-af16-8743fb8c09c3")]
internal sealed class PrepareQuerySuggestionsJobDefinition : SPJobDefinition
{
	private static readonly string ScheduleString = "daily between 01:00:00 and 23:30:00";

	private static readonly string LogPrefix = "Prepare query suggestions job: ";

	private static readonly string PrepareQuerySuggestionsJobDefinitionName = StringResourceManager.GetInvariantCultureString(LocStringId.PrepareQuerySuggestionsJobDefinition_Title);

	public override string DisplayName => StringResourceManager.GetString(LocStringId.PrepareQuerySuggestionsJobDefinition_Title);

	public override string Description => StringResourceManager.GetString(LocStringId.PrepareQuerySuggestionsJobDefinition_Description);

	public PrepareQuerySuggestionsJobDefinition()
	{
	}

	internal PrepareQuerySuggestionsJobDefinition(SearchService service)
		: base(PrepareQuerySuggestionsJobDefinitionName, (SPService)(object)service, (SPServer)null, (SPJobLockType)2)
	{
		((SPJobDefinition)this).Schedule = SPSchedule.FromString(ScheduleString);
	}

	public override void Provision()
	{
		ULS.SendTraceTag(1684682874u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Provision PrepareQuerySuggestionsJob: Begin ({0}).", ((SPJobDefinition)this).IsDisabled ? "Disabled" : "Enabled");
		if (((SPJobDefinition)this).IsDisabled)
		{
			((SPJobDefinition)this).IsDisabled = false;
			((SPPersistedObject)this).Update();
		}
		ULS.SendTraceTag(1684683056u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Provision PrepareQuerySuggestionsJob: End.");
	}

	public override void Unprovision()
	{
		if (!((SPJobDefinition)this).IsDisabled)
		{
			((SPJobDefinition)this).IsDisabled = true;
			((SPPersistedObject)this).Update();
		}
	}

	public override void Execute(Guid targetInstanceId)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(1684683057u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, LogPrefix + "Beginning execution.");
		if ((int)((SPPersistedObject)this).Status != 0 || (int)((SPPersistedObject)((SPJobDefinition)this).Service).Status != 0)
		{
			return;
		}
		try
		{
			PrepareQueriesForQuerySuggestions prepareQueriesForQuerySuggestions = new PrepareQueriesForQuerySuggestions();
			foreach (SearchServiceApplication item in (SPPersistedObjectCollection<SPServiceApplication>)(object)SearchService.Service.SearchApplications)
			{
				try
				{
					if ((SPPersistedObject)(object)item == (SPPersistedObject)null)
					{
						continue;
					}
					if ((int)((SPPersistedObject)item).Status != 0 || (int)((SPPersistedObject)item.SearchAdminDatabase).Status != 0)
					{
						ULS.SendTraceTag(1684683058u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, LogPrefix + "Skipping aplication '{0}' because it is offline", ((SPPersistedObject)item).Name);
						continue;
					}
					if (PrepareQueriesForQuerySuggestions.PreProcessQueries(item))
					{
						prepareQueriesForQuerySuggestions.PrepareLocalQueries(item);
						prepareQueriesForQuerySuggestions.PostProcessQueries(item);
						prepareQueriesForQuerySuggestions.UpdatePopularQueryBloomFilters(item);
					}
					else
					{
						ULS.SendTraceTag(1955846u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, LogPrefix + "Skipping query suggestion processing for application '{0}' because it is disabled", ((SPPersistedObject)item).Name);
					}
					DoTuningToolCleanup(item);
				}
				catch (SqlException ex)
				{
					ULS.SendTraceTag(1684683059u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, LogPrefix + "Error preparing query suggestions for application {0} : {1}", ((SPPersistedObject)item).Name, Logs.ExceptionInfo((Exception)ex));
				}
			}
			foreach (SearchServiceApplication item2 in (SPPersistedObjectCollection<SPServiceApplication>)(object)SearchService.Service.SearchApplications)
			{
				try
				{
					ResultBlockRankingModelUpdate resultBlockRankingModelUpdate = new ResultBlockRankingModelUpdate();
					resultBlockRankingModelUpdate.Execute(item2);
				}
				catch (SqlException ex2)
				{
					ULS.SendTraceTag(1394527u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, LogPrefix + "Error updating block ranking models from query logs in PrepreQueries timer job {0} : {1}", ((SPPersistedObject)item2).Name, Logs.ExceptionInfo((Exception)ex2));
				}
			}
		}
		catch (SqlException ex3)
		{
			ULS.SendTraceTag(1684683060u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, LogPrefix + "Error preparing query suggesions. {0}", Logs.ExceptionInfo((Exception)ex3));
		}
		ULS.SendTraceTag(1684683061u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, LogPrefix + "Executed successfully.");
	}

	internal void DoTuningToolCleanup(SearchServiceApplication searchApp)
	{
		ULS.SendTraceTag(1394595u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "TuningToolCleanupJobDefinition started for SearchApplication '{0}'.", ((SPPersistedObject)searchApp).DisplayName);
		int cleanupJobPeriodicityInDays = RankerTuningConstants.CleanupJobPeriodicityInDays;
		try
		{
			using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_TuningToolCleanup");
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.Parameters.Add("@CleanupInterval", SqlDbType.Int).Value = cleanupJobPeriodicityInDays;
			searchApp.SearchSettingsStoreSqlSession.ExecuteNonQuery(sqlCommand);
		}
		catch (SqlException ex)
		{
			ULS.SendExceptionTag(1394624u, ULSCat.msoulscat_SEARCH_Admin, ex, "TuningToolCleanupTimerJob failed with SqlException {0}.", ex.Message);
		}
		ULS.SendTraceTag(1394625u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "TuningToolCleanupTimerJob finished for SearchApplication '{0}'.", ((SPPersistedObject)searchApp).DisplayName);
	}

	internal static void EnsureInstantiated(SearchService service)
	{
		PrepareQuerySuggestionsJobDefinition value = ((SPPersistedObjectCollection<SPJobDefinition>)(object)((SPService)service).JobDefinitions).GetValue<PrepareQuerySuggestionsJobDefinition>(PrepareQuerySuggestionsJobDefinitionName);
		if ((SPPersistedObject)null == (SPPersistedObject)(object)value)
		{
			ULS.SendTraceTag(1684683062u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, LogPrefix + "Creating new job.");
			value = new PrepareQuerySuggestionsJobDefinition(service);
			((SPPersistedObject)value).Update(true);
		}
	}
}
