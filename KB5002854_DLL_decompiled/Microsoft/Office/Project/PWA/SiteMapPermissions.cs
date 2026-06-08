using System;
using System.Collections.Generic;
using Microsoft.Office.Project.Server;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.PWA;

public static class SiteMapPermissions
{
	private static IDictionary<Guid, IEnumerable<Guid>> s_pagePermissionMap = new Dictionary<Guid, IEnumerable<Guid>>
	{
		{
			PageGuid.Category_Main,
			new Guid[1] { PSSecurityGlobalPermission.LogOn }
		},
		{
			PageGuid.Category_Resources,
			new Guid[2]
			{
				PSSecurityGlobalPermission.ViewResourceCenter,
				PSSecurityGlobalPermission.EditStatusReportRequest
			}
		},
		{
			PageGuid.Category_Projects,
			new Guid[3]
			{
				PSSecurityGlobalPermission.ViewProjectCenter,
				PSSecurityGlobalPermission.NewProject,
				PSSecurityGlobalPermission.ViewApprovals
			}
		},
		{
			PageGuid.Category_Settings,
			new Guid[24]
			{
				PSSecurityGlobalPermission.ManageTimeTracking,
				PSSecurityGlobalPermission.ManageTimesheetAndFinancialPeriods,
				PSSecurityGlobalPermission.ManageEnterpriseCustomFields,
				PSSecurityGlobalPermission.ManageWindowsSharePointServices,
				PSSecurityGlobalPermission.ManageCheckIns,
				PSSecurityGlobalPermission.ManageServerConfiguration,
				PSSecurityGlobalPermission.ManageCubeBuildingService,
				PSSecurityGlobalPermission.ManageSecurity,
				PSSecurityGlobalPermission.ManageUsersAndGroups,
				PSSecurityGlobalPermission.ManageActiveDirectorySettings,
				PSSecurityGlobalPermission.ManageEnterpriseCalendars,
				PSSecurityGlobalPermission.CleanupProjectServerDatabase,
				PSSecurityGlobalPermission.SaveEnterpriseGlobal,
				PSSecurityGlobalPermission.ManageServerEvents,
				PSSecurityGlobalPermission.ManageGanttChartAndGroupingFormats,
				PSSecurityGlobalPermission.ManageQueue,
				PSSecurityGlobalPermission.ManageViews,
				PSSecurityGlobalPermission.ManageWorkflow,
				PSSecurityGlobalPermission.ViewTimesheetCenter,
				PSSecurityGlobalPermission.ManagePersonalNotifications,
				PSSecurityGlobalPermission.ManageResourceNotifications,
				PSSecurityGlobalPermission.CanBeDelegate,
				PSSecurityGlobalPermission.ManageMyDelegations,
				PSSecurityGlobalPermission.ManageMyResourceDelegations
			}
		},
		{
			PageGuid.Category_PortfolioOptimizer,
			new Guid[3]
			{
				PSSecurityGlobalPermission.ManagePortfolioAnalyses,
				PSSecurityGlobalPermission.ManageDrivers,
				PSSecurityGlobalPermission.ManagePrioritizations
			}
		},
		{
			PageGuid.Category_ServerSettings,
			new Guid[23]
			{
				PSSecurityGlobalPermission.ManagePersonalNotifications,
				PSSecurityGlobalPermission.ManageResourceNotifications,
				PSSecurityGlobalPermission.CanBeDelegate,
				PSSecurityGlobalPermission.ManageMyDelegations,
				PSSecurityGlobalPermission.ManageMyResourceDelegations,
				PSSecurityGlobalPermission.ManageTimeTracking,
				PSSecurityGlobalPermission.ManageTimesheetAndFinancialPeriods,
				PSSecurityGlobalPermission.ManageEnterpriseCustomFields,
				PSSecurityGlobalPermission.ManageWindowsSharePointServices,
				PSSecurityGlobalPermission.ManageCheckIns,
				PSSecurityGlobalPermission.ManageServerConfiguration,
				PSSecurityGlobalPermission.ManageCubeBuildingService,
				PSSecurityGlobalPermission.ManageSecurity,
				PSSecurityGlobalPermission.ManageUsersAndGroups,
				PSSecurityGlobalPermission.ManageActiveDirectorySettings,
				PSSecurityGlobalPermission.ManageEnterpriseCalendars,
				PSSecurityGlobalPermission.CleanupProjectServerDatabase,
				PSSecurityGlobalPermission.SaveEnterpriseGlobal,
				PSSecurityGlobalPermission.ManageServerEvents,
				PSSecurityGlobalPermission.ManageGanttChartAndGroupingFormats,
				PSSecurityGlobalPermission.ManageQueue,
				PSSecurityGlobalPermission.ManageViews,
				PSSecurityGlobalPermission.ManageWorkflow
			}
		},
		{
			PageGuid.Category_Reports,
			new Guid[1] { PSSecurityGlobalPermission.ViewBusinessIntelligenceLink }
		},
		{
			PageGuid.Default,
			new Guid[1] { PSSecurityGlobalPermission.LogOn }
		},
		{
			PageGuid.MyWork,
			new Guid[1] { PSSecurityGlobalPermission.ViewTaskCenter }
		},
		{
			PageGuid.Timesheet,
			new Guid[1] { PSSecurityGlobalPermission.ViewTimesheetCenter }
		},
		{
			PageGuid.MyTSSummary,
			new Guid[1] { PSSecurityGlobalPermission.ViewTimesheetCenter }
		},
		{
			PageGuid.Tasks,
			new Guid[1] { PSSecurityGlobalPermission.ViewTaskCenter }
		},
		{
			PageGuid.IssueRiskCenter,
			new Guid[1] { PSSecurityGlobalPermission.LogOn }
		},
		{
			PageGuid.Projects,
			new Guid[1] { PSSecurityGlobalPermission.ViewProjectCenter }
		},
		{
			PageGuid.Resources,
			new Guid[1] { PSSecurityGlobalPermission.ViewResourceCenter }
		},
		{
			PageGuid.Resource_Plans,
			new Guid[1] { PSSecurityGlobalPermission.ViewResourcePlan }
		},
		{
			PageGuid.SelfNotification,
			new Guid[1] { PSSecurityGlobalPermission.ManagePersonalNotifications }
		},
		{
			PageGuid.MgrNotification,
			new Guid[1] { PSSecurityGlobalPermission.ManageResourceNotifications }
		},
		{
			PageGuid.Approvals,
			new Guid[1] { PSSecurityGlobalPermission.ViewApprovals }
		},
		{
			PageGuid.NonProjectTime,
			new Guid[1] { PSSecurityGlobalPermission.ViewApprovals }
		},
		{
			PageGuid.Rules,
			new Guid[1] { PSSecurityGlobalPermission.ManageRules }
		},
		{
			PageGuid.LineClass,
			new Guid[1] { PSSecurityGlobalPermission.ManageTimeTracking }
		},
		{
			PageGuid.FiscalPeriod,
			new Guid[1] { PSSecurityGlobalPermission.ManageTimesheetAndFinancialPeriods }
		},
		{
			PageGuid.TimePeriod,
			new Guid[1] { PSSecurityGlobalPermission.ManageTimesheetAndFinancialPeriods }
		},
		{
			PageGuid.TimesheetManagers,
			new Guid[1] { PSSecurityGlobalPermission.ManageTimeTracking }
		},
		{
			PageGuid.TSSettings,
			new Guid[1] { PSSecurityGlobalPermission.ManageTimeTracking }
		},
		{
			PageGuid.AdmTime,
			new Guid[1] { PSSecurityGlobalPermission.ManageTimeTracking }
		},
		{
			PageGuid.CustomizeFields,
			new Guid[1] { PSSecurityGlobalPermission.ManageEnterpriseCustomFields }
		},
		{
			PageGuid.ManageWSS,
			new Guid[1] { PSSecurityGlobalPermission.ManageWindowsSharePointServices }
		},
		{
			PageGuid.WorkspaceProvisioningSettings,
			new Guid[1] { PSSecurityGlobalPermission.ManageWindowsSharePointServices }
		},
		{
			PageGuid.Statusing,
			new Guid[1] { PSSecurityGlobalPermission.ManageTimeTracking }
		},
		{
			PageGuid.ForceCheckin,
			new Guid[1] { PSSecurityGlobalPermission.LogOn }
		},
		{
			PageGuid.SiteMap,
			new Guid[1] { PSSecurityGlobalPermission.ManageServerConfiguration }
		},
		{
			PageGuid.CubeGenAdmin,
			new Guid[1] { PSSecurityGlobalPermission.ManageCubeBuildingService }
		},
		{
			PageGuid.CubeFieldSelect,
			new Guid[1] { PSSecurityGlobalPermission.ManageCubeBuildingService }
		},
		{
			PageGuid.CubeAnalysisAdmin,
			new Guid[1] { PSSecurityGlobalPermission.ManageCubeBuildingService }
		},
		{
			PageGuid.CubeStatusDlg,
			new Guid[1] { PSSecurityGlobalPermission.ManageCubeBuildingService }
		},
		{
			PageGuid.EditProjectPermissions,
			new Guid[1] { PSSecurityCategoryPermission.ManageBasicProjectSecurity }
		},
		{
			PageGuid.ProjectPermissions,
			new Guid[1] { PSSecurityCategoryPermission.ManageBasicProjectSecurity }
		},
		{
			PageGuid.AddModifyCategory,
			new Guid[1] { PSSecurityGlobalPermission.ManageSecurity }
		},
		{
			PageGuid.AddModifyTemplate,
			new Guid[1] { PSSecurityGlobalPermission.ManageSecurity }
		},
		{
			PageGuid.AddModifyGroup,
			new Guid[2]
			{
				PSSecurityGlobalPermission.ManageSecurity,
				PSSecurityGlobalPermission.ManageUsersAndGroups
			}
		},
		{
			PageGuid.ManageTemplates,
			new Guid[1] { PSSecurityGlobalPermission.ManageSecurity }
		},
		{
			PageGuid.ADSyncERP,
			new Guid[1] { PSSecurityGlobalPermission.ManageActiveDirectorySettings }
		},
		{
			PageGuid.CalendarsMain,
			new Guid[1] { PSSecurityGlobalPermission.ManageEnterpriseCalendars }
		},
		{
			PageGuid.CreateFY,
			new Guid[1] { PSSecurityGlobalPermission.ManageTimesheetAndFinancialPeriods }
		},
		{
			PageGuid.DBCleanup,
			new Guid[1] { PSSecurityGlobalPermission.CleanupProjectServerDatabase }
		},
		{
			PageGuid.EditCustomField,
			new Guid[1] { PSSecurityGlobalPermission.ManageEnterpriseCustomFields }
		},
		{
			PageGuid.EditLookupTable,
			new Guid[1] { PSSecurityGlobalPermission.ManageEnterpriseCustomFields }
		},
		{
			PageGuid.EditSiteAddressDlg,
			new Guid[1] { PSSecurityGlobalPermission.ManageWindowsSharePointServices }
		},
		{
			PageGuid.Events,
			new Guid[1] { PSSecurityGlobalPermission.ManageServerEvents }
		},
		{
			PageGuid.EventsAddMod,
			new Guid[1] { PSSecurityGlobalPermission.ManageServerEvents }
		},
		{
			PageGuid.GanttSettings,
			new Guid[1] { PSSecurityGlobalPermission.ManageGanttChartAndGroupingFormats }
		},
		{
			PageGuid.GroupSettings,
			new Guid[1] { PSSecurityGlobalPermission.ManageGanttChartAndGroupingFormats }
		},
		{
			PageGuid.ManageCategories,
			new Guid[1] { PSSecurityGlobalPermission.ManageSecurity }
		},
		{
			PageGuid.ManageGroups,
			new Guid[1] { PSSecurityGlobalPermission.ManageUsersAndGroups }
		},
		{
			PageGuid.ManageUsers,
			new Guid[1] { PSSecurityGlobalPermission.ManageUsersAndGroups }
		},
		{
			PageGuid.PeriodCloseConfirmation,
			new Guid[1] { PSSecurityGlobalPermission.ManageTimesheetAndFinancialPeriods }
		},
		{
			PageGuid.Queue,
			new Guid[1] { PSSecurityGlobalPermission.ManageQueue }
		},
		{
			PageGuid.ServerConfig,
			new Guid[1] { PSSecurityGlobalPermission.ManageServerConfiguration }
		},
		{
			PageGuid.SiteMapAddDlg,
			new Guid[1] { PSSecurityGlobalPermission.ManageServerConfiguration }
		},
		{
			PageGuid.UpdateSites,
			new Guid[1] { PSSecurityGlobalPermission.ManageWindowsSharePointServices }
		},
		{
			PageGuid.ViewsAddMod,
			new Guid[1] { PSSecurityGlobalPermission.ManageViews }
		},
		{
			PageGuid.ViewsMain,
			new Guid[1] { PSSecurityGlobalPermission.ManageViews }
		},
		{
			PageGuid.PwaSettingsPage,
			new Guid[1] { PSSecurityGlobalPermission.NewProject }
		},
		{
			PageGuid.PwaSettingsDlg,
			new Guid[1] { PSSecurityGlobalPermission.NewProject }
		},
		{
			PageGuid.BuildTeam,
			new Guid[1] { PSSecurityGlobalPermission.ViewTeamBuilder }
		},
		{
			PageGuid.ResAvailability,
			new Guid[1] { PSSecurityGlobalPermission.ViewResourceAvailability }
		},
		{
			PageGuid.RulesAddMod,
			new Guid[1] { PSSecurityGlobalPermission.ManageRules }
		},
		{
			PageGuid.Delegate,
			new Guid[1] { PSSecurityGlobalPermission.ReassignTask }
		},
		{
			PageGuid.StatusApprovalsHistory,
			new Guid[1] { PSSecurityGlobalPermission.ViewApprovals }
		},
		{
			PageGuid.LoadNote,
			new Guid[1] { PSSecurityGlobalPermission.ViewTaskCenter }
		},
		{
			PageGuid.SRRequest,
			new Guid[1] { PSSecurityGlobalPermission.EditStatusReportRequest }
		},
		{
			PageGuid.SRTeam,
			new Guid[1] { PSSecurityGlobalPermission.EditStatusReportRequest }
		},
		{
			PageGuid.BuildResPlanTeam,
			new Guid[1] { PSSecurityGlobalPermission.ViewResourcePlan }
		},
		{
			PageGuid.ProjectDrilldown,
			new Guid[1] { PSSecurityGlobalPermission.ViewProjectView }
		},
		{
			PageGuid.ReviewTSDetail,
			new Guid[2]
			{
				PSSecurityGlobalPermission.ViewApprovals,
				PSSecurityGlobalPermission.ApproveProjectTimesheetLine
			}
		},
		{
			PageGuid.TimesheetHistory,
			new Guid[1] { PSSecurityGlobalPermission.ViewApprovals }
		},
		{
			PageGuid.TeamAssignments,
			new Guid[1] { PSSecurityGlobalPermission.SelfAssignTeamTasks }
		},
		{
			PageGuid.SRResponseEdit,
			new Guid[1] { PSSecurityGlobalPermission.LogOn }
		},
		{
			PageGuid.Drivers,
			new Guid[1] { PSSecurityGlobalPermission.ManageDrivers }
		},
		{
			PageGuid.DriverDetails,
			new Guid[1] { PSSecurityGlobalPermission.ManageDrivers }
		},
		{
			PageGuid.AlternativesDependenciesList,
			new Guid[1] { PSSecurityGlobalPermission.ManagePortfolioAnalyses }
		},
		{
			PageGuid.AddEditDependency,
			new Guid[1] { PSSecurityGlobalPermission.ManagePortfolioAnalyses }
		},
		{
			PageGuid.PortfolioOpenDialog,
			new Guid[1] { PSSecurityGlobalPermission.ManagePortfolioAnalyses }
		},
		{
			PageGuid.DriverPriorities,
			new Guid[1] { PSSecurityGlobalPermission.ManagePrioritizations }
		},
		{
			PageGuid.ProjectPriorities,
			new Guid[1] { PSSecurityGlobalPermission.ManagePortfolioAnalyses }
		},
		{
			PageGuid.ImportanceMatrix,
			new Guid[1] { PSSecurityGlobalPermission.ManagePortfolioAnalyses }
		},
		{
			PageGuid.CreateAnalysis,
			new Guid[1] { PSSecurityGlobalPermission.ManagePortfolioAnalyses }
		},
		{
			PageGuid.LoadPrioritiesFromCf,
			new Guid[1] { PSSecurityGlobalPermission.ManagePortfolioAnalyses }
		},
		{
			PageGuid.PrioritizationProperties,
			new Guid[1] { PSSecurityGlobalPermission.ManagePrioritizations }
		},
		{
			PageGuid.DriverPrioritizationList,
			new Guid[1] { PSSecurityGlobalPermission.ManagePrioritizations }
		},
		{
			PageGuid.DriverComparison,
			new Guid[1] { PSSecurityGlobalPermission.ManagePrioritizations }
		},
		{
			PageGuid.PortfolioOptimizerSpreadsheet,
			new Guid[1] { PSSecurityGlobalPermission.ManagePortfolioAnalyses }
		},
		{
			PageGuid.CompareSolutions,
			new Guid[1] { PSSecurityGlobalPermission.ManagePortfolioAnalyses }
		},
		{
			PageGuid.PlannerSpreadsheet,
			new Guid[1] { PSSecurityGlobalPermission.ManagePortfolioAnalyses }
		},
		{
			PageGuid.WorkflowPhases,
			new Guid[1] { PSSecurityGlobalPermission.ManageWorkflow }
		},
		{
			PageGuid.WorkflowPhaseDetails,
			new Guid[1] { PSSecurityGlobalPermission.ManageWorkflow }
		},
		{
			PageGuid.WorkflowSettings,
			new Guid[1] { PSSecurityGlobalPermission.ManageWorkflow }
		},
		{
			PageGuid.WorkflowStages,
			new Guid[1] { PSSecurityGlobalPermission.ManageWorkflow }
		},
		{
			PageGuid.WorkflowStageDetails,
			new Guid[1] { PSSecurityGlobalPermission.ManageWorkflow }
		},
		{
			PageGuid.ApprovalTask,
			new Guid[1] { PSSecurityGlobalPermission.LogOn }
		},
		{
			PageGuid.EnterpriseProjectTypes,
			new Guid[1] { PSSecurityGlobalPermission.ManageWorkflow }
		},
		{
			PageGuid.EnterpriseProjectTypeDetails,
			new Guid[1] { PSSecurityGlobalPermission.ManageWorkflow }
		},
		{
			PageGuid.ChangeWorkflow,
			new Guid[1] { PSSecurityGlobalPermission.ChangeWorkflow }
		},
		{
			PageGuid.ChangeSkipWorkflow,
			new Guid[1] { PSSecurityGlobalPermission.ManageWorkflow }
		},
		{
			PageGuid.PlannerReport,
			new Guid[1] { PSSecurityGlobalPermission.ManagePortfolioAnalyses }
		},
		{
			PageGuid.PlannerReqAvail,
			new Guid[1] { PSSecurityGlobalPermission.ManagePortfolioAnalyses }
		},
		{
			PageGuid.WorkflowTasks,
			new Guid[1] { PSSecurityGlobalPermission.LogOn }
		},
		{
			PageGuid.EffectiveRights,
			new Guid[1] { PSSecurityGlobalPermission.ManageUsersAndGroups }
		},
		{
			PageGuid.NewProjectDialog,
			new Guid[1] { PSSecurityGlobalPermission.NewProject }
		},
		{
			PageGuid.UserSyncSettingsPage,
			new Guid[1] { PSSecurityGlobalPermission.ManageWindowsSharePointServices }
		},
		{
			PageGuid.PWAGettingStarted,
			new Guid[1] { PSSecurityGlobalPermission.LogOn }
		},
		{
			PageGuid.ReportCenter,
			new Guid[1] { PSSecurityGlobalPermission.LogOn }
		},
		{
			PageGuid.ProjectSitesSettingsDlg,
			new Guid[1] { PSSecurityGlobalPermission.ManageWindowsSharePointServices }
		}
	};

	public static bool CheckUserPagePermission(PJContext context, Guid pageUid)
	{
		IEnumerable<Guid> value;
		bool flag = !s_pagePermissionMap.TryGetValue(pageUid, out value);
		if (!flag)
		{
			flag = context.Security.AccessCheckGlobalAnyOf(value);
		}
		if (!flag)
		{
			ULS.SendTraceWithCallStackTag(5861789u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Medium, "Permission denied: User {0} does not have page permission on page {1}.  That requires one of the following global permissions: '{2}'", context.UserGuid, pageUid, PermissionMetadata.GetPermissionNames(value));
		}
		return flag;
	}

	public static IEnumerable<Guid> GetPermisisonsForPage(Guid pageUid)
	{
		if (!s_pagePermissionMap.TryGetValue(pageUid, out var value))
		{
			return new Guid[0];
		}
		return value;
	}
}
