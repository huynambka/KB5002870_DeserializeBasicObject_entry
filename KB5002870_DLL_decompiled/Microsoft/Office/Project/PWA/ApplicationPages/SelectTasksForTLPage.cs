using System;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.Office.Project.Server.Utility;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class SelectTasksForTLPage : PJDlgPage
{
	private class SelectTasksForTLPropertyGroup : JSGridPageBasedViewPropertyGroup
	{
		[PWAProperty(PersistenceType.IfChanged)]
		public int PrincipalColumnWidth { get; set; }

		[PWAProperty(PersistenceType.IfChanged)]
		public int CategoryColumnWidth { get; set; }

		[PWAProperty(PersistenceType.IfChanged)]
		public string ProjUid { get; set; }
	}

	protected PJJSGrid SelectTasksForTLGrid;

	public override void PJDlgPage_OnLoad(EventArgs e)
	{
		AddClientIDReferences();
		LogUserEngagement("SelectTasksForTL");
		base.PJDlgPage_OnLoad(e);
	}

	protected override void OnInit(EventArgs e)
	{
		InitJsGrid();
		((UnsecuredLayoutsPageBase)this).OnInit(e);
	}

	private void InitJsGrid()
	{
		((JSGrid)SelectTasksForTLGrid).JSControllerClassName = "PJ.SelectTasksForTLSatelliteImpl";
		SelectTasksForTLGrid.ControlId = ((Control)(object)SelectTasksForTLGrid).ID;
		((JSGrid)SelectTasksForTLGrid).ShowLoadingIndicator = true;
		SelectTasksForTLGrid.PropertyGroup = new SelectTasksForTLPropertyGroup
		{
			ProjUid = ((Page)(object)this).Request.QueryString["projUid"]
		};
		((JSGrid)SelectTasksForTLGrid).IncludeGanttJavaScript = false;
		((WebControl)(object)SelectTasksForTLGrid).Width = Unit.Pixel(700);
		((WebControl)(object)SelectTasksForTLGrid).Height = Unit.Pixel(250);
		SelectTasksForTLGrid.ServerInReadOnlyMode = true;
		SelectTasksForTLGrid.SatelliteImplementation = PJUtility.PWALibraryPath("ps.projectmanagers.js");
	}

	private void AddClientIDReferences()
	{
		AddClientIDReference((Control)(object)SelectTasksForTLGrid);
	}
}
