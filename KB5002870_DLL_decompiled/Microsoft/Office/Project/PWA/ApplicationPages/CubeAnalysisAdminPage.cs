using System;
using System.ComponentModel;
using System.Data;
using System.Security.Permissions;
using System.Web;
using System.Web.Services.Protocols;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.Office.Project.PWA.GridStructs;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public class CubeAnalysisAdminPage : PJWebPage
{
	private enum sections
	{
		Type,
		Title,
		ID,
		DataAccess
	}

	private class CubeAnalysisAdminCallback : PJServerCallBack
	{
		private struct CubeCubeSelectForm
		{
			public bool isSetDefault;

			public bool isSetEnabled;

			public Guid olapCubeSettingGuid;
		}

		private static string decodeURI(string uriStr)
		{
			if (uriStr.Length <= 0)
			{
				return string.Empty;
			}
			return HttpUtility.UrlDecode(uriStr);
		}

		protected override void ProcessRequest()
		{
			try
			{
				CubeCubeSelectForm cubeCubeSelectForm = default(CubeCubeSelectForm);
				string g = decodeURI(GetInputAsString("OlapCubeSettingGuid"));
				cubeCubeSelectForm.olapCubeSettingGuid = new Guid(g);
				string inputAsString = GetInputAsString("SetEnabled");
				if (inputAsString != "undefined")
				{
					cubeCubeSelectForm.isSetEnabled = inputAsString == "true";
					base.PjContext.InProc.CubeAdmin.ElevatedSetOlapDatabaseEnabled(cubeCubeSelectForm.olapCubeSettingGuid, cubeCubeSelectForm.isSetEnabled);
				}
				inputAsString = GetInputAsString("SetDefault");
				if (inputAsString != "undefined")
				{
					cubeCubeSelectForm.isSetDefault = inputAsString == "true";
					if (cubeCubeSelectForm.isSetDefault)
					{
						base.PjContext.InProc.CubeAdmin.ElevatedSetDefaultOlapDatabase(cubeCubeSelectForm.olapCubeSettingGuid);
					}
				}
			}
			catch (SoapException ex)
			{
				base.Error = -1;
				base.Message = ex.Message;
			}
		}
	}

	protected XmlGrid idCubeSelectGrid;

	protected Toolbar idtoolbarCubeAction;

	protected ToolbarButton btnNew;

	protected ToolbarButton btnSettings;

	protected ToolbarButton btnDelete;

	protected ToolbarButton btnCopy;

	protected ToolbarButton btnRefresh;

	protected ToolbarButton btnBuildNow;

	protected string initialMessage;

	protected string redirectTarget;

	protected int olapDatabasesCount;

	private string[,] ResourcesGrid = new string[8, 4]
	{
		{ "Link", "", "ID_ASDatabaseName", "WADMIN_CUBE_NAME" },
		{ "Text", "", "ID_ASServerName", "WADMIN_CUBE_OLAP_SERVER" },
		{ "Link", "", "ID_Status", "AS_DATABASE_STATUS" },
		{ "Text", "", "ID_LastRun", "WADMIN_AUTO_LAST_RUN" },
		{ "CheckBox", "", "ID_Default", "WADMIN_IS_DATABASE_DEFAULT" },
		{ "CheckBox", "", "ID_Enabled", "WADMIN_IS_DATABASE_ENABLED" },
		{ "Text", "", "ID_Schedule", "WADMIN_UPDATE_RECUR" },
		{ "Text", "", "ID_Description", "WADMIN_CUBE_DESCRIPTION" }
	};

	public override Guid PageUID
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return PageGuid.CubeAnalysisAdmin;
		}
	}

	public override void PJWebPage_OnLoad(EventArgs e)
	{
		PageDescription = PJUtility.GetLocalizedString("PAGE_DESCRIPTION_CUBEANALYSISADMIN");
		InitGrid();
		InitToolbar();
		LogUserEngagement("CubeAnalysisAdmin");
	}

	public void InitGrid()
	{
		CubeSettingsDataSet cubeSettingsDataSet = ((!base.PjContext.IsCentralAdmin) ? base.PjContext.PSI.CubeAdminWebService.ReadOlapDatabaseSettingList() : base.PjContext.InProc.CubeAdmin.ElevatedReadOlapDatabaseSettingList());
		_ = cubeSettingsDataSet.CubeSettings.Rows.Count;
		InitXmlGridInternal(idCubeSelectGrid, cubeSettingsDataSet);
	}

	private void InitToolbar()
	{
		bool isCentralAdmin = base.PjContext.IsCentralAdmin;
		btnNew = new ToolbarButton("tbNew", PJUtility.GetLocalizedString("CUBEADMIN_CUBEANALYSISADMIN_ADD"), null, "N", PJUtility.PWAImagePath("NewItem.gif"), null, null, fDisplayState: true, isCentralAdmin, ToolbarButton.TriState.None);
		btnSettings = new ToolbarButton("tbSettings", PJUtility.GetLocalizedString("CUBEADMIN_CUBEANALYSISADMIN_SETTINGS"), null, "S", PJUtility.PWAImagePath("ViewOptions.gif"), null, null, fDisplayState: true, fEnabledState: true, ToolbarButton.TriState.None, isReadOnlySafe: true);
		btnCopy = new ToolbarButton("tbCopy", PJUtility.GetLocalizedString("CUBEADMIN_CUBEANALYSISADMIN_COPY"), null, "Y", PJUtility.PWAImagePath("Copy.gif"), null, null, fDisplayState: true, isCentralAdmin, ToolbarButton.TriState.None);
		btnDelete = new ToolbarButton("tbDelete", PJUtility.GetLocalizedString("CUBEADMIN_CUBEANALYSISADMIN_DELETE"), null, "L", PJUtility.PWAImagePath("Delete.gif"), null, null, fDisplayState: true, isCentralAdmin, ToolbarButton.TriState.None);
		btnBuildNow = new ToolbarButton("tbBuildNow", PJUtility.GetLocalizedString("CUBEADMIN_CUBEANALYSISADMIN_BUILDNOW"), null, "B", PJUtility.PWAImagePath("CubeBuildHS.png"), null, null, fDisplayState: true, isCentralAdmin, ToolbarButton.TriState.None);
		btnRefresh = new ToolbarButton("tbRefresh", PJUtility.GetLocalizedString("CUBEADMIN_CUBEANALYSISADMIN_REFRESH"), null, "S", PJUtility.PWAImagePath("refresh.gif"), null, null, fDisplayState: true, isCentralAdmin, ToolbarButton.TriState.None, isReadOnlySafe: true);
		btnNew.ServerClick += btnAdd_ServerClick;
		btnSettings.ServerClick += btnSettings_ServerClick;
		btnCopy.ServerClick += btnCopy_ServerClick;
		btnDelete.ServerClick += btnDelete_ServerClick;
		btnBuildNow.ServerClick += btnBuildNow_ServerClick;
		btnRefresh.ServerClick += btnRefresh_ServerClick;
		idtoolbarCubeAction.PjContext = base.PjContext;
		idtoolbarCubeAction.Add(btnNew);
		idtoolbarCubeAction.Add(btnSettings);
		idtoolbarCubeAction.Add(btnCopy);
		idtoolbarCubeAction.Add(btnDelete);
		idtoolbarCubeAction.Add(btnBuildNow);
		idtoolbarCubeAction.Add(btnRefresh);
		btnDelete.OnClientClick = "OnDeleteConfirm();";
		if (olapDatabasesCount > CubeBuildingService.MAX_OLAP_DATABASES)
		{
			btnNew.Enabled = false;
		}
	}

	private void btnAdd_ServerClick(object sender, CommandEventArgs e)
	{
		base.PjContext.RedirectPWAPage("CubeAdmin/CubeGenAdmin.aspx?Action=Add&" + base.PjContext.SiteIdParameter);
	}

	private void btnCopy_ServerClick(object sender, CommandEventArgs e)
	{
		if (idCubeSelectGrid.SelectedRows == null || idCubeSelectGrid.SelectedRows.Count == 0)
		{
			AddPageError(GetLocalizedString("CUBEADMIN_CUBEANALYSISADMIN_SELECTIONREQUIRED"));
			return;
		}
		base.PjContext.RedirectPWAPage(string.Concat("CubeAdmin/CubeGenAdmin.aspx?Action=Copy&CubeDbUID=", idCubeSelectGrid.SelectedRows[0].RowID, "&", base.PjContext.SiteIdParameter));
	}

	private void btnSettings_ServerClick(object sender, CommandEventArgs e)
	{
		if (idCubeSelectGrid.SelectedRows == null || idCubeSelectGrid.SelectedRows.Count == 0)
		{
			AddPageError(GetLocalizedString("CUBEADMIN_CUBEANALYSISADMIN_SELECTIONREQUIRED"));
		}
		else if (base.PjContext.IsCentralAdmin)
		{
			base.PjContext.RedirectPWAPage(string.Concat("CubeAdmin/CubeFieldSelect.aspx?Action=Set&CubeDbUID=", idCubeSelectGrid.SelectedRows[0].RowID, "&", base.PjContext.SiteIdParameter));
		}
		else
		{
			base.PjContext.RedirectPWAPage("CubeAdmin/CubeFieldSelect.aspx?Action=Set&CubeDbUID=" + idCubeSelectGrid.SelectedRows[0].RowID);
		}
	}

	private void btnDelete_ServerClick(object sender, CommandEventArgs e)
	{
		if (idCubeSelectGrid.SelectedRows != null && idCubeSelectGrid.SelectedRows.Count > 0)
		{
			try
			{
				base.PjContext.InProc.CubeAdmin.ElevatedDeleteOlapDatabaseSetting((Guid)idCubeSelectGrid.SelectedRows[0].RowID);
				base.PjContext.RedirectPWAPage("CubeAdmin/CubeAnalysisAdmin.aspx?" + base.PjContext.SiteIdParameter);
				return;
			}
			catch (SoapException e2)
			{
				string text = string.Empty;
				PSClientError pSClientError = new PSClientError(e2);
				PSErrorInfo[] allErrors = pSClientError.GetAllErrors();
				for (int i = 0; i < allErrors.Length; i++)
				{
					if (allErrors[i].ErrId == PSErrorID.CBSDeleteOlapDatabaseSetting)
					{
						text = "CUBEADMIN_CUBEGENADMIN_DELETE_DEFAULT_Error";
						break;
					}
				}
				if (string.IsNullOrEmpty(text))
				{
					text = "CUBEADMIN_CUBEGENADMIN_SVR_Error";
				}
				AddPageError(GetLocalizedString(text));
				return;
			}
		}
		AddPageError(GetLocalizedString("CUBEADMIN_CUBEANALYSISADMIN_SELECTIONREQUIRED"));
	}

	private void btnBuildNow_ServerClick(object sender, CommandEventArgs e)
	{
		if (idCubeSelectGrid.SelectedRows != null && idCubeSelectGrid.SelectedRows.Count > 0)
		{
			try
			{
				base.PjContext.InProc.CubeAdmin.ElevatedBuildOlapDatabase((Guid)idCubeSelectGrid.SelectedRows[0].RowID);
				base.PjContext.RedirectPWAPage("CubeAdmin/CubeAnalysisAdmin.aspx?" + base.PjContext.SiteIdParameter);
				return;
			}
			catch (SoapException)
			{
				AddPageError(GetLocalizedString("CUBEADMIN_CUBEGENADMIN_SVR_Error"));
				return;
			}
		}
		AddPageError(GetLocalizedString("CUBEADMIN_CUBEANALYSISADMIN_SELECTIONREQUIRED"));
	}

	private void btnRefresh_ServerClick(object sender, CommandEventArgs e)
	{
	}

	private static void SliceDataTable(ref DataTable dTableResult, DataTable dTableIn)
	{
		dTableResult = dTableIn.Clone();
		DataRow[] array = dTableIn.Select();
		for (int i = 0; i < array.Length; i++)
		{
			dTableResult.ImportRow(array[i]);
		}
		dTableResult.AcceptChanges();
	}

	private void InitXmlGridInternal(XmlGrid grid, CubeSettingsDataSet cubeSettings)
	{
		grid.GridStructure = GetGridStruct();
		grid.HeaderStyle.Height = new Unit(22);
		grid.PagerStyle.Mode = PagerMode.NumericPages;
		DataTable dTableResult = null;
		SliceDataTable(ref dTableResult, cubeSettings.CubeSettings);
		grid.DataSource = dTableResult;
		grid.AllowSorting = true;
		grid.AllowPaging = false;
		grid.BackImageUrl = "";
		grid.DataBind();
	}

	private XmlGridStructure GetGridStruct()
	{
		XmlGridStructure xmlGridStructure = new XmlGridStructure();
		XmlGridColumn xmlGridColumn = null;
		try
		{
			int num = 0;
			ResourcesGrid[num, 1] = PJUtility.GetLocalizedString("CUBEADMIN_CUBEANALYSISADMIN_ASDATABASENAME");
			if (!base.PjContext.IsCentralAdmin)
			{
				ResourcesGrid[num, 0] = "Text";
			}
			ResourcesGrid[++num, 1] = PJUtility.GetLocalizedString("CUBEADMIN_CUBEANALYSISADMIN_ASSERVERNAME");
			ResourcesGrid[++num, 1] = PJUtility.GetLocalizedString("CUBEADMIN_CUBEANALYSISADMIN_STATUS");
			if (!base.PjContext.IsCentralAdmin)
			{
				ResourcesGrid[num, 0] = "Text";
			}
			ResourcesGrid[++num, 1] = PJUtility.GetLocalizedString("CUBEADMIN_CUBEANALYSISADMIN_LASTRUN");
			ResourcesGrid[++num, 1] = PJUtility.GetLocalizedString("CUBEADMIN_CUBEANALYSISADMIN_DEFAULT");
			ResourcesGrid[++num, 1] = PJUtility.GetLocalizedString("CUBEADMIN_CUBEANALYSISADMIN_ENABLED");
			ResourcesGrid[++num, 1] = PJUtility.GetLocalizedString("CUBEADMIN_CUBEANALYSISADMIN_SCHEDULE");
			ResourcesGrid[++num, 1] = PJUtility.GetLocalizedString("CUBEADMIN_CUBEANALYSISADMIN_DESCRIPTION");
		}
		catch (SoapException)
		{
			AddPageError(GetLocalizedString("CUBEADMIN_CUBEGENADMIN_SVR_Error"));
		}
		for (int i = 0; i < ResourcesGrid.GetLength(0); i++)
		{
			switch (ResourcesGrid[i, 0])
			{
			case "Text":
				xmlGridColumn = new XmlGridTextColumn(ResourcesGrid[i, 2], ResourcesGrid[i, 1], ResourcesGrid[i, 3], editable: false, base.PjContext);
				break;
			case "CheckBox":
				xmlGridColumn = new XmlGridCheckboxColumn(ResourcesGrid[i, 2], ResourcesGrid[i, 1], ResourcesGrid[i, 3], editable: true, base.PjContext);
				break;
			case "Link":
				xmlGridColumn = new XmlGridLinkColumn(ResourcesGrid[i, 2], ResourcesGrid[i, 1], ResourcesGrid[i, 3], editable: false, base.PjContext);
				break;
			}
			if (xmlGridColumn == null)
			{
				continue;
			}
			xmlGridColumn.DefaultValue = "";
			xmlGridStructure.Columns.Add(xmlGridColumn);
			if (ResourcesGrid[i, 2] == "ID_Status")
			{
				xmlGridColumn.AddTranslation(0, PJUtility.GetLocalizedString("CUBEADMIN_CUBEANALYSISADMIN_NOTBUILT"));
				xmlGridColumn.AddTranslation(2, PJUtility.GetLocalizedString("CUBEADMIN_CUBEANALYSISADMIN_FAILURE"));
				xmlGridColumn.AddTranslation(1, PJUtility.GetLocalizedString("CUBEADMIN_CUBEANALYSISADMIN_SUCCESS"));
				xmlGridColumn.AddTranslation(3, PJUtility.GetLocalizedString("CUBEADMIN_CUBEANALYSISADMIN_PROCESSING"));
			}
			if (base.PjContext.IsCentralAdmin)
			{
				if (ResourcesGrid[i, 2] == "ID_Status")
				{
					XmlGridLinkColumn xmlGridLinkColumn = xmlGridColumn as XmlGridLinkColumn;
					xmlGridLinkColumn.Url = "javascript:ShowDatabaseStatus()";
				}
				if (ResourcesGrid[i, 2] == "ID_ASDatabaseName")
				{
					XmlGridLinkColumn xmlGridLinkColumn2 = xmlGridColumn as XmlGridLinkColumn;
					xmlGridLinkColumn2.Url = "javascript:EditOlapDatabase()";
				}
			}
			if (ResourcesGrid[i, 2] == "ID_Schedule")
			{
				Action<XmlGridColumn, XmlGridColumnEventArgs> action = delegate(XmlGridColumn sender, XmlGridColumnEventArgs args)
				{
					InitStatusGridCell(sender, args, base.PjTextConverter);
				};
				xmlGridColumn.OnAfterInitCell += action.Invoke;
			}
			if (ResourcesGrid[i, 2] == "ID_LastRun")
			{
				xmlGridColumn.OnAfterInitCell += InitLastRunGridCell;
			}
		}
		xmlGridStructure.KeyColumn = "WADMIN_AS_DATABASE_UID";
		xmlGridStructure.ClientValidation = false;
		xmlGridStructure.SelectionType = XmlGridSelection.RowOnly;
		xmlGridStructure.AllowMultiSelect = false;
		xmlGridStructure.AllowRowInsert = true;
		xmlGridStructure.AllowRowDelete = true;
		xmlGridStructure.AddSortColumn("WADMIN_AS_DATABASE_UID", ListSortDirection.Ascending);
		xmlGridStructure.ChangelistProps.Add("OlapDatabaseStatus", "AS_DATABASE_STATUS");
		return xmlGridStructure;
	}

	private static void InitLastRunGridCell(XmlGridColumn sender, XmlGridColumnEventArgs args)
	{
		if ((int)args.Row["AS_DATABASE_STATUS"] == 0)
		{
			args.Cell.Text = string.Empty;
		}
	}

	private static void InitStatusGridCell(XmlGridColumn sender, XmlGridColumnEventArgs args, TextConverter tc)
	{
		string text;
		if ((byte)args.Row["WADMIN_UPDATE_RECUR"] != 0)
		{
			text = PJUtility.GetLocalizedString("CUBESTATUS_UPDATEDEMAND_LBL");
		}
		else
		{
			int num = (int)args.Row["WADMIN_UPDATE_FREQ_EVERY"];
			int iTimeUnit = (int)args.Row["WADMIN_UPDATE_FREQ_UNIT"];
			string text2 = TimeUnitToString(iTimeUnit, num > 1);
			DateTime dateTime = PJUtility.GetTodaysLocalDate().AddMinutes((int)args.Row["WADMIN_UPDATE_FREQ_START_TIME"] * 30);
			DateTime dateTime2 = (DateTime)args.Row["WADMIN_UPDATE_FREQ_START_DATE"];
			string localizedString = PJUtility.GetLocalizedString("CUBEADMIN_CUBESTATUS_UPDATE_FREQUENCY");
			text = PJUtility.FormatString(localizedString, num, text2, tc.Date.ToString(dateTime2, DateFormatType.ShortDate), tc.Date.ToString(dateTime, DateFormatType.ShortTime));
		}
		args.Cell.Text = text;
		args.Cell.Style.Add(HtmlTextWriterStyle.Color, "#62709C");
	}

	private static string TimeUnitToString(int iTimeUnit, bool fPlural)
	{
		string result = string.Empty;
		switch (iTimeUnit)
		{
		case 0:
			result = (fPlural ? PJUtility.GetLocalizedString("CUBEADMIN_CUBESTATUS_DAYS") : PJUtility.GetLocalizedString("CUBEADMIN_CUBESTATUS_DAY"));
			break;
		case 1:
			result = (fPlural ? PJUtility.GetLocalizedString("CUBEADMIN_CUBESTATUS_WEEKS") : PJUtility.GetLocalizedString("CUBEADMIN_CUBESTATUS_WEEK"));
			break;
		case 2:
			result = (fPlural ? PJUtility.GetLocalizedString("CUBEADMIN_CUBESTATUS_MONTHS") : PJUtility.GetLocalizedString("CUBEADMIN_CUBESTATUS_MONTH"));
			break;
		case 3:
			result = (fPlural ? PJUtility.GetLocalizedString("CUBEADMIN_CUBESTATUS_HOURS") : PJUtility.GetLocalizedString("CUBEADMIN_CUBESTATUS_HOUR"));
			break;
		}
		return result;
	}

	protected override string ProcessCallback(string arg)
	{
		PJServerCallBack pJServerCallBack = new CubeAnalysisAdminCallback();
		return pJServerCallBack.ProcessCallBack(arg);
	}
}
