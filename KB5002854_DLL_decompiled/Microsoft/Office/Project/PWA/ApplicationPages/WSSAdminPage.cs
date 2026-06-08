using System;
using System.ComponentModel;
using System.Data;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.Office.Project.PWA.GridStructs;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class WSSAdminPage : PJWebPage
{
	protected Toolbar idToolbar;

	protected ToolbarButton btnCreate;

	protected ToolbarButton btnEdit;

	protected ToolbarButton btnSync;

	protected ToolbarButton btnDelete;

	protected ToolbarButton btnGoto;

	protected ToolbarButton btnSettings;

	protected bool autoAddUsers;

	protected XmlGrid idDHTMLGrid;

	protected DataSet pageData;

	protected int currentPageIndex;

	public override Guid PageUID
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return PageGuid.ManageWSS;
		}
	}

	private XmlGridStructure GridStruct
	{
		get
		{
			XmlGridStructure xmlGridStructure = new XmlGridStructure();
			xmlGridStructure.Height = "200px";
			XmlGridTextColumn xmlGridTextColumn = new XmlGridTextColumn("Name", PJUtility.GetLocalizedString("ADMIN_MANAGEWSS_PROJECT_NAME_COLUMN_NAME"), "ProjectName", editable: false, base.PjContext);
			xmlGridTextColumn.PageDropdownTemplate = PJUtility.GetLocalizedString("WEBCONTROLS_XMLGRID_PAGEDROPDOWN_WITH_ITEMS_LBL");
			xmlGridTextColumn.OnBeforeInitCell += InitProjNameGridCell;
			XmlGridLinkColumn value = new XmlGridLinkColumn("Address", PJUtility.GetLocalizedString("ADMIN_MANAGEWSS_SITE_ADDRESS_COLUMN_NAME"), "WSSSiteURL", editable: false, base.PjContext);
			XmlGridCheckboxColumn xmlGridCheckboxColumn = new XmlGridProjectModeColumn("Type", PJUtility.GetLocalizedString("ADMIN_MANAGEWSS_MODE_COLUMN_NAME"), "Mode", editable: true, base.PjContext);
			XmlGridTextColumn value2 = new XmlGridTextColumn("List", PJUtility.GetLocalizedString("IMPORT_SITE_PAGE_LIST_COLUMN_NAME"), "List", editable: false, base.PjContext);
			XmlGridTextColumn value3 = new XmlGridTextColumn("Status", PJUtility.GetLocalizedString("SHARED_STATUS_TEXT"), "Status", editable: false, base.PjContext);
			xmlGridCheckboxColumn.OnAfterInitCell += colMode_OnAfterInitCell;
			xmlGridStructure.KeyColumn = "ProjectUID";
			xmlGridStructure.Columns.Add(xmlGridTextColumn);
			xmlGridStructure.Columns.Add(xmlGridCheckboxColumn);
			xmlGridStructure.Columns.Add(value);
			xmlGridStructure.Columns.Add(value2);
			xmlGridStructure.Columns.Add(value3);
			xmlGridStructure.SelectionType = XmlGridSelection.RowCell;
			xmlGridStructure.AllowMultiSelect = true;
			xmlGridStructure.AddSortColumn("ProjectName", ListSortDirection.Ascending);
			xmlGridStructure.ChangelistProps.Add("WSSServerUID", "WSSServerUID");
			xmlGridStructure.ChangelistProps.Add("EPTUid", "EPTUid");
			xmlGridStructure.ChangelistProps.Add("EPT_WSTS_SERVER_UID", "EPT_WSTS_SERVER_UID");
			return xmlGridStructure;
		}
	}

	public override void PJWebPage_OnLoad(EventArgs e)
	{
		PageDescription = PJUtility.GetLocalizedString("PAGE_DESCRIPTION_MANAGEWSS");
		btnCreate = new ToolbarButton("btnCreate", PJUtility.GetLocalizedString("ADMIN_MANAGEWSS_CREATE_SITE_BUTTON_TEXT"), PJUtility.GetLocalizedString("ADMIN_MANAGEWSS_CREATE_SITE_BUTTON_TOOLTIP"), "r", PJUtility.PWAImagePath("newsite.gif"), null, null, fDisplayState: true, fEnabledState: false, ToolbarButton.TriState.None);
		btnEdit = new ToolbarButton("btnEdit", PJUtility.GetLocalizedString("ADMIN_MANAGEWSS_EDIT_SITE_BUTTON_TEXT"), PJUtility.GetLocalizedString("ADMIN_MANAGEWSS_EDIT_SITE_BUTTON_TOOLTIP"), "i", PJUtility.PWAImagePath("editdet.gif"), null, null, fDisplayState: true, fEnabledState: false, ToolbarButton.TriState.None);
		btnSync = new ToolbarButton("btnSync", PJUtility.GetLocalizedString("ADMIN_MANAGEWSS_SYNCHRONIZE_BUTTON_TEXT"), PJUtility.GetLocalizedString("ADMIN_MANAGEWSS_SYNCHRONIZE_BUTTON_TOOLTIP"), "y", PJUtility.PWAImagePath("syncuser.gif"), null, null, fDisplayState: true, fEnabledState: false, ToolbarButton.TriState.None);
		btnDelete = new ToolbarButton("btnDelete", PJUtility.GetLocalizedString("ADMIN_MANAGEWSS_DELETE_SITE_BUTTON_TEXT"), PJUtility.GetLocalizedString("ADMIN_MANAGEWSS_DELETE_SITE_BUTTON_TOOLTIP"), "s", PJUtility.PWAImagePath("delete.gif"), null, null, fDisplayState: true, fEnabledState: false, ToolbarButton.TriState.None);
		btnGoto = new ToolbarButton("btnGoto", PJUtility.GetLocalizedString("ADMIN_MANAGEWSS_GOTO_SITE_ADMIN_BUTTON_TEXT"), PJUtility.GetLocalizedString("ADMIN_MANAGEWSS_GOTO_SITE_ADMIN_TOOLTIP"), "g", PJUtility.PWAImagePath("icongo.gif"), null, null, fDisplayState: true, fEnabledState: false, ToolbarButton.TriState.None, isReadOnlySafe: true);
		btnSettings = new ToolbarButton("btnSettings", PJUtility.GetLocalizedString("ADMIN_MANAGEWSS_PROJECT_SITES_SETTINGS_BUTTON_TEXT"), PJUtility.GetLocalizedString("ADMIN_MANAGEWSS_PROJECT_SITES_SETTINGS_BUTTON_TOOLTIP"), "t", PJUtility.PWAImagePath("projectworkspace.png"), null, null, fDisplayState: true, fEnabledState: true, ToolbarButton.TriState.None, isReadOnlySafe: true);
		currentPageIndex = GetQSNumber("PageIndex");
		btnCreate.OnClientClick = "CreateSite()";
		btnEdit.OnClientClick = "EditSite()";
		btnSync.OnClientClick = "SyncUsers()";
		btnDelete.OnClientClick = "DeleteSite()";
		btnGoto.OnClientClick = "GotoSiteAdministration()";
		btnSettings.OnClientClick = "OpenProjectSitesSettingsDialog()";
		btnSettings.Visible = false;
		idToolbar.PjContext = base.PjContext;
		idToolbar.Add(btnCreate);
		idToolbar.Add(btnEdit);
		if (base.PjContext.Security.PermissionMode != Microsoft.Office.Project.Server.Library.Security.PermissionMode.SharePoint)
		{
			idToolbar.Add(btnSync);
		}
		idToolbar.Add(btnDelete);
		idToolbar.Add(btnGoto);
		idToolbar.Add(btnSettings);
		pageData = new DataSet();
		pageData.Locale = CultureInfo.InvariantCulture;
		DataTable dataTable = pageData.Tables.Add("ProjWSSSites");
		dataTable.Columns.Add("ProjectUID", typeof(Guid));
		dataTable.Columns.Add("ProjectName", typeof(string));
		dataTable.Columns.Add("WSSSiteURL", typeof(string));
		dataTable.Columns.Add("WSSServerUID", typeof(Guid));
		dataTable.Columns.Add("Mode", typeof(bool));
		dataTable.Columns.Add("HasMpp", typeof(bool));
		dataTable.Columns.Add("List", typeof(string));
		dataTable.Columns.Add("Status", typeof(string));
		dataTable.Columns.Add("EPTUid", typeof(Guid));
		dataTable.Columns.Add("EPT_WSTS_SERVER_UID", typeof(Guid));
		dataTable.PrimaryKey = new DataColumn[1] { dataTable.Columns["ProjectUID"] };
		if (!((Control)(object)this).Page.IsPostBack)
		{
			idDHTMLGrid.GridStructure = GridStruct;
			idDHTMLGrid.HeaderStyle.Height = new Unit(22);
		}
		idDHTMLGrid.DataSource = pageData;
		idDHTMLGrid.AllowSorting = true;
		idDHTMLGrid.AllowPaging = true;
		idDHTMLGrid.PagingMode = XmlGrid.XmlGridPagingMode.PageDropdown;
		idDHTMLGrid.PageSize = 100;
		WssSettingsDataSet wssSettingsDataSet = base.PjContext.PSI.WssInteropWebService.ReadWssSettings();
		WssSettingsDataSet.WssAdminRow wssAdminRow = wssSettingsDataSet.WssAdmin[0];
		autoAddUsers = System.Convert.ToBoolean(wssAdminRow.WADMIN_AUTO_ADD_USER_TO_SUBWEB);
		LogUserEngagement("WSSAdmin");
	}

	protected override void OnLoadComplete(EventArgs e)
	{
		((LayoutsPageBase)this).OnLoadComplete(e);
		PopulateAllProjects();
		int num = System.Convert.ToInt32(Math.Ceiling(1.0 * (double)pageData.Tables["ProjWSSSites"].Rows.Count / (double)idDHTMLGrid.PageSize));
		if (currentPageIndex >= 0 && num > 1)
		{
			if (num <= currentPageIndex + 1)
			{
				currentPageIndex = num - 1;
			}
			idDHTMLGrid.CurrentPageIndex = currentPageIndex;
		}
		else
		{
			currentPageIndex = idDHTMLGrid.CurrentPageIndex;
		}
		PopulateProjectDetails();
		idDHTMLGrid.DataBind();
	}

	private void PopulateAllProjects()
	{
		DataSet dataSet = base.PjContext.PSI.PWAWebService.AdminGetAllProjectsAndWorkspacesExtended();
		DataRow[] array = dataSet.Tables[0].Select("", GetSortExpression());
		DataRow[] array2 = array;
		foreach (DataRow dataRow in array2)
		{
			DataRow dataRow2 = pageData.Tables["ProjWSSSites"].NewRow();
			dataRow2["ProjectUID"] = dataRow["PROJ_UID"];
			dataRow2["ProjectName"] = dataRow["PROJ_NAME"];
			dataRow2["WSSSiteURL"] = dataRow["WSS_WORKSPACE_URL"];
			dataRow2["WSSServerUID"] = dataRow["WSTS_SERVER_UID"];
			dataRow2["EPTUid"] = dataRow["EPT_UID"];
			dataRow2["EPT_WSTS_SERVER_UID"] = dataRow["EPT_WSTS_SERVER_UID"];
			pageData.Tables["ProjWSSSites"].Rows.Add(dataRow2);
		}
	}

	private string GetSortExpression()
	{
		string text = string.Empty;
		XmlGridSortColumn sortcol = XmlGridSortColumn.Empty;
		if (idDHTMLGrid.GridStructure.HasSortColumns)
		{
			sortcol = idDHTMLGrid.GridStructure.SortColumns[0];
			if (sortcol.datasrc.Equals("ProjectName", StringComparison.OrdinalIgnoreCase))
			{
				text = "PROJ_NAME";
			}
			else if (sortcol.datasrc.Equals("WSSSiteURL", StringComparison.OrdinalIgnoreCase))
			{
				text = "WSS_WORKSPACE_URL";
			}
		}
		if (string.IsNullOrEmpty(text))
		{
			sortcol.datasrc = "ProjectName";
			sortcol.order = ListSortDirection.Ascending;
			idDHTMLGrid.GridStructure.SortColumns.Clear();
			idDHTMLGrid.GridStructure.AddSortColumn(sortcol);
			text = "PROJ_NAME";
		}
		if (sortcol.order == ListSortDirection.Ascending)
		{
			return text + " ASC";
		}
		return text + " DESC";
	}

	private void PopulateProjectDetails()
	{
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Expected O, but got Unknown
		int num = idDHTMLGrid.CurrentPageIndex * idDHTMLGrid.PageSize;
		int num2 = num + idDHTMLGrid.PageSize;
		DataRowCollection rows = pageData.Tables["ProjWSSSites"].Rows;
		for (int i = num; i < num2 && i < rows.Count; i++)
		{
			DataRow projSitesRow = rows[i];
			if (projSitesRow.IsNull("WSSSiteURL"))
			{
				continue;
			}
			bool foundWorkspace = false;
			ULSTraceLevel traceLevel = ULSTraceLevel.Medium;
			string traceMessage = null;
			SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
			{
				//IL_001c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0022: Expected O, but got Unknown
				try
				{
					string text = (string)projSitesRow["WSSSiteURL"];
					SPSite val = new SPSite(text);
					try
					{
						SPWeb val2 = val.OpenWeb(GetServerRelUrlFromFullUrl(text));
						try
						{
							try
							{
								foundWorkspace = val2.Exists;
							}
							catch (Exception)
							{
								traceLevel = ULSTraceLevel.High;
								traceMessage = "Workspace <{0}> could not be validated for project \"{1}\" ({2})";
							}
							if (foundWorkspace)
							{
								projSitesRow["Mode"] = val2.Features[WSS.PWSVisibilityFeatureUid] != null;
								bool flag = AdminProjectSiteAllocator.HasMppInDocLib(val2);
								projSitesRow["HasMpp"] = flag;
								if (flag)
								{
									projSitesRow["Status"] = PJUtility.GetLocalizedString("ADMIN_MANAGEWSS_STATUS_HASMPP");
								}
								SPList taskList = AdminProjectSiteAllocator.GetTaskList(val2, ensureListIsOverwritable: true);
								if (taskList != null)
								{
									projSitesRow["List"] = taskList.Title;
								}
							}
						}
						finally
						{
							((IDisposable)val2)?.Dispose();
						}
					}
					finally
					{
						((IDisposable)val)?.Dispose();
					}
				}
				catch (FileNotFoundException)
				{
					traceMessage = "Workspace <{0}> not present for project \"{1}\" ({2})";
				}
			});
			if (!foundWorkspace)
			{
				ULS.SendTraceTag(1066206u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, traceLevel, traceMessage, projSitesRow["WSSSiteURL"], PIIUtility.FormatForPIIScrub(projSitesRow["ProjectName"]), projSitesRow["ProjectUID"]);
				projSitesRow["HasMpp"] = false;
			}
		}
	}

	internal static string GetServerRelUrlFromFullUrl(string strUrl)
	{
		int num = strUrl.IndexOf("//");
		if (num < 0 || num == strUrl.Length - 2)
		{
			throw new ArgumentException("Malformed input", "strUrl");
		}
		int num2 = strUrl.IndexOf('/', num + 2);
		string text;
		if (num2 < 0)
		{
			text = "/";
		}
		else
		{
			text = strUrl.Substring(num2);
			if (text.Length > 1 && text[text.Length - 1] == '/')
			{
				text = text.Substring(0, text.Length - 1);
			}
		}
		return text;
	}

	private static void InitProjNameGridCell(XmlGridColumn sender, XmlGridColumnEventArgs args)
	{
		args.Cell.ToolTip = args.DataValue;
	}

	private static void colMode_OnAfterInitCell(XmlGridColumn sender, XmlGridColumnEventArgs args)
	{
		if (args.Cell.Controls[0] is HtmlGenericControl htmlGenericControl)
		{
			XmlGridRow row = args.Row;
			bool flag = (bool)args.Row["HasMpp"];
			Guid guid = (Guid)row["WSSServerUID"];
			if (guid == Guid.Empty || row["Mode"] == DBNull.Value || flag)
			{
				htmlGenericControl.Disabled = true;
				if (flag)
				{
					htmlGenericControl.Attributes["title"] = PSResourceManager.PSI.GetString("VISIBILITY_ERRMSG_PROJECTHASMPPPENDINGIMPORT");
				}
			}
			else
			{
				htmlGenericControl.Attributes["onclick"] = "if (!ChangeMode(this)) { this.checked=!this.checked; }";
			}
		}
		else if (args.Cell.Controls[0] is HtmlControl htmlControl)
		{
			htmlControl.Attributes["contentEditable"] = "false";
		}
	}

	protected override string ProcessCallback(string arg)
	{
		PJServerCallBack pJServerCallBack = new ManageWSSCallBack();
		return pJServerCallBack.ProcessCallBack(arg);
	}
}
