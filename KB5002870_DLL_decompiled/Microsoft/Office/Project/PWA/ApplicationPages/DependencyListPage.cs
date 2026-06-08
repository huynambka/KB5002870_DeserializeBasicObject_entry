using System;
using System.ComponentModel;
using System.Data;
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
public class DependencyListPage : PJWebPage
{
	protected string PAGE_TITLE_LBL;

	protected string _CLOSE_BUTTON_LBL;

	protected XmlGrid idGrid;

	protected HtmlInputHidden idError;

	protected HtmlInputHidden idOperation;

	protected HtmlInputHidden idDependencyUid;

	protected PageProperty PageProp;

	protected OptimizerDependencyDataSet dsDependencies;

	protected AnalysisDataSet dsAnalysis;

	protected string analysisName;

	public override Guid PageUID
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return PageGuid.AlternativesDependenciesList;
		}
	}

	public override void PJWebPage_OnLoad(EventArgs e)
	{
		PageDescription = PJUtility.GetLocalizedString("PAGE_DESCRIPTION_PROJECTDEPENDENCIES");
		PJContext.Current.RibbonScriptManager.ClientIDs.Add("RibbonReady");
		InitRibbon(RibbonTab.Ribbon_Tabs_ProjectDependencies_Home, new RibbonTab[1] { RibbonTab.Ribbon_Tabs_ProjectDependencies_Home }, null);
		ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, PJUtility.PWALibraryPath("ps.portfoliomanagers.js"), false);
		AddClientIDReferences();
		if (((Control)(object)this).Page.IsPostBack)
		{
			try
			{
				if (idOperation.Value == "DeleteDependency")
				{
					DeleteDependency();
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
		LoadData();
		InitControls();
		InitGrid();
		LogUserEngagement("ProjectDependencies");
	}

	private void LoadData()
	{
		dsDependencies = base.PjContext.PSI.PortfolioAnalysesWebService.ReadDependencyList();
	}

	private void AddClientIDReferences()
	{
		AddClientIDReference(idError);
		AddClientIDReference(idOperation);
		AddClientIDReference(idDependencyUid);
	}

	private void InitControls()
	{
		if (!((Control)(object)this).Page.IsPostBack)
		{
			PAGE_TITLE_LBL = PJUtility.GetLocalizedString("OPTIMIZER_ALTDEP_PAGE_TITLE");
			PageProp.Title = PAGE_TITLE_LBL;
		}
		_CLOSE_BUTTON_LBL = PJUtility.GetLocalizedString("SHARED_CLOSE_BTN_TEXT");
	}

	private void InitGrid()
	{
		if (!((Control)(object)this).Page.IsPostBack)
		{
			idGrid.GridStructure = GetGridStruct();
		}
		idGrid.HeaderStyle.Height = new Unit(22);
		idGrid.PagerStyle.Mode = PagerMode.NumericPages;
		idGrid.DataSource = SetupGridDataSource(dsDependencies);
		idGrid.AllowSorting = false;
		idGrid.PageSize = 100;
		idGrid.DataBind();
		idGrid.ItemCreated += Grid_ItemCreated;
	}

	public void DeleteDependency()
	{
		Guid guid = new Guid(idDependencyUid.Value);
		base.PjContext.PSI.PortfolioAnalysesWebService.DeleteDependencies(new Guid[1] { guid });
	}

	private void Grid_ItemCreated(object sender, DataGridItemEventArgs e)
	{
		if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
		{
			XmlGridRow xmlGridRow = (XmlGridRow)e.Item.DataItem;
			e.Item.Attributes.Add("dependencyType", xmlGridRow[dsDependencies.OptimizerDependencies.DEPENDENCY_TYPEColumn.ColumnName].ToString());
		}
	}

	private XmlGridStructure GetGridStruct()
	{
		XmlGridStructure xmlGridStructure = new XmlGridStructure();
		XmlGridLinkColumn xmlGridLinkColumn = new XmlGridLinkColumn(dsDependencies.OptimizerDependencies.DEPENDENCY_NAMEColumn.ColumnName, PJUtility.GetLocalizedString("OPTIMIZER_SHARED_NAME_LABEL"), dsDependencies.OptimizerDependencies.DEPENDENCY_NAMEColumn.ColumnName, editable: false, base.PjContext);
		xmlGridLinkColumn.WrapText = true;
		XmlGridTextColumn value = new XmlGridTextColumn("TYPE", PJUtility.GetLocalizedString("OPTIMIZER_ALTDEP_PAGE_DEPENDENCY_TYPE"), "TYPE", editable: false, base.PjContext);
		XmlGridTextColumn xmlGridTextColumn = new XmlGridTextColumn(dsDependencies.OptimizerDependencies.DEPENDENCY_DESCRIPTIONColumn.ColumnName, PJUtility.GetLocalizedString("OPTIMIZER_SHARED_DESCRIPTION_LABEL"), dsDependencies.OptimizerDependencies.DEPENDENCY_DESCRIPTIONColumn.ColumnName, editable: false, base.PjContext);
		xmlGridTextColumn.WrapText = true;
		XmlGridDateColumn value2 = new XmlGridDateColumn(dsDependencies.OptimizerDependencies.CREATED_DATEColumn.ColumnName, PJUtility.GetLocalizedString("OPTIMIZER_SHARED_GRID_CREATED_DATE"), dsDependencies.OptimizerDependencies.CREATED_DATEColumn.ColumnName, editable: false, DateFormatType.ShortDate, base.PjContext);
		XmlGridTextColumn value3 = new XmlGridTextColumn(dsDependencies.OptimizerDependencies.CREATED_BY_RES_NAMEColumn.ColumnName, PJUtility.GetLocalizedString("OPTIMIZER_SHARED_GRID_CREATED_BY"), dsDependencies.OptimizerDependencies.CREATED_BY_RES_NAMEColumn.ColumnName, editable: false, base.PjContext);
		XmlGridDateColumn value4 = new XmlGridDateColumn(dsDependencies.OptimizerDependencies.MOD_DATEColumn.ColumnName, PJUtility.GetLocalizedString("OPTIMIZER_SHARED_GRID_LAST_UPDATED_DATE"), dsDependencies.OptimizerDependencies.MOD_DATEColumn.ColumnName, editable: false, DateFormatType.ShortDate, base.PjContext);
		XmlGridTextColumn value5 = new XmlGridTextColumn(dsDependencies.OptimizerDependencies.LAST_UPDATED_BY_RES_NAMEColumn.ColumnName, PJUtility.GetLocalizedString("OPTIMIZER_SHARED_GRID_LAST_UPDATED_BY"), dsDependencies.OptimizerDependencies.LAST_UPDATED_BY_RES_NAMEColumn.ColumnName, editable: false, base.PjContext);
		xmlGridStructure.KeyColumn = dsDependencies.OptimizerDependencies.DEPENDENCY_UIDColumn.ColumnName;
		xmlGridStructure.Columns.Add(value);
		xmlGridStructure.Columns.Add(xmlGridLinkColumn);
		xmlGridStructure.Columns.Add(xmlGridTextColumn);
		xmlGridStructure.Columns.Add(value2);
		xmlGridStructure.Columns.Add(value3);
		xmlGridStructure.Columns.Add(value4);
		xmlGridStructure.Columns.Add(value5);
		xmlGridLinkColumn.Url = "javascript:EditDependency()";
		xmlGridStructure.SelectionType = XmlGridSelection.RowCell;
		xmlGridStructure.GroupDisplayColumn = "TYPE";
		xmlGridStructure.AddGroupColumn("TYPE", ListSortDirection.Ascending);
		xmlGridStructure.AddSortColumn(dsDependencies.OptimizerDependencies.DEPENDENCY_NAMEColumn.ColumnName, ListSortDirection.Ascending);
		return xmlGridStructure;
	}

	private XmlGridBinding SetupGridDataSource(OptimizerDependencyDataSet dsDependencies)
	{
		dsDependencies.OptimizerDependencies.Columns.Add(new DataColumn("TYPE", typeof(string)));
		OptimizerDependencyDataSet.OptimizerDependenciesDataTable optimizerDependenciesDataTable = new OptimizerDependencyDataSet.OptimizerDependenciesDataTable();
		optimizerDependenciesDataTable.Columns.Add(new DataColumn("TYPE", typeof(string)));
		foreach (OptimizerDependencyDataSet.OptimizerDependenciesRow row in dsDependencies.OptimizerDependencies.Rows)
		{
			switch ((int)row[dsDependencies.OptimizerDependencies.DEPENDENCY_TYPEColumn.ColumnName])
			{
			case 1:
				row["TYPE"] = PJUtility.GetLocalizedString("OPTIMIZER_ALTDEP_PAGE_BTN_ADD_INCLUSION");
				break;
			case 0:
				row["TYPE"] = PJUtility.GetLocalizedString("OPTIMIZER_ALTDEP_PAGE_BTN_ADD_EXCLUSION");
				break;
			case 2:
				row["TYPE"] = PJUtility.GetLocalizedString("OPTIMIZER_ALTDEP_PAGE_BTN_ADD_DEPENDENCY");
				break;
			case 7:
				row["TYPE"] = PJUtility.GetLocalizedString("OPTIMIZER_ALTDEP_PAGE_BTN_ADD_FS");
				break;
			}
			optimizerDependenciesDataTable.ImportRow(row);
		}
		return new XmlGridBinding(optimizerDependenciesDataTable, idGrid.GridStructure);
	}
}
