using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web.Services.Protocols;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.Office.Project.PWA.GridStructs;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public class DriverPrioritizationListPage : PJWebPage
{
	internal const string SELECTED = "SELECTED";

	protected string PAGE_TITLE_LBL;

	protected XmlGrid idGrid;

	protected HtmlInputHidden idError;

	protected HtmlInputHidden _Operation;

	protected HtmlInputHidden idPrioritizationUid;

	protected PageProperty PageProp;

	protected DriverPrioritizationDataSet dsPrioritization;

	protected Guid prioritizationUid = Guid.Empty;

	public override Guid PageUID
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return PageGuid.DriverPrioritizationList;
		}
	}

	internal override ClientApi? JsApiType => ClientApi.Prioritizations;

	public override void PJWebPage_OnLoad(EventArgs e)
	{
		PageDescription = PJUtility.GetLocalizedString("PAGE_DESCRIPTION_PRIORITIZATIONS");
		PJContext.Current.RibbonScriptManager.ClientIDs.Add("RibbonReady");
		InitRibbon();
		AddClientIDReferences();
		if (((Control)(object)this).Page.IsPostBack)
		{
			HandleExportExcelAndPrintGrid();
			try
			{
				if (_Operation.Value == "DeletePrioritization")
				{
					DeletePrioritization();
					_Operation.Value = string.Empty;
					if (string.IsNullOrEmpty(idError.Value))
					{
						base.PjContext.RedirectPWAPage("PortfolioStrategy/Prioritizations.aspx");
					}
				}
			}
			catch (SoapException e2)
			{
				PSClientError pSClientError = new PSClientError(e2);
				if (pSClientError.HasErrors)
				{
					PSErrorInfo[] allErrors = pSClientError.GetAllErrors();
					for (int i = 0; i < allErrors.Length; i++)
					{
						HtmlInputHidden htmlInputHidden = idError;
						htmlInputHidden.Value = htmlInputHidden.Value + (int)allErrors[i].ErrId + ",";
					}
				}
			}
		}
		dsPrioritization = base.PjContext.PSI.DriverWebService.ReadPrioritizationList();
		TimeSpan currentTimeZoneOffset = PJUtility.CurrentTimeZoneOffset;
		foreach (DriverPrioritizationDataSet.PrioritizationRow item in dsPrioritization.Prioritization)
		{
			if (!item.IsCREATED_DATENull())
			{
				item.CREATED_DATE = PJUtility.ConvertUtcToLocal(item.CREATED_DATE, currentTimeZoneOffset);
			}
			if (!item.IsMOD_DATENull())
			{
				item.MOD_DATE = PJUtility.ConvertUtcToLocal(item.MOD_DATE, currentTimeZoneOffset);
			}
		}
		if (!((Control)(object)this).Page.IsPostBack)
		{
			PAGE_TITLE_LBL = PJUtility.GetLocalizedString("OPTIMIZER_DRIVER_PRIORIT_PAGE_TITLE");
			PageProp.Title = PAGE_TITLE_LBL;
		}
		InitGrid();
		LogUserEngagement("Prioritizations");
	}

	private void InitRibbon()
	{
		InitRibbon(RibbonTab.Ribbon_Tabs_Prioritizations_Home, new RibbonTab[1] { RibbonTab.Ribbon_Tabs_Prioritizations_Home }, null);
		ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, PJUtility.PWALibraryPath("ps.portfoliomanagers.js"), false);
	}

	private void AddClientIDReferences()
	{
		AddClientIDReference(idError);
		AddClientIDReference(_Operation);
		AddClientIDReference(idPrioritizationUid);
	}

	private void InitGrid()
	{
		if (!((Control)(object)this).Page.IsPostBack)
		{
			idGrid.GridStructure = GetGridStruct();
		}
		idGrid.HeaderStyle.Height = new Unit(22);
		idGrid.PagerStyle.Mode = PagerMode.NumericPages;
		idGrid.DataSource = SetupGridDataSource();
		idGrid.AllowSorting = true;
		idGrid.PageSize = 100;
		idGrid.DataBind();
		idGrid.ItemCreated += Grid_ItemCreated;
		idGrid.ItemDataBound += Grid_ItemDataBound;
	}

	private static bool IsPrioritizationLocked(Guid prioritizationUid)
	{
		return false;
	}

	public void DeletePrioritization()
	{
		Guid guid = new Guid(idPrioritizationUid.Value);
		base.PjContext.PSI.DriverWebService.DeletePrioritizations(new Guid[1] { guid });
	}

	private void Grid_ItemCreated(object sender, DataGridItemEventArgs e)
	{
		if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
		{
			XmlGridRow xmlGridRow = (XmlGridRow)e.Item.DataItem;
			e.Item.Attributes.Add("locked", IsPrioritizationLocked((Guid)xmlGridRow[dsPrioritization.Prioritization.PRIORITIZATION_UIDColumn.ColumnName]).ToString());
		}
	}

	private void Grid_ItemDataBound(object sender, DataGridItemEventArgs e)
	{
		if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
		{
			XmlGridRow xmlGridRow = (XmlGridRow)e.Item.DataItem;
			e.Item.Cells[2].ToolTip = xmlGridRow[dsPrioritization.Prioritization.PRIORITIZATION_DESCRIPTIONColumn.ColumnName].ToString();
		}
	}

	private void HandleExportExcelAndPrintGrid()
	{
		if (((Control)(object)this).Page.IsPostBack)
		{
			if (_Operation.Value == "Print")
			{
				idGrid.GridRendering = new PrintGrid(((Page)(object)this).Title, base.PjContext);
			}
			else if (_Operation.Value == "ExportExcel")
			{
				idGrid.GridRendering = new ExportExcel(((Page)(object)this).Title);
			}
		}
	}

	private XmlGridStructure GetGridStruct()
	{
		XmlGridStructure xmlGridStructure = new XmlGridStructure();
		XmlGridCheckboxColumn xmlGridCheckboxColumn = new XmlGridCheckboxColumn("SELECTED", "", "SELECTED", editable: true, base.PjContext);
		xmlGridCheckboxColumn.ItemStyle.HorizontalAlign = HorizontalAlign.Center;
		XmlGridLinkColumn xmlGridLinkColumn = new XmlGridLinkColumn(dsPrioritization.Prioritization.PRIORITIZATION_NAMEColumn.ColumnName, PJUtility.GetLocalizedString("OPTIMIZER_SHARED_NAME_LABEL"), dsPrioritization.Prioritization.PRIORITIZATION_NAMEColumn.ColumnName, editable: false, base.PjContext);
		xmlGridLinkColumn.WrapText = true;
		XmlGridTextColumn xmlGridTextColumn = new XmlGridTextColumn(dsPrioritization.Prioritization.DEPARTMENT_NAMEColumn.ColumnName, PJUtility.GetLocalizedString("OPTIMIZER_SHARED_DEPARTMENT_LABEL"), dsPrioritization.Prioritization.DEPARTMENT_NAMEColumn.ColumnName, editable: false, base.PjContext);
		xmlGridTextColumn.WrapText = true;
		XmlGridTextColumn xmlGridTextColumn2 = new XmlGridTextColumn(dsPrioritization.Prioritization.PRIORITIZATION_IS_MANUALColumn.ColumnName, PJUtility.GetLocalizedString("OPTIMIZER_SHARED_DRIVER_TYPE"), dsPrioritization.Prioritization.PRIORITIZATION_IS_MANUALColumn.ColumnName, editable: false, base.PjContext);
		xmlGridTextColumn2.AddTranslation(true, PJUtility.GetLocalizedString("OPTIMIZER_DRIVER_PRIORIT_MANUAL_TYPE"));
		xmlGridTextColumn2.AddTranslation(false, PJUtility.GetLocalizedString("OPTIMIZER_DRIVER_PRIORIT_CALCULATED_TYPE"));
		XmlGridTextColumn xmlGridTextColumn3 = new XmlGridTextColumn(dsPrioritization.Prioritization.PRIORITIZATION_IS_COMPLETEColumn.ColumnName, PJUtility.GetLocalizedString("OPTIMIZER_SHARED_COMPLETE_TEXT"), dsPrioritization.Prioritization.PRIORITIZATION_IS_COMPLETEColumn.ColumnName, editable: false, base.PjContext);
		xmlGridTextColumn3.AddTranslation(true, PJUtility.GetLocalizedString("SHARED_YES"));
		xmlGridTextColumn3.AddTranslation(false, PJUtility.GetLocalizedString("SHARED_NO"));
		XmlGridDateColumn value = new XmlGridDateColumn(dsPrioritization.Prioritization.CREATED_DATEColumn.ColumnName, PJUtility.GetLocalizedString("OPTIMIZER_SHARED_GRID_CREATED_DATE"), dsPrioritization.Prioritization.CREATED_DATEColumn.ColumnName, editable: false, DateFormatType.ShortDate, base.PjContext);
		XmlGridTextColumn value2 = new XmlGridTextColumn(dsPrioritization.Prioritization.CREATED_BY_RES_NAMEColumn.ColumnName, PJUtility.GetLocalizedString("OPTIMIZER_SHARED_GRID_CREATED_BY"), dsPrioritization.Prioritization.CREATED_BY_RES_NAMEColumn.ColumnName, editable: false, base.PjContext);
		XmlGridDateColumn value3 = new XmlGridDateColumn(dsPrioritization.Prioritization.MOD_DATEColumn.ColumnName, PJUtility.GetLocalizedString("OPTIMIZER_SHARED_GRID_LAST_UPDATED_DATE"), dsPrioritization.Prioritization.MOD_DATEColumn.ColumnName, editable: false, DateFormatType.ShortDate, base.PjContext);
		XmlGridTextColumn value4 = new XmlGridTextColumn(dsPrioritization.Prioritization.LAST_UPDATED_BY_RES_NAMEColumn.ColumnName, PJUtility.GetLocalizedString("OPTIMIZER_SHARED_GRID_LAST_UPDATED_BY"), dsPrioritization.Prioritization.LAST_UPDATED_BY_RES_NAMEColumn.ColumnName, editable: false, base.PjContext);
		xmlGridStructure.KeyColumn = dsPrioritization.Prioritization.PRIORITIZATION_UIDColumn.ColumnName;
		xmlGridStructure.Columns.Add(xmlGridLinkColumn);
		xmlGridStructure.Columns.Add(xmlGridTextColumn);
		xmlGridStructure.Columns.Add(xmlGridTextColumn2);
		xmlGridStructure.Columns.Add(xmlGridTextColumn3);
		xmlGridStructure.Columns.Add(value);
		xmlGridStructure.Columns.Add(value2);
		xmlGridStructure.Columns.Add(value3);
		xmlGridStructure.Columns.Add(value4);
		xmlGridLinkColumn.Url = "javascript:EditPrioritization()";
		xmlGridLinkColumn.Tooltip = PJUtility.GetLocalizedString("OPTIMIZER_DRIVER_PRIORIT_LIST_TOOLTIP");
		xmlGridLinkColumn.OnAfterInitCell += PrioritizationName_OnAfterInitCell;
		xmlGridStructure.SelectionType = XmlGridSelection.RowCell;
		xmlGridStructure.AllowMultiSelect = false;
		xmlGridStructure.ChangelistProps.Add("isComplete", "PRIORITIZATION_IS_COMPLETE");
		xmlGridStructure.AddSortColumn(dsPrioritization.Prioritization.DEPARTMENT_NAMEColumn.ColumnName, ListSortDirection.Ascending);
		xmlGridStructure.AddSortColumn(dsPrioritization.Prioritization.PRIORITIZATION_NAMEColumn.ColumnName, ListSortDirection.Ascending);
		return xmlGridStructure;
	}

	protected static void PrioritizationName_OnAfterInitCell(XmlGridColumn sender, XmlGridColumnEventArgs args)
	{
		if (args == null)
		{
			throw new ArgumentNullException("args");
		}
		if (args.Row.IsGroupHeader || args.Row["PRIORITIZATION_DESCRIPTION"] == DBNull.Value)
		{
			return;
		}
		try
		{
			string text = (string)args.Row["PRIORITIZATION_DESCRIPTION"];
			if (!string.IsNullOrEmpty(text) && args.Cell.Controls[0] is HtmlAnchor htmlAnchor)
			{
				htmlAnchor.Title = text + "\n\n" + htmlAnchor.Title;
			}
		}
		catch (InvalidCastException)
		{
		}
	}

	private XmlGridBinding SetupGridDataSource()
	{
		return new XmlGridBinding(dsPrioritization.Prioritization, idGrid.GridStructure);
	}
}
