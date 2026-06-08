using System;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.Office.Project.PWA.GridStructs;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.Office.Project.PWA.WebParts;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SRRequestsPart : PWAPart
{
	protected XmlGrid SrRequestsGrid;

	protected HtmlInputHidden SrRequestsOperation;

	public override string Title
	{
		get
		{
			return PJUtility.GetLocalizedString("SR_REQUEST_TABLE_TITLE");
		}
		set
		{
			((WebPart)this).Title = value;
		}
	}

	public override string Description
	{
		get
		{
			return PJUtility.GetLocalizedString("SR_REQUEST_TABLE_DESCRIPTION");
		}
		set
		{
			((WebPart)this).Description = value;
		}
	}

	protected override RibbonTab[] SPRibbonVisibleTabs => new RibbonTab[1] { RibbonTab.Ribbon_ContextualTabs_SRRequests_Home };

	protected override RibbonContextualGroup[] SPRibbonContextualGroups => new RibbonContextualGroup[1]
	{
		new RibbonContextualGroup(RibbonContextualGroupId.Ribbon_ContextualTabs_SRRequests, RibbonContextualGroupCommand.cxtSRRequests)
	};

	protected override string SPRibbonScript => PJUtility.FormatString("\r\n   var g_SrRequestsComponent = new ProjectServer.Ribbon.SRRequestsComponent('{0}', unescape('{1}'));\r\n   ProjectServer.Ribbon.ProjectServerPageManager.get_instance().addPageComponent(g_SrRequestsComponent);\r\n   ProjectServer.Ribbon.ProjectServerPageManager.get_instance().addContextualGroup('{2}');\r\n", (SPRibbon.GetCurrent(((Control)(object)this).Page) != null) ? SPRibbon.GetWebPartPageComponentId((WebPart)(object)this) : string.Empty, PJUtility.PJEscape(PsiUrl), SPRibbonContextualGroups[0].GetId());

	protected override void PWA_OnInit(EventArgs e)
	{
		base.PWA_OnInit(e);
		SrRequestsGrid = TemplateContainer.FindControl("SrRequestsGrid") as XmlGrid;
		SrRequestsOperation = TemplateContainer.FindControl("SrRequestsOperation") as HtmlInputHidden;
	}

	protected override void PWA_OnLoad(EventArgs e)
	{
		InitSRRequestsGrid();
		AddClientIdReference(SrRequestsOperation);
		HandlePrintAndExportToExcel();
		LogUserEngagement("SRRequests");
		base.PWA_OnLoad(e);
	}

	protected override void PWA_Render(HtmlTextWriter writer)
	{
		base.PWA_Render(writer);
		SPPageContentManager.RegisterStartupScript((Control)(object)this, typeof(Page), "SRRequestsAttachEvent", "\r\nSrRequestsGrid.ClearSelected();\r\nSrRequestsGrid.AttachEvent(XmlGrid.ClientEvents.OnSelectedStateChange, \r\nfunction (event)\r\n{\r\n    g_SrRequestsComponent.set_rowSelected(event.Selected);\r\n});");
	}

	protected void InitSRRequestsGrid()
	{
		if (string.IsNullOrEmpty(SrRequestsOperation.Value))
		{
			SrRequestsGrid.GridStructure = GetSRRequestsGridStructure();
			SrRequestsGrid.HeaderStyle.Height = new Unit(22);
			SrRequestsGrid.Width = new Unit("100%", CultureInfo.InvariantCulture);
		}
		SrRequestsGrid.PagerStyle.Mode = PagerMode.NumericPages;
		SrRequestsGrid.AllowSorting = true;
		SrRequestsGrid.AllowPaging = false;
		SrRequestsGrid.BackImageUrl = "";
		SrRequestsGrid.DataSource = PjContext.PSI.PWAWebService.StatusReportsReadRequestSummaries(SRConstants.ReadMode.Sender).Reports;
	}

	private XmlGridStructure GetSRRequestsGridStructure()
	{
		XmlGridStructure xmlGridStructure = new XmlGridStructure();
		XmlGridLinkColumn xmlGridLinkColumn = new XmlGridLinkColumn("SR_NAME", PJUtility.GetLocalizedString("SR_HOME_STATUS_REPORT_NAME_COLUMN_HEADER"), "SR_NAME", editable: false, PjContext);
		xmlGridLinkColumn.Url = "javascript:Sr_ViewSelectedRequest()";
		xmlGridStructure.KeyColumn = "SR_UID";
		xmlGridStructure.Columns.Add(xmlGridLinkColumn);
		xmlGridStructure.AddSortColumn("SR_NAME", ListSortDirection.Ascending);
		xmlGridStructure.ClientValidation = false;
		xmlGridStructure.SelectionType = XmlGridSelection.RowOnly;
		xmlGridStructure.AllowMultiSelect = false;
		xmlGridStructure.AllowRowInsert = false;
		xmlGridStructure.AllowRowDelete = false;
		return xmlGridStructure;
	}

	private void HandlePrintAndExportToExcel()
	{
		if (((Control)(object)this).Page.IsPostBack)
		{
			if (SrRequestsOperation.Value == "Print")
			{
				base.IgnoreThreadAbortDuringRender = true;
				SrRequestsGrid.GridRendering = new PrintGrid(((Part)(object)this).Title, PjContext);
			}
			else if (SrRequestsOperation.Value == "ExportExcel")
			{
				base.IgnoreThreadAbortDuringRender = true;
				SrRequestsGrid.GridRendering = new ExportExcel(((Part)(object)this).Title);
			}
		}
	}
}
