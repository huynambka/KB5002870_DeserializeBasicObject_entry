using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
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
public class StatusApprovalsPreviewPart : PWAPart
{
	public class StatusApprovalsViewPropertyGroup : JSGridViewPropertyGroup
	{
		[PWAProperty(PersistenceType.IfChanged)]
		public bool IncludeSummaryTasks { get; set; }
	}

	private PJViewJSGrid Grid { get; set; }

	private HtmlControl OwnerDiv { get; set; }

	internal override ClientApi? JsApiType => ClientApi.StatusApprovalPreview;

	protected override RibbonTab SPRibbonInitialTab => RibbonTab.Ribbon_Tabs_StatusApprovalsPreview_Home;

	protected override RibbonTab[] SPRibbonVisibleTabs => new RibbonTab[1] { RibbonTab.Ribbon_Tabs_StatusApprovalsPreview_Home };

	protected override RibbonContextualGroup[] SPRibbonContextualGroups => null;

	protected override string SPRibbonScript => Grid.SPRibbonScript;

	public StatusApprovalsPreviewPart()
	{
		Grid = new PJViewJSGrid();
		Grid.RibbonComponentFullyQualifiedClassName = "ProjectServer.Ribbon.StatusApprovalPreviewComponent";
	}

	protected override void PWA_OnInit(EventArgs e)
	{
		base.PWA_OnInit(e);
		((JSGrid)Grid).JSControllerClassName = "PJ.StatusApprovalPreviewSatelliteImpl";
		((JSGrid)Grid).IncludeGanttJavaScript = true;
		Grid.RibbonComponentInstanceName = "StatusApprovalPreviewComponent";
		Grid.WebpartComponentId = ((SPRibbon.GetCurrent(((Control)(object)this).Page) != null) ? SPRibbon.GetWebPartPageComponentId((WebPart)(object)this) : null);
		PJViewJSGrid grid = Grid;
		string iD = (Grid.ControlId = "StatusApprovalsPreviewJSGridControl");
		((Control)(object)grid).ID = iD;
		Grid.ServerInReadOnlyMode = PjContext != null && PjContext.IsReadOnly;
		Grid.SatelliteImplementation = PJUtility.PWALibraryPath("ps.teammembers.js");
		Grid.ViewType = ViewConstants.ViewType.PROJECT;
		Grid.DefaultViewId = new Guid("e1c71617-f168-42cd-b01c-7225cf813f7a");
		Grid.PsiUrl = PsiUrl;
		Grid.PropertyGroup = new StatusApprovalsViewPropertyGroup();
		((WebControl)(object)Grid).Width = new Unit("100%", CultureInfo.InvariantCulture);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void PWA_OnLoad(EventArgs e)
	{
		base.PWA_OnLoad(e);
		ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, PJUtility.PWAResxFile(new string[1] { "StatusApprovalPreviewWebPart" }), false);
		OwnerDiv = new HtmlGenericControl("div");
		OwnerDiv.Controls.Add((Control)(object)Grid);
		((Control)(object)this).Controls.Add(OwnerDiv);
		LogUserEngagement("StatusApprovalsReview");
	}

	protected override void PWA_OnPreRender(EventArgs e)
	{
		Grid.InitializationParams["GridOwnerId"] = OwnerDiv.ClientID;
		base.PWA_OnPreRender(e);
	}
}
