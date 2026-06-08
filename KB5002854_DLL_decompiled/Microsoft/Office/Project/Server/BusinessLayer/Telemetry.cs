using System;
using System.Linq;
using Cil;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.GlobalEnums;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Library.Slapi;
using Microsoft.Office.Project.Server.Utility;
using Microsoft.SharePoint;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class Telemetry : BusinessObject
{
	protected class ScenarioDescription
	{
		public string FriendlyName;

		public string PathSegment;

		public bool IsCustomPDP => FriendlyName == "CustomPDP";

		public ScenarioDescription(string friendlyName, string pathSegment)
		{
			FriendlyName = friendlyName;
			PathSegment = pathSegment;
		}
	}

	protected static ScenarioDescription[] ScenarioDescriptions = new ScenarioDescription[32]
	{
		new ScenarioDescription("Admin_AddModifyUser", "/AddModifyUser.aspx"),
		new ScenarioDescription("Admin_EditCustomField", "/EditCustomField.aspx"),
		new ScenarioDescription("Admin_EnterpriseProjectTypeDetails", "/EnterpriseProjectTypeDetails.aspx"),
		new ScenarioDescription("Admin_EnterpriseProjectTypes", "/EnterpriseProjectTypes.aspx"),
		new ScenarioDescription("Admin_WorkflowStages", "/WorkflowStages.aspx"),
		new ScenarioDescription("Approvals", "/Approvals.aspx"),
		new ScenarioDescription("MyTasks", "/Tasks.aspx"),
		new ScenarioDescription("PortfolioStrategy_Prioritizations", "/Prioritizations.aspx"),
		new ScenarioDescription("PortfolioStrategy_ProjectStrategicImpact", "/ProjectStrategicImpact.aspx"),
		new ScenarioDescription("ProjectCenter", "/Projects.aspx"),
		new ScenarioDescription("ProjectDetails", "/projectdetails.aspx"),
		new ScenarioDescription("ProjectInformation", "/projectinformation.aspx"),
		new ScenarioDescription("Project_NewProjectDialog", "/NewProjectDialog.aspx"),
		new ScenarioDescription("PWAHomePage", "/default.aspx"),
		new ScenarioDescription("ResourceAssignments", "/ResourceAssignments.aspx"),
		new ScenarioDescription("ResourceCenter", "/Resources.aspx"),
		new ScenarioDescription("ResourceRequests", "/ResourceRequests.aspx"),
		new ScenarioDescription("ReviewTSDetail", "/ReviewTSDetail.aspx"),
		new ScenarioDescription("RM_BuildTeam", "/BuildTeam.aspx"),
		new ScenarioDescription("RM_CapacityPlanning", "/CapacityPlanning.aspx"),
		new ScenarioDescription("RM_ResAvailability", "/ResAvailability.aspx"),
		new ScenarioDescription("ScheduleWebPart", "/schedule.aspx"),
		new ScenarioDescription("Statusing_StatusApprovalsHistory", "/StatusApprovalsHistory.aspx"),
		new ScenarioDescription("TaskDetails", "/TaskDetails.aspx"),
		new ScenarioDescription("Timesheet_MyTSSummary", "/MyTSSummary.aspx"),
		new ScenarioDescription("Timesheet_SelectTaskDlg", "/SelectTaskDlg.aspx"),
		new ScenarioDescription("Timesheet_TimesheetHistory", "/TimesheetHistory.aspx"),
		new ScenarioDescription("Timesheets", "/Timesheet.aspx"),
		new ScenarioDescription("UserDelegation_ManageDelegations", "/ManageDelegations.aspx"),
		new ScenarioDescription("Views_ProjectPermissions", "/projectpermissions.aspx"),
		new ScenarioDescription("WorkflowStageStatus", "/workflowstagestatus.aspx"),
		new ScenarioDescription("CustomPDP", "/project detail pages")
	};

	public Telemetry(IPlatformContext context)
		: base(context)
	{
	}

	public void RecordClientPerformanceMetrics(string userAgent, string hostName, string pathName, long navigationStart, long unloadEventStart, long unloadEventEnd, long redirectStart, long redirectEnd, long fetchStart, long domainLookupStart, long domainLookupEnd, long connectStart, long connectEnd, long requestStart, long responseStart, long responseEnd, long domLoading, long domInteractive, long domContentLoadedEventStart, long domContentLoadedEventEnd, long domComplete, long loadEventStart, long loadEventEnd, int redirectCount, int navigationType, int scriptResourceCount, long scriptResourceDownloadStart, long scriptResourceDownloadEnd, int themeResourceCount, long themeResourceDownloadStart, long themeResourceDownloadEnd, int imageResourceCount, long imageResourceDownloadStart, long imageResourceDownloadEnd, int estimatedNetworkLatency)
	{
		ProjectWindowPerformanceLog.WriteLog(userAgent, hostName, pathName, navigationStart, unloadEventStart, unloadEventEnd, redirectStart, redirectEnd, fetchStart, domainLookupStart, domainLookupEnd, connectStart, connectEnd, requestStart, responseStart, responseEnd, domLoading, domInteractive, domContentLoadedEventStart, domContentLoadedEventEnd, domComplete, loadEventStart, loadEventEnd, redirectCount, navigationType, scriptResourceCount, scriptResourceDownloadStart, scriptResourceDownloadEnd, themeResourceCount, themeResourceDownloadStart, themeResourceDownloadEnd, imageResourceCount, imageResourceDownloadStart, imageResourceDownloadEnd);
		LogMetricsToGeneva(pathName, navigationStart, loadEventEnd, estimatedNetworkLatency);
	}

	private void LogMetricsToGeneva(string pathName, long navigationStart, long loadEventEnd, int estimatedNetworkLatency)
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Expected O, but got Unknown
		CodeToRunElevated val = null;
		ScenarioDescription scenario = GetScenario(pathName);
		string text = ((scenario != null) ? scenario.FriendlyName : pathName);
		int latencyMs = (int)(loadEventEnd - navigationStart);
		string errorInfo = null;
		if (scenario != null && scenario.IsCustomPDP)
		{
			if (val == null)
			{
				val = (CodeToRunElevated)delegate
				{
					//IL_0023: Unknown result type (might be due to invalid IL or missing references)
					//IL_0028: Unknown result type (might be due to invalid IL or missing references)
					//IL_002e: Expected O, but got Unknown
					SPSite val2 = new SPSite(_context.Site.ID, _context.UrlZone);
					try
					{
						SPList pDPListObject = PDPUtility.GetPDPListObject(val2);
						if (pDPListObject != null)
						{
							PDPListItem[] allPdpListItems = PDPListItem.GetAllPdpListItems(pDPListObject);
							PDPListItem pDPListItem = allPdpListItems.FirstOrDefault((PDPListItem pdp) => pathName.ToLower().Contains(pdp.UrlName.ToLower()));
							if (pDPListItem != null)
							{
								errorInfo = "PDPID: " + pDPListItem.UniqueId.ToString();
							}
						}
					}
					finally
					{
						((IDisposable)val2)?.Dispose();
					}
				};
			}
			SPSecurity.RunWithElevatedPrivileges(val);
		}
		GenevaLogger.LogGenevaEvent(_context, SPFeatureId.Project_EUPL, text, latencyMs, (QosErrorType)0, "Success", null, errorInfo);
		if (estimatedNetworkLatency > 0)
		{
			GenevaLogger.LogGenevaEvent(_context, SPFeatureId.Project_EUPL, text + "_TotalNetworkLatency", estimatedNetworkLatency, (QosErrorType)0, "Success");
		}
	}

	protected static ScenarioDescription GetScenario(string pathName)
	{
		pathName = Uri.UnescapeDataString(pathName);
		ScenarioDescription[] scenarioDescriptions = ScenarioDescriptions;
		foreach (ScenarioDescription scenarioDescription in scenarioDescriptions)
		{
			if (pathName.IndexOf(scenarioDescription.PathSegment, StringComparison.OrdinalIgnoreCase) >= 0)
			{
				return scenarioDescription;
			}
		}
		return null;
	}
}
