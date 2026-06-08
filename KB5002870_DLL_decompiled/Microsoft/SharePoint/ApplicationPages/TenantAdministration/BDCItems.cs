using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Threading;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.Web.CommandUI;

namespace Microsoft.SharePoint.ApplicationPages.TenantAdministration;

public abstract class BDCItems : BDCBasePage
{
	private static readonly string SortUpImageUrl = SPUtility.LAYOUTS_LATESTVERSION + "images/sortup.gif";

	private static readonly string SortDownImageUrl = SPUtility.LAYOUTS_LATESTVERSION + "images/sortdown.gif";

	protected SPGridView itemsGridView;

	protected Dictionary<string, bool> enableRibbonCommands;

	protected static readonly Type stringType = typeof(string);

	protected SPRibbon ribbon;

	protected bool FoundServiceApp => base.AdminCatalog != null;

	protected override void OnLoad(EventArgs args)
	{
		try
		{
			base.OnLoad(args);
			enableRibbonCommands = new Dictionary<string, bool>();
			if (!((Control)(object)this).Page.IsPostBack)
			{
				InitializeGridView();
				ConfigureRibbon();
			}
		}
		catch (Exception ex)
		{
			if (!(ex is ThreadAbortException))
			{
				BDCBasePage.LogException(ex, "BDCItems.OnLoad");
				RedirectToErrorPage(ex.Message);
			}
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnPreRender(e);
		ribbon = SPRibbon.GetCurrent((Page)(object)this);
		if (ribbon != null)
		{
			((Ribbon)(object)ribbon).CommandUIVisible = true;
			((Ribbon)(object)ribbon).MakeTabAvailable("Ribbon.Read");
			((Ribbon)(object)ribbon).MakeTabAvailable("Ribbon.BDCAdmin");
			((Ribbon)(object)ribbon).InitialTabId = "Ribbon.BDCAdmin";
			((Ribbon)(object)ribbon).Minimized = false;
			ScriptLink.RegisterScriptAfterUI((Control)(object)this, ((Control)(object)this).Page, "CUI.js", false, true);
			ScriptLink.RegisterScriptAfterUI((Control)(object)this, ((Control)(object)this).Page, "SP.Ribbon.js", false, true);
			ScriptLink.RegisterScriptAfterUI((Control)(object)this, ((Control)(object)this).Page, "SP.UI.BDCAdminPages.js", false, true);
			SetRibbonClientData(enableRibbonCommands);
			string text = "\r\n                    function _initBDCAdmin()\r\n                    {{                        \r\n                        SP.UI.BDCAdminPages.BDCAdminPageComponent.registerWithPageManager();\r\n                    }}\r\n                    ExecuteOrDelayUntilScriptLoaded(_initBDCAdmin, \"SP.UI.BDCAdminPages.js\");\r\n";
			SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, typeof(SPRibbon), "Initialize", text);
			text = "\r\n                function DialogCallback(dialogResult, returnValue)\r\n                {\r\n                    if (isFromRibbon != null && isFromRibbon == true && typeof(SP.Ribbon) != \"undefined\" && SP.Ribbon && SP.Ribbon.PageManager)\r\n                    {\r\n                        SP.Ribbon.PageManager.get_instance().restoreFocusToRibbon();\r\n                    }\r\n                    \r\n                    isFromRibbon = null;\r\n                }\r\n\r\n                function ModalDialogCallback(dialogResult)\r\n                {\r\n                    if (typeof(SP.Ribbon) != \"undefined\" && SP.Ribbon && SP.Ribbon.PageManager)\r\n                    {\r\n                        SP.Ribbon.PageManager.get_instance().restoreFocusToRibbon();\r\n                    }\r\n                }";
			SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, ((object)this).GetType(), "SetFocusBackToRibbon", text);
		}
	}

	public void Sort(object sender, GridViewSortEventArgs args)
	{
		if (args == null)
		{
			throw new ArgumentNullException("args");
		}
		SetSortParameters((Control)(object)itemsGridView, args);
		InitializeGridView();
		ConfigureRibbon();
	}

	protected abstract void InitializeGridView();

	protected abstract void ConfigureRibbon();

	protected void SetSortParameters(Control gridView, GridViewSortEventArgs args)
	{
		if (gridView == null)
		{
			throw new ArgumentNullException("gridView");
		}
		if (args == null)
		{
			throw new ArgumentNullException("args");
		}
		string sortField = GetSortField(gridView.ID);
		if (args.SortExpression.Equals(sortField))
		{
			string sortDirection = GetSortDirection(gridView.ID);
			SetSortDirection(direction: (!"asc".Equals(sortDirection)) ? "asc" : "desc", id: gridView.ID);
		}
		else
		{
			SetSortField(gridView.ID, args.SortExpression);
		}
	}

	protected void SetInitialViewName(string viewName)
	{
		if (viewName == null)
		{
			throw new ArgumentNullException("viewName");
		}
		string text = "var InitialViewName = \"" + viewName + "\";";
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, typeof(SPRibbon), "BdcRibbonInitialView", text);
	}

	protected void SetRibbonClientData(Dictionary<string, bool> supportRibbonCommands)
	{
		if (supportRibbonCommands == null)
		{
			throw new ArgumentNullException("supportRibbonCommands");
		}
		StringBuilder stringBuilder = new StringBuilder("var BDCRibbonEnable = new Array(" + 27 + "); \r\n                var BDCRibbonUrl = new Array(" + 27 + ");");
		stringBuilder.Append("BDCRibbonEnable['");
		stringBuilder.Append("BDCImportModel");
		stringBuilder.Append("']=");
		stringBuilder.Append(BDCAdminHelper.ConvertBoolToString(supportRibbonCommands, "BDCImportModel"));
		stringBuilder.Append(";");
		stringBuilder.Append("BDCRibbonEnable['");
		stringBuilder.Append("BDCDeleteModel");
		stringBuilder.Append("']=");
		stringBuilder.Append(BDCAdminHelper.ConvertBoolToString(supportRibbonCommands, "BDCDeleteModel"));
		stringBuilder.Append(";");
		stringBuilder.Append("BDCRibbonEnable['");
		stringBuilder.Append("BDCExportModel");
		stringBuilder.Append("']=");
		stringBuilder.Append(BDCAdminHelper.ConvertBoolToString(supportRibbonCommands, "BDCExportModel"));
		stringBuilder.Append(";");
		stringBuilder.Append("BDCRibbonEnable['");
		stringBuilder.Append("BDCSetPermissons");
		stringBuilder.Append("']=");
		stringBuilder.Append(BDCAdminHelper.ConvertBoolToString(supportRibbonCommands, "BDCSetPermissons"));
		stringBuilder.Append(";");
		stringBuilder.Append("BDCRibbonEnable['");
		stringBuilder.Append("BDCAssignAdmins");
		stringBuilder.Append("']=");
		stringBuilder.Append(BDCAdminHelper.ConvertBoolToString(supportRibbonCommands, "BDCAssignAdmins"));
		stringBuilder.Append(";");
		stringBuilder.Append("BDCRibbonEnable['");
		stringBuilder.Append("BDCSelectView");
		stringBuilder.Append("']=");
		stringBuilder.Append(BDCAdminHelper.ConvertBoolToString(supportRibbonCommands, "BDCSelectView"));
		stringBuilder.Append(";");
		stringBuilder.Append("BDCRibbonEnable['");
		stringBuilder.Append("ViewSelectionMenuOpen");
		stringBuilder.Append("']=");
		stringBuilder.Append(BDCAdminHelper.ConvertBoolToString(supportRibbonCommands, "ViewSelectionMenuOpen"));
		stringBuilder.Append(";");
		stringBuilder.Append("BDCRibbonEnable['");
		stringBuilder.Append("ViewSelectionMenuClose");
		stringBuilder.Append("']=");
		stringBuilder.Append(BDCAdminHelper.ConvertBoolToString(supportRibbonCommands, "ViewSelectionMenuClose"));
		stringBuilder.Append(";");
		stringBuilder.Append("BDCRibbonEnable['");
		stringBuilder.Append("ViewApplicationModels");
		stringBuilder.Append("']=");
		stringBuilder.Append(BDCAdminHelper.ConvertBoolToString(supportRibbonCommands, "ViewApplicationModels"));
		stringBuilder.Append(";");
		stringBuilder.Append("BDCRibbonEnable['");
		stringBuilder.Append("ViewLobSystems");
		stringBuilder.Append("']=");
		stringBuilder.Append(BDCAdminHelper.ConvertBoolToString(supportRibbonCommands, "ViewLobSystems"));
		stringBuilder.Append(";");
		stringBuilder.Append("BDCRibbonEnable['");
		stringBuilder.Append("ViewEntities");
		stringBuilder.Append("']=");
		stringBuilder.Append(BDCAdminHelper.ConvertBoolToString(supportRibbonCommands, "ViewEntities"));
		stringBuilder.Append(";");
		stringBuilder.Append("BDCRibbonEnable['");
		stringBuilder.Append("BDCAdminTab");
		stringBuilder.Append("']=");
		stringBuilder.Append(BDCAdminHelper.ConvertBoolToString(supportRibbonCommands, "BDCAdminTab"));
		stringBuilder.Append(";");
		stringBuilder.Append("BDCRibbonEnable['");
		stringBuilder.Append("BDCManageApplicationModels");
		stringBuilder.Append("']=");
		stringBuilder.Append(BDCAdminHelper.ConvertBoolToString(supportRibbonCommands, "BDCManageApplicationModels"));
		stringBuilder.Append(";");
		stringBuilder.Append("BDCRibbonEnable['");
		stringBuilder.Append("BDCManagePermissions");
		stringBuilder.Append("']=");
		stringBuilder.Append(BDCAdminHelper.ConvertBoolToString(supportRibbonCommands, "BDCManagePermissions"));
		stringBuilder.Append(";");
		stringBuilder.Append("BDCRibbonEnable['");
		stringBuilder.Append("BDCViewModel");
		stringBuilder.Append("']=");
		stringBuilder.Append(BDCAdminHelper.ConvertBoolToString(supportRibbonCommands, "BDCViewModel"));
		stringBuilder.Append(";");
		stringBuilder.Append("BDCRibbonEnable['");
		stringBuilder.Append("BDCManageViews");
		stringBuilder.Append("']=");
		stringBuilder.Append(BDCAdminHelper.ConvertBoolToString(supportRibbonCommands, "BDCManageViews"));
		stringBuilder.Append(";");
		stringBuilder.Append("BDCRibbonEnable['");
		stringBuilder.Append("BDCAdminManageTabEditSettings");
		stringBuilder.Append("']=");
		stringBuilder.Append(BDCAdminHelper.ConvertBoolToString(supportRibbonCommands, "BDCAdminManageTabEditSettings"));
		stringBuilder.Append(";");
		stringBuilder.Append("BDCRibbonEnable['");
		stringBuilder.Append("BDCAdminManageTabDelete");
		stringBuilder.Append("']=");
		stringBuilder.Append(BDCAdminHelper.ConvertBoolToString(supportRibbonCommands, "BDCAdminManageTabDelete"));
		stringBuilder.Append(";");
		stringBuilder.Append("BDCRibbonEnable['");
		stringBuilder.Append("BDCAdminManageTabCloseView");
		stringBuilder.Append("']=");
		stringBuilder.Append(BDCAdminHelper.ConvertBoolToString(supportRibbonCommands, "BDCAdminManageTabCloseView"));
		stringBuilder.Append(";");
		stringBuilder.Append("BDCRibbonEnable['");
		stringBuilder.Append("BDCAdminManageTab");
		stringBuilder.Append("']=");
		stringBuilder.Append(BDCAdminHelper.ConvertBoolToString(supportRibbonCommands, "BDCAdminManageTab"));
		stringBuilder.Append(";");
		stringBuilder.Append("BDCRibbonEnable['");
		stringBuilder.Append("BDCAdminManageTabApplicationManagementGroup");
		stringBuilder.Append("']=");
		stringBuilder.Append(BDCAdminHelper.ConvertBoolToString(supportRibbonCommands, "BDCAdminManageTabApplicationManagementGroup"));
		stringBuilder.Append(";");
		stringBuilder.Append("BDCRibbonEnable['");
		stringBuilder.Append("BDCAdminManageTabCloseGroup");
		stringBuilder.Append("']=");
		stringBuilder.Append(BDCAdminHelper.ConvertBoolToString(supportRibbonCommands, "BDCAdminManageTabCloseGroup"));
		stringBuilder.Append(";");
		stringBuilder.Append("BDCRibbonEnable['");
		stringBuilder.Append("BDCAdminManageTabActionManagementGroup");
		stringBuilder.Append("']=");
		stringBuilder.Append(BDCAdminHelper.ConvertBoolToString(supportRibbonCommands, "BDCAdminManageTabActionManagementGroup"));
		stringBuilder.Append(";");
		stringBuilder.Append("BDCRibbonEnable['");
		stringBuilder.Append("BDCAdminManageTabAddAction");
		stringBuilder.Append("']=");
		stringBuilder.Append(BDCAdminHelper.ConvertBoolToString(supportRibbonCommands, "BDCAdminManageTabAddAction"));
		stringBuilder.Append(";");
		stringBuilder.Append("BDCRibbonEnable['");
		stringBuilder.Append("BDCAdminManageTabDeleteAction");
		stringBuilder.Append("']=");
		stringBuilder.Append(BDCAdminHelper.ConvertBoolToString(supportRibbonCommands, "BDCAdminManageTabDeleteAction"));
		stringBuilder.Append(";");
		stringBuilder.Append("BDCRibbonEnable['");
		stringBuilder.Append("BDCAdminManageTabEditAction");
		stringBuilder.Append("']=");
		stringBuilder.Append(BDCAdminHelper.ConvertBoolToString(supportRibbonCommands, "BDCAdminManageTabEditAction"));
		stringBuilder.Append(";");
		string navigateUrlAppendGoToPage = BDCAdminHelper.GetNavigateUrlAppendGoToPage("TA_AddBDCApplication.aspx");
		stringBuilder.Append("BDCRibbonUrl['");
		stringBuilder.Append("BDCImportModel");
		stringBuilder.Append("']='");
		stringBuilder.Append(navigateUrlAppendGoToPage);
		stringBuilder.Append("';");
		navigateUrlAppendGoToPage = BDCAdminHelper.GetNavigateUrlAppendGoToPage("TA_ManageBDCPermissions.aspx?ObjectType=Admin");
		stringBuilder.Append("BDCRibbonUrl['");
		stringBuilder.Append("BDCAssignAdmins");
		stringBuilder.Append("']='");
		stringBuilder.Append(navigateUrlAppendGoToPage);
		stringBuilder.Append("';");
		navigateUrlAppendGoToPage = BDCAdminHelper.GetNavigateUrlAppendGoToPage("TA_BDCApplications.aspx");
		stringBuilder.Append("BDCRibbonUrl['");
		stringBuilder.Append("BDCAdminManageTabCloseView");
		stringBuilder.Append("']='");
		stringBuilder.Append(navigateUrlAppendGoToPage);
		stringBuilder.Append("';");
		navigateUrlAppendGoToPage = BDCAdminHelper.GetNavigateUrlAppendGoToPage("TA_ExportBDCApplication.aspx?ModelName=");
		stringBuilder.Append("BDCRibbonUrl['");
		stringBuilder.Append("BDCExportModel");
		stringBuilder.Append("']='");
		stringBuilder.Append(navigateUrlAppendGoToPage);
		stringBuilder.Append("';");
		navigateUrlAppendGoToPage = BDCAdminHelper.GetNavigateUrlAppendGoToPage("TA_BDCApplications.aspx");
		stringBuilder.Append("BDCRibbonUrl['");
		stringBuilder.Append("ViewApplicationModels");
		stringBuilder.Append("']='");
		stringBuilder.Append(navigateUrlAppendGoToPage);
		stringBuilder.Append("';");
		navigateUrlAppendGoToPage = BDCAdminHelper.GetNavigateUrlAppendGoToPage("TA_ViewBDCLobSystems.aspx");
		stringBuilder.Append("BDCRibbonUrl['");
		stringBuilder.Append("ViewLobSystems");
		stringBuilder.Append("']='");
		stringBuilder.Append(navigateUrlAppendGoToPage);
		stringBuilder.Append("';");
		navigateUrlAppendGoToPage = BDCAdminHelper.GetNavigateUrlAppendGoToPage("TA_ViewBDCApplication.aspx");
		stringBuilder.Append("BDCRibbonUrl['");
		stringBuilder.Append("ViewEntities");
		stringBuilder.Append("']='");
		stringBuilder.Append(navigateUrlAppendGoToPage);
		stringBuilder.Append("';");
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, typeof(SPRibbon), "BdcRibbon", stringBuilder.ToString());
	}

	protected string GetSortField(string id)
	{
		return ((Control)(object)this).ViewState["SortField" + id] as string;
	}

	protected string GetSortDirection(string id)
	{
		return ((Control)(object)this).ViewState["SortDirection" + id] as string;
	}

	protected void SetSortField(string id, string field)
	{
		((Control)(object)this).ViewState.Add("SortField" + id, field);
		SetSortDirection(id, "asc");
	}

	protected void SetSortDirection(string id, string direction)
	{
		((Control)(object)this).ViewState.Add("SortDirection" + id, direction);
	}

	protected void AddSortArrow(GridView gridView)
	{
		if (gridView == null)
		{
			throw new ArgumentNullException("gridView");
		}
		string sortField = GetSortField(gridView.ID);
		string sortDirection = GetSortDirection(gridView.ID);
		int num = 0;
		foreach (DataControlField column in gridView.Columns)
		{
			if (!column.SortExpression.Equals(sortField))
			{
				num++;
				continue;
			}
			break;
		}
		if (num < gridView.Columns.Count && gridView.HeaderRow != null)
		{
			Image image = new Image();
			image.Style.Add("margin-left", "2px");
			string format = SPResource.GetString("BDC_SortUpToolTip", new object[0]);
			if ("asc".Equals(sortDirection))
			{
				image.ImageUrl = SortUpImageUrl;
			}
			else
			{
				image.ImageUrl = SortDownImageUrl;
				format = SPResource.GetString("BDC_SortDownToolTip", new object[0]);
			}
			image.AlternateText = string.Format(CultureInfo.CurrentUICulture, format, new object[1] { gridView.Columns[num].HeaderText });
			gridView.HeaderRow.Cells[num].Controls.Add(image);
		}
	}

	protected static void SetSortLinkTitles(GridView gridView, string gridViewName)
	{
		int num = 0;
		if (gridView == null)
		{
			return;
		}
		foreach (DataControlField column in gridView.Columns)
		{
			if (gridView.HeaderRow != null && gridView.HeaderRow.Cells[num] != null && gridView.HeaderRow.Cells[num].Controls != null)
			{
				foreach (Control control in gridView.HeaderRow.Cells[num].Controls)
				{
					if (control is WebControl webControl)
					{
						string toolTip = string.Format(CultureInfo.CurrentUICulture, SPResource.GetString("BDC_SortFieldToolTip", new object[0]), new object[2] { gridViewName, column.HeaderText });
						webControl.ToolTip = toolTip;
					}
				}
			}
			num++;
		}
	}
}
