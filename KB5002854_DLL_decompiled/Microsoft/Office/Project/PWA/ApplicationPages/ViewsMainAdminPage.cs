using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Security.Permissions;
using System.Threading;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.Office.Project.PWA.GridStructs;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class ViewsMainAdminPage : PJWebPage
{
	protected Toolbar idToolbar;

	protected XmlGrid ViewsGrid;

	protected HtmlInputHidden idError;

	protected HtmlInputHidden idOperation;

	protected HtmlInputHidden idViewUID;

	protected HtmlInputHidden idNewViewName;

	protected bool _hasErrors;

	public override Guid PageUID
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return PageGuid.ViewsMain;
		}
	}

	private XmlGridStructure GridStruct
	{
		get
		{
			XmlGridStructure xmlGridStructure = new XmlGridStructure();
			xmlGridStructure.Height = "200px";
			XmlGridLinkColumn xmlGridLinkColumn = new XmlGridLinkColumn("Name", PJUtility.GetLocalizedString("ADMIN_VIEWSMAIN_NAME_COLUMN_NAME"), "WVIEW_NAME", editable: false, base.PjContext);
			XmlGridTextColumn value = new XmlGridTextColumn("Desc", PJUtility.GetLocalizedString("ADMIN_VIEWSMAIN_DESCRIPTION_COLUMN_NAME"), "WVIEW_DESCRIPTION", editable: false, base.PjContext);
			xmlGridStructure.KeyColumn = "WVIEW_UID";
			xmlGridStructure.Columns.Add(xmlGridLinkColumn);
			xmlGridStructure.Columns.Add(value);
			xmlGridLinkColumn.Url = "javascript:EditView()";
			xmlGridStructure.SelectionType = XmlGridSelection.CellOnly;
			xmlGridStructure.GroupDisplayColumn = "Name";
			xmlGridLinkColumn.OnAfterInitCell += colName_OnAfterInitCell;
			xmlGridStructure.AddGroupColumn("WVIEW_TYPE", ListSortDirection.Ascending);
			xmlGridStructure.AddSortColumn("WVIEW_NAME", ListSortDirection.Ascending);
			return xmlGridStructure;
		}
	}

	public override void PJWebPage_OnLoad(EventArgs e)
	{
		PageDescription = PJUtility.GetLocalizedString("PAGE_DESCRIPTION_VIEWSMAIN");
		_hasErrors = false;
		AddClientIDReferences();
		PWAViewReportsDataSet viewsDS = null;
		PJContext ctx = PJContext.Current;
		bool authFailed = false;
		base.PjContext.TryPSITag(1439816u, new StackFrame(0, fNeedFileInfo: true), delegate(PSI psi)
		{
			viewsDS = psi.ViewWebService.ReadViewSummaries();
			if (((Control)(object)this).Page.IsPostBack)
			{
				if (idOperation.Value == "CopyView")
				{
					CopyView(viewsDS);
					if (!_hasErrors)
					{
						ctx.RedirectPWAPage("Admin/ViewsMain.aspx");
					}
				}
				else if (idOperation.Value == "DeleteView")
				{
					DeleteView();
					if (!_hasErrors)
					{
						ctx.RedirectPWAPage("Admin/ViewsMain.aspx");
					}
				}
			}
		}, delegate(PSI psi, PSClientError errors)
		{
			if (errors.HasGeneralErrors)
			{
				PSErrorInfo[] allGeneralErrors = errors.GetAllGeneralErrors();
				for (int i = 0; i < allGeneralErrors.Length; i++)
				{
					switch (allGeneralErrors[i].ErrId)
					{
					case PSErrorID.GeneralSecurityAccessDenied:
						PJUtility.HandleFailedPwaAuth();
						authFailed = true;
						break;
					case PSErrorID.AdminViewOnlyOneViewExists:
						idError.Value = PJUtility.GetLocalizedString("ADMIN_VIEWSMAIN_DELETE_VIEW_ALERT");
						_hasErrors = true;
						break;
					}
				}
			}
		}, () => false);
		if (!authFailed)
		{
			ToolbarButton toolbarButton = new ToolbarButton("btnAdd", PJUtility.GetLocalizedString("ADMIN_VIEWSMAIN_ADD_VIEW_BUTTON_TEXT"), null, "A", PJUtility.PWAImagePath("NewItem.gif"), null, null, fDisplayState: true, fEnabledState: true, ToolbarButton.TriState.None);
			ToolbarButton toolbarButton2 = new ToolbarButton("btnCopy", PJUtility.GetLocalizedString("ADMIN_VIEWSMAIN_COPY_VIEW_BUTTON_TEXT"), null, "P", PJUtility.PWAImagePath("copy.gif"), null, null, fDisplayState: true, fEnabledState: true, ToolbarButton.TriState.None);
			ToolbarButton toolbarButton3 = new ToolbarButton("btnDelete", PJUtility.GetLocalizedString("ADMIN_VIEWSMAIN_DELETE_VIEW_BUTTON_TEXT"), null, "L", PJUtility.PWAImagePath("Delete.gif"), null, null, fDisplayState: true, fEnabledState: true, ToolbarButton.TriState.None);
			toolbarButton.OnClientClick = "AddView()";
			toolbarButton2.OnClientClick = "CopyView()";
			toolbarButton3.OnClientClick = "DeleteView()";
			idToolbar.PjContext = base.PjContext;
			idToolbar.Add(toolbarButton);
			idToolbar.Add(toolbarButton2);
			idToolbar.Add(toolbarButton3);
			if (!((Control)(object)this).Page.IsPostBack)
			{
				ViewsGrid.GridStructure = GridStruct;
				ViewsGrid.HeaderStyle.Height = new Unit(22);
			}
			ViewsGrid.ItemCreated += Grid_ItemCreated;
			XmlGridBinding xmlGridBinding = new XmlGridBinding(viewsDS.ViewReports, ViewsGrid.GridStructure);
			xmlGridBinding.OnCreateGridHeaderRow += b_OnCreateGridHeaderRow;
			ViewsGrid.DataSource = xmlGridBinding;
			ViewsGrid.AllowSorting = true;
			ViewsGrid.DataBind();
			LogUserEngagement("ViewsMain");
		}
	}

	private void AddClientIDReferences()
	{
		AddClientIDReference(idError);
		AddClientIDReference(idOperation);
		AddClientIDReference(idViewUID);
		AddClientIDReference(idNewViewName);
	}

	private void CopyView(PWAViewReportsDataSet viewsDS)
	{
		Guid guid = new Guid(idViewUID.Value);
		if (!CanProcessView(guid))
		{
			idError.Value = PJUtility.GetLocalizedString("ADMIN_VIEWSMAIN_COPY_VIEW_NOT_ALLOWED_ALERT");
			_hasErrors = true;
			return;
		}
		string text = idNewViewName.Value.Trim();
		if (text.Length > 255)
		{
			text = text.Substring(0, 255);
		}
		int num = -1;
		foreach (PWAViewReportsDataSet.ViewReportsRow viewReport in viewsDS.ViewReports)
		{
			if (guid == viewReport.WVIEW_UID)
			{
				num = viewReport.WVIEW_TYPE;
				break;
			}
		}
		foreach (PWAViewReportsDataSet.ViewReportsRow viewReport2 in viewsDS.ViewReports)
		{
			if (string.Compare(text, viewReport2.WVIEW_NAME.Trim(), StringComparison.OrdinalIgnoreCase) == 0 && num == viewReport2.WVIEW_TYPE)
			{
				idError.Value = PJUtility.GetLocalizedString("ADMIN_VIEWSMAIN_NAME_ALREADY_EXISTS_ALERT");
				_hasErrors = true;
				return;
			}
		}
		base.PjContext.PSI.ViewWebService.CopyViewReports(guid, text);
	}

	private void DeleteView()
	{
		Guid guid = new Guid(idViewUID.Value);
		if (!CanProcessView(guid))
		{
			idError.Value = PJUtility.GetLocalizedString("ADMIN_VIEWSMAIN_DELETE_VIEW_NOT_ALLOWED");
			_hasErrors = true;
		}
		else
		{
			base.PjContext.PSI.ViewWebService.DeleteViewReports(guid);
		}
	}

	private static bool CanProcessView(Guid viewUID)
	{
		if (viewUID == ViewConstants.MyWorkDetailsViewUID || viewUID == ViewConstants.MyTimesheetViewUID || viewUID == ViewConstants.SelectTasksForTLViewUID)
		{
			return false;
		}
		return true;
	}

	private void b_OnCreateGridHeaderRow(XmlGridBinding sender, XmlGridBindingEventArgs args)
	{
		switch ((ViewConstants.ViewType)Convert.ToInt32(args.Row.GroupData, Thread.CurrentThread.CurrentCulture))
		{
		case ViewConstants.ViewType.PROJECT:
			args.Row.GroupData = PJUtility.GetLocalizedString("ADMIN_VIEWSMAIN_VIEW_TYPE_PROJECT");
			break;
		case ViewConstants.ViewType.PORTFOLIO:
			args.Row.GroupData = PJUtility.GetLocalizedString("ADMIN_VIEWSMAIN_VIEW_TYPE_PROJECT_CENTER");
			break;
		case ViewConstants.ViewType.RESOURCEASSN:
			args.Row.GroupData = PJUtility.GetLocalizedString("ADMIN_VIEWSMAIN_VIEW_TYPE_ASSIGNMENT");
			break;
		case ViewConstants.ViewType.RESCENTER:
			args.Row.GroupData = PJUtility.GetLocalizedString("ADMIN_VIEWSMAIN_VIEW_TYPE_RESOURCE_CENTER");
			break;
		case ViewConstants.ViewType.MYWORK:
			args.Row.GroupData = PJUtility.GetLocalizedString("ADMIN_VIEWSMAIN_VIEW_TYPE_MY_WORK");
			break;
		case ViewConstants.ViewType.RESPLAN:
			args.Row.GroupData = PJUtility.GetLocalizedString("ADMIN_VIEWSMAIN_VIEW_TYPE_RESOURCE_PLANS");
			break;
		case ViewConstants.ViewType.RESTEAM:
			args.Row.GroupData = PJUtility.GetLocalizedString("ADMIN_VIEWSMAIN_VIEW_TYPE_TEAM_ASSIGNMENTS");
			break;
		case ViewConstants.ViewType.BUILDTEAM:
			args.Row.GroupData = PJUtility.GetLocalizedString("ADMIN_VIEWSMAIN_VIEW_TYPE_TEAM_BUILDER");
			break;
		case ViewConstants.ViewType.TIMESHEET:
			args.Row.GroupData = PJUtility.GetLocalizedString("ADMIN_VIEWSMAIN_VIEW_TYPE_TIMESHEET");
			break;
		case ViewConstants.ViewType.ANALYSIS:
			args.Row.GroupData = PJUtility.GetLocalizedString("ADMIN_VIEWSMAIN_VIEW_TYPE_ANALYSIS");
			break;
		case ViewConstants.ViewType.ANALYSIS_PROJECT_SELECTION:
			args.Row.GroupData = PJUtility.GetLocalizedString("ADMIN_VIEWSMAIN_VIEW_TYPE_ANALYSIS_PROJECT_SELECTION");
			break;
		case ViewConstants.ViewType.ENGAGEMENT:
			args.Row.GroupData = PJUtility.GetLocalizedString("ADMIN_VIEWSMAIN_VIEW_TYPE_RESOURCE_REQUESTS");
			break;
		case ViewConstants.ViewType.PROJECTENGAGEMENT:
			args.Row.GroupData = PJUtility.GetLocalizedString("ADMIN_VIEWSMAIN_VIEW_TYPE_PROJECT_ENGAGEMENT");
			break;
		case (ViewConstants.ViewType)4:
			break;
		}
	}

	private void Grid_ItemCreated(object sender, DataGridItemEventArgs e)
	{
		if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
		{
			XmlGridRow xmlGridRow = (XmlGridRow)e.Item.DataItem;
			e.Item.Attributes.Add("TableUID", xmlGridRow["WTABLE_UID"].ToString());
			e.Item.Attributes.Add("ViewType", xmlGridRow["WVIEW_TYPE"].ToString());
		}
	}

	private static void colName_OnAfterInitCell(XmlGridColumn sender, XmlGridColumnEventArgs args)
	{
		if (args.Row.IsGroupHeader && args.Cell.Controls[0] is HtmlAnchor htmlAnchor)
		{
			htmlAnchor.HRef = null;
		}
	}
}
