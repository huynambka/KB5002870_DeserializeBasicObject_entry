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
public class StatusApprovalsPart : PWAPart
{
	public class StatusApprovalsPropertyGroup : JSGridPageBasedViewPropertyGroup
	{
		[PWAProperty(PersistenceType.IfChanged)]
		public bool Planned { get; set; }

		[PWAProperty(PersistenceType.IfChanged)]
		public bool Overtime { get; set; }

		[PWAProperty(PersistenceType.IfChanged)]
		public bool NonBillable { get; set; }

		[PWAProperty(PersistenceType.IfChanged)]
		public int Filter { get; set; }

		[PWAProperty(PersistenceType.IfChanged)]
		public string FromDate { get; set; }

		[PWAProperty(PersistenceType.IfChanged)]
		public string ToDate { get; set; }

		[PWAProperty(PersistenceType.IfChanged)]
		public int Duration { get; set; }

		[PWAProperty(PersistenceType.IfChanged)]
		public int Work { get; set; }

		[PWAProperty(PersistenceType.Never)]
		public string CorrelationUid { get; set; }
	}

	public PJJSGrid Grid { get; private set; }

	internal override ClientApi? JsApiType => ClientApi.ApprovalCenter;

	protected override Guid? HomePageUID => PageGuid.Approvals;

	protected override string SPRibbonScript => Grid.SPRibbonScript;

	protected override RibbonTab SPRibbonInitialTab => RibbonTab.Ribbon_ContextualTabs_TaskUpdates_Home;

	protected override RibbonTab[] SPRibbonVisibleTabs => new RibbonTab[1] { RibbonTab.Ribbon_ContextualTabs_TaskUpdates_Home };

	protected override RibbonContextualGroup[] SPRibbonContextualGroups => new RibbonContextualGroup[1]
	{
		new RibbonContextualGroup(RibbonContextualGroupId.Ribbon_ContextualTabs_TaskUpdates, RibbonContextualGroupCommand.cxtTaskUpdate)
		{
			NormalizeGroup = WebpartIsOnItsHome()
		}
	};

	public StatusApprovalsPart()
	{
		Grid = new PJJSGrid();
	}

	protected override void PWA_OnInit(EventArgs e)
	{
		base.PWA_OnInit(e);
		((JSGrid)Grid).JSControllerClassName = "PJ.StatusApprovalsSatelliteImpl";
		Grid.RibbonComponentFullyQualifiedClassName = "ProjectServer.Ribbon.TaskUpdatesComponent";
		Grid.RibbonContextualGroup = SPRibbonContextualGroups[0];
		Grid.RibbonComponentInstanceName = "TaskUpdatesComponent";
		Grid.WebpartComponentId = ((SPRibbon.GetCurrent(((Control)(object)this).Page) != null) ? SPRibbon.GetWebPartPageComponentId((WebPart)(object)this) : null);
		PJJSGrid grid = Grid;
		string iD = (Grid.ControlId = "ApprovalCenterJSGridControl");
		((Control)(object)grid).ID = iD;
		Grid.ServerInReadOnlyMode = PjContext != null && PjContext.IsReadOnly;
		Grid.SatelliteImplementation = PJUtility.PWALibraryPath("ps.projectmanagers.js");
		Grid.PsiUrl = PsiUrl;
		StatusApprovalsPropertyGroup statusApprovalsPropertyGroup = new StatusApprovalsPropertyGroup();
		statusApprovalsPropertyGroup.CorrelationUid = PjContext.ContextInfo.UlsCorrelationUid.ToInvariantString();
		Grid.PropertyGroup = statusApprovalsPropertyGroup;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void PWA_OnLoad(EventArgs e)
	{
		base.PWA_OnLoad(e);
		ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, PJUtility.PWAResxFile(new string[1] { "ApprovalCenterWebpart" }), false);
		((Control)(object)this).Controls.Add((Control)(object)Grid);
		LogUserEngagement("Approvals");
	}

	protected override void PWA_OnPreRender(EventArgs e)
	{
		Grid.PropertyGroup.TemplateContainerClientId = ((TemplateContainer != null) ? TemplateContainer.ClientID : null);
		base.PWA_OnPreRender(e);
	}
}
