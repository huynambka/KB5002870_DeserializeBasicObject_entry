using System;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.Office.Project.PWA.GridStructs;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.Office.Project.PWA.WebParts;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SRResponsesPart : PWAPart
{
	internal const string MGR_NAME = "MGR_NAME";

	protected XmlGrid SrResponsesGrid;

	protected HtmlInputHidden SrResponsesOperation;

	public override string Title
	{
		get
		{
			return PJUtility.GetLocalizedString("SR_SUBMIT_TABLE_TITLE");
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
			return PJUtility.GetLocalizedString("SR_SUBMIT_TABLE_DESCRIPTION");
		}
		set
		{
			((WebPart)this).Description = value;
		}
	}

	protected override RibbonTab[] SPRibbonVisibleTabs => new RibbonTab[1] { RibbonTab.Ribbon_ContextualTabs_SRResponses_Home };

	protected override RibbonContextualGroup[] SPRibbonContextualGroups => new RibbonContextualGroup[1]
	{
		new RibbonContextualGroup(RibbonContextualGroupId.Ribbon_ContextualTabs_SRResponses, RibbonContextualGroupCommand.cxtSRResponses)
	};

	protected override string SPRibbonScript => PJUtility.FormatString("\r\n   var g_SrResponsesComponent = new ProjectServer.Ribbon.SRResponsesComponent('{0}', unescape('{1}'));\r\n   ProjectServer.Ribbon.ProjectServerPageManager.get_instance().addPageComponent(g_SrResponsesComponent);\r\n   ProjectServer.Ribbon.ProjectServerPageManager.get_instance().addContextualGroup('{2}');\r\n", (SPRibbon.GetCurrent(((Control)(object)this).Page) != null) ? SPRibbon.GetWebPartPageComponentId((WebPart)(object)this) : string.Empty, PJUtility.PJEscape(PsiUrl), SPRibbonContextualGroups[0].GetId());

	protected override void PWA_OnInit(EventArgs e)
	{
		base.PWA_OnInit(e);
		SrResponsesGrid = TemplateContainer.FindControl("SrResponsesGrid") as XmlGrid;
		SrResponsesOperation = TemplateContainer.FindControl("SrResponsesOperation") as HtmlInputHidden;
	}

	protected override void PWA_OnLoad(EventArgs e)
	{
		InitSRResponsesGrid();
		AddClientIdReference(SrResponsesOperation);
		HandlePrintAndExportToExcel();
		LogUserEngagement("SRResponses");
		base.PWA_OnLoad(e);
	}

	protected override void PWA_Render(HtmlTextWriter writer)
	{
		base.PWA_Render(writer);
		SPPageContentManager.RegisterStartupScript((Control)(object)this, typeof(Page), "SRResponsesClearSelected", "\r\nSrResponsesGrid.ClearSelected();\r\nSrResponsesGrid.AttachEvent(XmlGrid.ClientEvents.OnSelectedStateChange, \r\nfunction (event)\r\n{ \r\n    g_SrResponsesComponent.set_rowSelected(event.Selected);\r\n});");
	}

	protected void InitSRResponsesGrid()
	{
		if (string.IsNullOrEmpty(SrResponsesOperation.Value))
		{
			SrResponsesGrid.GridStructure = GetSRResponsesGridStruct();
			SrResponsesGrid.HeaderStyle.Height = new Unit(22);
			SrResponsesGrid.PagerStyle.Mode = PagerMode.NumericPages;
		}
		SrResponsesGrid.Width = new Unit("100%", CultureInfo.InvariantCulture);
		SrResponsesGrid.AllowSorting = true;
		SrResponsesGrid.AllowPaging = true;
		SrResponsesGrid.BackImageUrl = "";
		StatusReportsDataSet statusReportsDataSet = PjContext.PSI.PWAWebService.StatusReportsReadRequestSummaries(SRConstants.ReadMode.Receiver);
		statusReportsDataSet.Requests.Columns.Add("SR_NAME", typeof(string), "Parent(FK_Reports_Requests).SR_NAME");
		statusReportsDataSet.Requests.Columns.Add("MGR_NAME", typeof(string), "Parent(FK_Reports_Requests).RES_NAME");
		SrResponsesGrid.DataSource = statusReportsDataSet.Requests;
	}

	private XmlGridStructure GetSRResponsesGridStruct()
	{
		XmlGridStructure xmlGridStructure = new XmlGridStructure();
		XmlGridLinkColumn xmlGridLinkColumn = new XmlGridLinkColumn("SR_NAME", PJUtility.GetLocalizedString("SR_SUBMIT_TABLE_REPORT"), "SR_NAME", editable: false, PjContext);
		XmlGridTextColumn value = new XmlGridTextColumn("MGR_NAME", PJUtility.GetLocalizedString("SR_SUBMIT_TABLE_DUETO"), "MGR_NAME", editable: false, PjContext);
		XmlGridDateColumn value2 = new XmlGridDateColumn("SR_REQ_DUE_DATE", PJUtility.GetLocalizedString("SR_SUBMIT_TABLE_DUEON"), "SR_REQ_DUE_DATE", editable: false, PjContext);
		xmlGridLinkColumn.OnAfterInitCell += colLinkSrName_OnAfterInitCell;
		xmlGridStructure.KeyColumn = "SR_UID";
		xmlGridStructure.Columns.Add(xmlGridLinkColumn);
		xmlGridStructure.Columns.Add(value);
		xmlGridStructure.Columns.Add(value2);
		xmlGridStructure.AddSortColumn("SR_NAME", ListSortDirection.Ascending);
		xmlGridLinkColumn.Url = "javascript:Sr_CreateResponse('{0}')";
		xmlGridLinkColumn.Tooltip = PJUtility.FormatString(PJUtility.GetLocalizedString("HOME_SR_REPORT_DUE_ALT"), "{5}");
		xmlGridStructure.ClientValidation = false;
		xmlGridStructure.SelectionType = XmlGridSelection.RowOnly;
		xmlGridStructure.AllowMultiSelect = false;
		xmlGridStructure.AllowRowInsert = false;
		xmlGridStructure.AllowRowDelete = false;
		return xmlGridStructure;
	}

	protected static void colLinkSrName_OnAfterInitCell(XmlGridColumn sender, XmlGridColumnEventArgs args)
	{
		if (!args.Row.IsGroupHeader && Convert.ToBoolean(args.Row["SR_REQ_IS_NEW_REQUEST"], Thread.CurrentThread.CurrentCulture) && args.Cell.Controls[0] is HtmlAnchor container)
		{
			AddCellIndicator(container, "/" + SPUtility.ContextLayoutsFolder + "/" + args.PageLCID.ToString(CultureInfo.InvariantCulture) + "/images/new.gif", PJUtility.GetLocalizedString("WEBPARTS_TASKPART_INDICATOR_NEW_ALT"));
		}
	}

	private static HtmlImage AddCellIndicator(Control container, string gifurl, string tooltip)
	{
		if (container == null)
		{
			return null;
		}
		HtmlImage htmlImage = new HtmlImage();
		htmlImage.Src = gifurl;
		htmlImage.Alt = tooltip;
		htmlImage.Style.Add(HtmlTextWriterStyle.MarginRight, "10px");
		container.Controls.Add(htmlImage);
		return htmlImage;
	}

	private void HandlePrintAndExportToExcel()
	{
		if (((Control)(object)this).Page.IsPostBack)
		{
			if (SrResponsesOperation.Value == "Print")
			{
				base.IgnoreThreadAbortDuringRender = true;
				SrResponsesGrid.GridRendering = new PrintGrid(((Part)(object)this).Title, PjContext);
			}
			else if (SrResponsesOperation.Value == "ExportExcel")
			{
				base.IgnoreThreadAbortDuringRender = true;
				SrResponsesGrid.GridRendering = new ExportExcel(((Part)(object)this).Title);
			}
		}
	}
}
