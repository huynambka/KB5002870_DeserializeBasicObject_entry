using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Web.UI;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.Office.Project.Server.Utility;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public class StatusApprovalsHistoryPage : PJWebPage
{
	protected PJJSGrid StatusApprovalsHistoryJSGrid;

	public override Guid PageUID
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return PageGuid.StatusApprovalsHistory;
		}
	}

	protected override void OnInit(EventArgs e)
	{
		PJJSGrid statusApprovalsHistoryJSGrid = StatusApprovalsHistoryJSGrid;
		((JSGrid)statusApprovalsHistoryJSGrid).JSControllerClassName = "PJ.StatusApprovalHistorySatelliteImpl";
		((JSGrid)statusApprovalsHistoryJSGrid).IncludeGanttJavaScript = false;
		statusApprovalsHistoryJSGrid.RibbonComponentFullyQualifiedClassName = "ProjectServer.Ribbon.StatusApprovalHistoryComponent";
		statusApprovalsHistoryJSGrid.RibbonComponentInstanceName = "statusApprovalHistoryComponent";
		statusApprovalsHistoryJSGrid.ShouldRegisterSPRibbonScript = true;
		statusApprovalsHistoryJSGrid.ControlId = "StatusApprovalsHistoryPage";
		statusApprovalsHistoryJSGrid.PropertyGroup = new JSGridPageBasedViewPropertyGroup();
		statusApprovalsHistoryJSGrid.ServerInReadOnlyMode = base.PjContext != null && base.PjContext.IsReadOnly;
		statusApprovalsHistoryJSGrid.InitializationParams.Add("PublishableProjectUids", GetPublishableProjectUids());
		statusApprovalsHistoryJSGrid.SatelliteImplementation = PJUtility.PWALibraryPath("ps.projectmanagers.js");
		((UnsecuredLayoutsPageBase)this).OnInit(e);
	}

	public override void PJWebPage_OnLoad(EventArgs e)
	{
		PageDescription = PJUtility.GetLocalizedString("PAGE_DESCRIPTION_STATUSAPPROVALSHISTORY");
		InitRibbon(RibbonTab.Ribbon_Tabs_StatusApprovalHistory_Home, new RibbonTab[1] { RibbonTab.Ribbon_Tabs_StatusApprovalHistory_Home }, null);
		ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, PJUtility.PWAResxFile(new string[1] { "StatusApprovalsHistory" }), false);
		LogUserEngagement("StatusApprovalsHistory");
	}

	private Guid[] GetPublishableProjectUids()
	{
		List<Guid> list = new List<Guid>();
		ProjectDataSet projectDataSet = PJContext.Current.PSI.PWAWebService.ProjectReadPublishableProjectList();
		if (projectDataSet != null)
		{
			foreach (ProjectDataSet.ProjectRow row in projectDataSet.Project.Rows)
			{
				list.Add(row.PROJ_UID);
			}
		}
		return list.ToArray();
	}
}
