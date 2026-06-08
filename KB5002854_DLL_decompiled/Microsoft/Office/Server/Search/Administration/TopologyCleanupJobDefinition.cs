using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[Guid("26985B72-2AAD-4551-B1A1-13274E3C311A")]
[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class TopologyCleanupJobDefinition : SearchJobDefinitionBase
{
	private static readonly Guid TopologyCleanupKillSwitch = new Guid("2A3A75A2-1FA5-4A4E-B910-B16C7D233199");

	private static readonly int DurationLastRetainedInactiveTopologyInDays = -30;

	public override string Description => "Periodically cleans up the Topology State tables to remove old inactive topologies.";

	public override string DisplayName
	{
		get
		{
			string arg = string.Empty;
			if ((SPPersistedObject)(object)base.SearchApplication != (SPPersistedObject)null && !string.IsNullOrEmpty(((SPPersistedObject)base.SearchApplication).DisplayName))
			{
				arg = ((SPPersistedObject)base.SearchApplication).DisplayName;
			}
			return $"Topology State Cleanup for Search Application {arg}.";
		}
	}

	public TopologyCleanupJobDefinition()
	{
	}

	public TopologyCleanupJobDefinition(SearchServiceApplication application)
		: base(GetJobName(application), GetJobTitle(application), application, SearchJobDefinitionBase.GetServer(application), (SPJobLockType)0)
	{
		if ((SPPersistedObject)(object)application == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("application");
		}
		applicationId = ((SPPersistedObject)application).Id;
	}

	public static TopologyCleanupJobDefinition GetJob(SearchServiceApplication application)
	{
		return SearchJobDefinitionBase.GetJob<TopologyCleanupJobDefinition>(GetJobName(application));
	}

	private static string GetJobName(SearchServiceApplication application)
	{
		return string.Format(CultureInfo.InvariantCulture, "Topology State Cleanup for Search Application {0}.", new object[1] { ((SPPersistedObject)application).Id.ToString() });
	}

	private static string GetJobTitle(SearchServiceApplication application)
	{
		return string.Format(CultureInfo.InvariantCulture, "Topology State Cleanup for Search Application {0}.", new object[1] { ((SPPersistedObject)application).DisplayName });
	}

	protected override void ExecuteTimerJob()
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		if ((SPPersistedObject)(object)base.SearchApplication == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(21501697u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "TopologyCleanupJobDefinition: Search application with ID='{0}' wasn't found.", applicationId.ToString());
			return;
		}
		if ((int)((SPPersistedObject)base.SearchApplication).Status != 0)
		{
			ULS.SendTraceTag(21501698u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "TopologyCleanupJobDefinition: Search application with ID='{0}' status is not online.", applicationId.ToString());
			return;
		}
		if (SPKillSwitch.IsActivated(TopologyCleanupKillSwitch, "2017-01-26", "FASTSBC_CleanupOldInactiveTopology_KillSwitch"))
		{
			ULS.SendTraceTag(21501699u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "TopologyCleanupJobDefinition: KillSwitch has been activated. Stop executing timer job.");
			return;
		}
		try
		{
			ULS.SendTraceTag(21501700u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "TopologyCleanupJobDefinition: Cleaning MSSTopologyState tables in SearchAdminDatabase of '{0}' application.", ((SPPersistedObject)base.SearchApplication).DisplayName);
			string cmdText = "DELETE FROM MSSTopologyState WHERE CreationDate < @RetainedCreationDate AND State = 0";
			using (SqlCommand sqlCommand = new SqlCommand(cmdText))
			{
				sqlCommand.CommandTimeout = 0;
				sqlCommand.CommandType = CommandType.Text;
				sqlCommand.Parameters.AddWithValue("@RetainedCreationDate", DateTime.Now.AddDays(DurationLastRetainedInactiveTopologyInDays));
				base.SearchApplication.SearchAdminDatabase.SqlSession.ExecuteNonQuery(sqlCommand);
			}
			((SPJobDefinition)this).UpdateProgress(100);
			ULS.SendTraceTag(21501701u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "TopologyCleanupJobDefinition finished for SearchApplication '{0}'.", ((SPPersistedObject)base.SearchApplication).DisplayName);
		}
		catch (SqlException ex)
		{
			ULS.SendExceptionTag(21501702u, ULSCat.msoulscat_SEARCH_Admin, ex, "TopologyCleanupJobDefinition failed with SqlException {0}.", ex.Message);
		}
		catch (Exception ex2)
		{
			ULS.SendExceptionTag(21501703u, ULSCat.msoulscat_SEARCH_Admin, ex2, "TopologyCleanupJobDefinition failed with Exception {0}.", ex2.ToString());
		}
	}

	protected override void SetSchedule()
	{
		((SPJobDefinition)this).Schedule = SPSchedule.FromString("daily between 00:01:00 and 00:33:00");
		((SPPersistedObject)this).Update(true);
	}

	public static void EnsureJob(SearchServiceApplication application)
	{
		if (SPKillSwitch.IsActivated(TopologyCleanupKillSwitch, "2017-01-26", "FASTSBC_CleanupOldInactiveTopology_KillSwitch"))
		{
			ULS.SendTraceTag(21501704u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "TopologyCleanupJobDefinition: KillSwitch has been activated. Skip creating timer job.");
			return;
		}
		SearchJobDefinitionBase.EnsureSearchTimerJob(application, GetJobName(application), () => new TopologyCleanupJobDefinition(application));
	}

	protected override void ReportError(string message, string stackTrace)
	{
		ULS.SendTraceTag(21501705u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Topology Cleanup timer job has failed. Timer job name: '{0}'. Error message: {1} Stack trace: {2}", ((SPPersistedObject)this).Name, message, stackTrace);
	}
}
