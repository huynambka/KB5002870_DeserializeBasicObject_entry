using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Utility;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA.WebParts;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class TeamAssignmentsPart : PWAPart
{
	public class TeamTasksViewPropertyGroup : JSGridViewPropertyGroup
	{
		[PWAProperty(PersistenceType.Never)]
		public string ReturnLocation { get; set; }
	}

	private PJViewJSGrid Grid { get; set; }

	protected override Guid? HomePageUID => PageGuid.TeamAssignments;

	internal override ClientApi? JsApiType => ClientApi.TeamTasks;

	protected override string SPRibbonScript => Grid.SPRibbonScript;

	protected override RibbonTab SPRibbonInitialTab => RibbonTab.Ribbon_ContextualTabs_TeamTasks_Home;

	protected override RibbonTab[] SPRibbonVisibleTabs => new RibbonTab[1] { RibbonTab.Ribbon_ContextualTabs_TeamTasks_Home };

	protected override RibbonContextualGroup[] SPRibbonContextualGroups => new RibbonContextualGroup[1]
	{
		new RibbonContextualGroup(RibbonContextualGroupId.Ribbon_ContextualTabs_TeamTasks, RibbonContextualGroupCommand.TeamTasksGroup)
		{
			NormalizeGroup = WebpartIsOnItsHome()
		}
	};

	public TeamAssignmentsPart()
	{
		Grid = new PJViewJSGrid();
	}

	protected override void PWA_OnInit(EventArgs e)
	{
		base.PWA_OnInit(e);
		((JSGrid)Grid).JSControllerClassName = "PJ.TeamTasksSatelliteImpl";
		Grid.RibbonComponentFullyQualifiedClassName = "ProjectServer.Ribbon.TeamTasksComponent";
		Grid.RibbonComponentInstanceName = "TeamTasksComponent";
		Grid.WebpartComponentId = ((SPRibbon.GetCurrent(((Control)(object)this).Page) != null) ? SPRibbon.GetWebPartPageComponentId((WebPart)(object)this) : null);
		Grid.RibbonContextualGroup = SPRibbonContextualGroups[0];
		PJViewJSGrid grid = Grid;
		string iD = (Grid.ControlId = "TeamTasksJSGridControl");
		((Control)(object)grid).ID = iD;
		Grid.ServerInReadOnlyMode = PjContext != null && PjContext.IsReadOnly;
		Grid.SatelliteImplementation = PJUtility.PWALibraryPath("ps.teammembers.js");
		Grid.PsiUrl = PsiUrl;
		Grid.ViewType = ViewConstants.ViewType.RESTEAM;
		Grid.DefaultViewId = new Guid("0000c28c-00ba-47b6-b82d-adbf02d83ed3");
		string text2 = ((Control)(object)this).Page.Request["Source"];
		string returnLocation = ((!string.IsNullOrEmpty(text2) && text2.StartsWith(PsiUrl, StringComparison.OrdinalIgnoreCase)) ? text2.Substring(PsiUrl.Length) : "tasks.aspx");
		TeamTasksViewPropertyGroup teamTasksViewPropertyGroup = new TeamTasksViewPropertyGroup();
		teamTasksViewPropertyGroup.ReturnLocation = returnLocation;
		Grid.PropertyGroup = teamTasksViewPropertyGroup;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void PWA_OnLoad(EventArgs e)
	{
		base.PWA_OnLoad(e);
		ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, PJUtility.PWAResxFile(new string[1] { "TeamTasksWebpart" }), false);
		((Control)(object)this).Controls.Add((Control)(object)Grid);
		LogUserEngagement("TeamAssignments");
	}
}
