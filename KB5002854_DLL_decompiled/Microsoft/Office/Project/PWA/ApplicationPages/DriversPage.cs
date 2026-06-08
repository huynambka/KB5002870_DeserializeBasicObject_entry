using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Security.Permissions;
using System.Text;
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
public class DriversPage : PJWebPage
{
	private const string DRIVER_DEPARTMENT_NAMES = "DRIVER_DEPARTMENT_NAMES";

	protected XmlGrid idGrid;

	protected DriverDataSet dsDrivers;

	protected Hashtable htDriversWithImpactValues = new Hashtable();

	protected HtmlInputHidden idError;

	protected HtmlInputHidden idDriverUID;

	protected HtmlInputHidden _Operation;

	protected string ListOfPrioritizations;

	public override Guid PageUID
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return PageGuid.Drivers;
		}
	}

	internal override ClientApi? JsApiType => ClientApi.Drivers;

	public override void PJWebPage_OnLoad(EventArgs e)
	{
		PageDescription = PJUtility.GetLocalizedString("PAGE_DESCRIPTION_DRIVERS");
		PJContext.Current.RibbonScriptManager.ClientIDs.Add("RibbonReady");
		InitRibbon(RibbonTab.Ribbon_Tabs_Drivers_Home, new RibbonTab[1] { RibbonTab.Ribbon_Tabs_Drivers_Home }, null);
		ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, PJUtility.PWALibraryPath("ps.portfoliomanagers.js"), false);
		AddClientIDReferences();
		base.PjContext.TryPSITag(1836376u, new StackFrame(0, fNeedFileInfo: true), delegate(PSI psi)
		{
			if (((Control)(object)this).Page.IsPostBack)
			{
				HandleExportExcelAndPrintGrid();
				if (_Operation.Value == "DeleteDriver")
				{
					DeleteDriver();
					_Operation.Value = string.Empty;
					if (string.IsNullOrEmpty(idError.Value))
					{
						base.PjContext.RedirectPWAPage("PortfolioStrategy/Drivers.aspx");
					}
				}
			}
			dsDrivers = psi.DriverWebService.ReadDriverList();
			List<Guid> list = new List<Guid>();
			Guid[] array = psi.PWAWebService.DriverGetDriverUidsWithProjectImpactValues();
			if (array != null)
			{
				foreach (Guid guid in array)
				{
					htDriversWithImpactValues.Add(guid, null);
				}
			}
			string text = psi.AdminWebService.ReadServerListSeparator() + " ";
			DataColumn column = new DataColumn("DRIVER_DEPARTMENT_NAMES", typeof(string));
			dsDrivers.Driver.Columns.Add(column);
			TimeSpan currentTimeZoneOffset = PJUtility.CurrentTimeZoneOffset;
			foreach (DriverDataSet.DriverRow item in dsDrivers.Driver)
			{
				if (!item.IsCREATED_DATENull())
				{
					item.CREATED_DATE = PJUtility.ConvertUtcToLocal(item.CREATED_DATE, currentTimeZoneOffset);
				}
				if (!item.IsMOD_DATENull())
				{
					item.MOD_DATE = PJUtility.ConvertUtcToLocal(item.MOD_DATE, currentTimeZoneOffset);
				}
				string filterExpression = PJUtility.FormatString("{0} = '{1}'", "DRIVER_UID", item.DRIVER_UID);
				string sort = PJUtility.FormatString("{0} ASC", "DEPARTMENT_NAME");
				DriverDataSet.DriverDepartmentsRow[] array2 = (DriverDataSet.DriverDepartmentsRow[])dsDrivers.DriverDepartments.Select(filterExpression, sort);
				if (array2.Length > 0)
				{
					StringBuilder stringBuilder = new StringBuilder();
					DriverDataSet.DriverDepartmentsRow[] array3 = array2;
					foreach (DriverDataSet.DriverDepartmentsRow driverDepartmentsRow in array3)
					{
						if (!driverDepartmentsRow.IsDEPARTMENT_NAMENull())
						{
							stringBuilder.Append(driverDepartmentsRow.DEPARTMENT_NAME);
							stringBuilder.Append(text);
						}
					}
					string text2 = stringBuilder.ToString();
					text2 = text2.TrimEnd(text.ToCharArray());
					item[column] = text2;
				}
				list.Add(item.DRIVER_UID);
			}
			dsDrivers.Driver.AcceptChanges();
		}, delegate(PSI psi, PSClientError errors)
		{
			if (errors.HasErrors)
			{
				PSErrorInfo[] allErrors = errors.GetAllErrors();
				for (int i = 0; i < allErrors.Length; i++)
				{
					HtmlInputHidden htmlInputHidden = idError;
					htmlInputHidden.Value = htmlInputHidden.Value + (int)allErrors[i].ErrId + ",";
				}
			}
		}, () => false);
		if (!((Control)(object)this).Page.IsPostBack)
		{
			idGrid.GridStructure = GetGridStruct();
		}
		idGrid.HeaderStyle.Height = new Unit(22);
		idGrid.PagerStyle.Mode = PagerMode.NumericPages;
		XmlGridBinding dataSource = new XmlGridBinding(dsDrivers.Driver, idGrid.GridStructure);
		idGrid.DataSource = dataSource;
		idGrid.ItemCreated += Grid_ItemCreated;
		idGrid.AllowSorting = true;
		idGrid.PageSize = 100;
		idGrid.DataBind();
		LogUserEngagement("Drivers");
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

	private string CreateXmlFilter()
	{
		Filter filter = new Filter();
		filter.FilterTableName = dsDrivers.Driver.TableName;
		filter.Fields.Add(new Filter.Field(dsDrivers.Driver.TableName, "DRIVER_UID"));
		filter.Fields.Add(new Filter.Field(dsDrivers.Driver.TableName, "DRIVER_NAME"));
		filter.Fields.Add(new Filter.Field(dsDrivers.Driver.TableName, "DRIVER_IS_ACTIVE"));
		filter.Fields.Add(new Filter.Field(dsDrivers.Driver.TableName, "CREATED_DATE"));
		filter.Fields.Add(new Filter.Field(dsDrivers.Driver.TableName, "MOD_DATE"));
		filter.Fields.Add(new Filter.Field(dsDrivers.Driver.TableName, "CREATED_BY_RES_UID"));
		filter.Fields.Add(new Filter.Field(dsDrivers.Driver.TableName, dsDrivers.Driver.CREATED_BY_RES_NAMEColumn.ColumnName));
		filter.Fields.Add(new Filter.Field(dsDrivers.Driver.TableName, "LAST_UPDATED_BY_RES_UID"));
		filter.Fields.Add(new Filter.Field(dsDrivers.Driver.TableName, dsDrivers.Driver.LAST_UPDATED_BY_RES_NAMEColumn.ColumnName));
		filter.Fields.Add(new Filter.Field(dsDrivers.DriverDepartments.TableName, "DRIVER_UID"));
		filter.Fields.Add(new Filter.Field(dsDrivers.DriverDepartments.TableName, "DEPARTMENT_UID"));
		filter.Fields.Add(new Filter.Field(dsDrivers.DriverDepartments.TableName, "DEPARTMENT_NAME"));
		return filter.GetXml();
	}

	protected void Grid_ItemCreated(object sender, DataGridItemEventArgs e)
	{
		if (e == null)
		{
			throw new ArgumentNullException("e");
		}
		if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
		{
			XmlGridRow xmlGridRow = (XmlGridRow)e.Item.DataItem;
			Guid guid = (Guid)xmlGridRow["DRIVER_UID"];
			if (htDriversWithImpactValues.ContainsKey(guid))
			{
				e.Item.Attributes.Add("DriverHasImpactRating", "1");
			}
		}
	}

	private void AddClientIDReferences()
	{
		AddClientIDReference(idError);
		AddClientIDReference(idDriverUID);
		AddClientIDReference(_Operation);
	}

	private XmlGridStructure GetGridStruct()
	{
		XmlGridStructure xmlGridStructure = new XmlGridStructure();
		XmlGridLinkColumn xmlGridLinkColumn = new XmlGridLinkColumn(dsDrivers.Driver.DRIVER_NAMEColumn.ColumnName, PJUtility.GetLocalizedString("OPTIMIZER_DRIVERS_DRIVER_NAME_COLUMN_TITLE"), dsDrivers.Driver.DRIVER_NAMEColumn.ColumnName, editable: false, base.PjContext);
		xmlGridLinkColumn.WrapText = true;
		XmlGridTextColumn xmlGridTextColumn = new XmlGridTextColumn(dsDrivers.Driver.Columns["DRIVER_DEPARTMENT_NAMES"].ColumnName, PJUtility.GetLocalizedString("OPTIMIZER_SHARED_DEPARTMENT_LABEL"), dsDrivers.Driver.Columns["DRIVER_DEPARTMENT_NAMES"].ColumnName, editable: false, base.PjContext);
		xmlGridTextColumn.WrapText = true;
		XmlGridTextColumn xmlGridTextColumn2 = new XmlGridTextColumn(dsDrivers.Driver.DRIVER_IS_ACTIVEColumn.ColumnName, PJUtility.GetLocalizedString("SHARED_STATUS_TEXT"), dsDrivers.Driver.DRIVER_IS_ACTIVEColumn.ColumnName, editable: false, base.PjContext);
		xmlGridTextColumn2.AddTranslation(true, PJUtility.GetLocalizedString("SHARED_ACTIVE_ITEM_TEXT"));
		xmlGridTextColumn2.AddTranslation(false, PJUtility.GetLocalizedString("SHARED_INACTIVE_ITEM_TEXT"));
		XmlGridDateColumn value = new XmlGridDateColumn(dsDrivers.Driver.CREATED_DATEColumn.ColumnName, PJUtility.GetLocalizedString("OPTIMIZER_SHARED_GRID_CREATED_DATE"), dsDrivers.Driver.CREATED_DATEColumn.ColumnName, editable: false, DateFormatType.ShortDate, base.PjContext);
		XmlGridTextColumn value2 = new XmlGridTextColumn(dsDrivers.Driver.CREATED_BY_RES_NAMEColumn.ColumnName, PJUtility.GetLocalizedString("OPTIMIZER_SHARED_GRID_CREATED_BY"), dsDrivers.Driver.CREATED_BY_RES_NAMEColumn.ColumnName, editable: false, base.PjContext);
		XmlGridDateColumn value3 = new XmlGridDateColumn(dsDrivers.Driver.MOD_DATEColumn.ColumnName, PJUtility.GetLocalizedString("OPTIMIZER_SHARED_GRID_LAST_UPDATED_DATE"), dsDrivers.Driver.MOD_DATEColumn.ColumnName, editable: false, DateFormatType.ShortDate, base.PjContext);
		XmlGridTextColumn value4 = new XmlGridTextColumn(dsDrivers.Driver.LAST_UPDATED_BY_RES_NAMEColumn.ColumnName, PJUtility.GetLocalizedString("OPTIMIZER_SHARED_GRID_LAST_UPDATED_BY"), dsDrivers.Driver.LAST_UPDATED_BY_RES_NAMEColumn.ColumnName, editable: false, base.PjContext);
		xmlGridStructure.KeyColumn = dsDrivers.Driver.DRIVER_UIDColumn.ColumnName;
		xmlGridStructure.Columns.Add(xmlGridLinkColumn);
		xmlGridStructure.Columns.Add(xmlGridTextColumn);
		xmlGridStructure.Columns.Add(xmlGridTextColumn2);
		xmlGridStructure.Columns.Add(value);
		xmlGridStructure.Columns.Add(value2);
		xmlGridStructure.Columns.Add(value3);
		xmlGridStructure.Columns.Add(value4);
		xmlGridLinkColumn.Url = "javascript:OpenDriver('{0}')";
		xmlGridLinkColumn.Tooltip = PJUtility.GetLocalizedString("OPTIMIZER_DRIVERS_LIST_TOOLTIP");
		xmlGridStructure.SelectionType = XmlGridSelection.RowOnly;
		xmlGridStructure.AddSortColumn("DRIVER_DEPARTMENT_NAMES", ListSortDirection.Ascending);
		xmlGridStructure.AddSortColumn(dsDrivers.Driver.DRIVER_NAMEColumn.ColumnName, ListSortDirection.Ascending);
		return xmlGridStructure;
	}

	public void DeleteDriver()
	{
		base.PjContext.TryPSITag(1836377u, new StackFrame(0, fNeedFileInfo: true), delegate(PSI psi)
		{
			Guid guid = new Guid(idDriverUID.Value);
			psi.DriverWebService.DeleteDrivers(new Guid[1] { guid });
		}, delegate(PSI psi, PSClientError errors)
		{
			if (errors.HasErrors)
			{
				PSErrorInfo[] allErrors = errors.GetAllErrors();
				List<int> list = new List<int>();
				List<string> list2 = new List<string>();
				for (int i = 0; i < allErrors.Length; i++)
				{
					if (!list.Contains((int)allErrors[i].ErrId))
					{
						list.Add((int)allErrors[i].ErrId);
						if (allErrors[i].ErrorAttributes.Length >= 3)
						{
							list2.Add(allErrors[i].ErrorAttributes[3]);
						}
						else
						{
							list2.Add(string.Empty);
						}
						HtmlInputHidden htmlInputHidden = idError;
						htmlInputHidden.Value = htmlInputHidden.Value + (int)allErrors[i].ErrId + ",";
					}
					else
					{
						int num = list.IndexOf((int)allErrors[i].ErrId);
						if (num >= 0)
						{
							List<string> list3;
							int index;
							(list3 = list2)[index = num] = list3[index] + "," + allErrors[i].ErrorAttributes[3];
						}
					}
				}
				int num2 = list.IndexOf(29401);
				if (num2 >= 0)
				{
					ListOfPrioritizations = list2[num2];
				}
				else
				{
					ListOfPrioritizations = string.Empty;
				}
			}
		}, () => false);
	}
}
