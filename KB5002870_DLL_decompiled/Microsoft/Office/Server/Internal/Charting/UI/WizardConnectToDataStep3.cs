using System;
using System.Collections;
using System.Data;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.BusinessData.Runtime;
using Microsoft.Office.Server.Internal.Charting.Data;
using Microsoft.Office.Server.Internal.Charting.UI.Resources;
using Microsoft.Office.Server.Internal.Charting.UI.WebControls;
using Microsoft.Office.Server.Internal.Charting.Utilities;
using Microsoft.Office.Server.WebControls;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.Office.Server.Internal.Charting.UI;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class WizardConnectToDataStep3 : WizardStepControl
{
	protected PlaceHolder pnlWebPart;

	protected DropDownList ddlWebPartInterfaces;

	protected DataGrid dbgWebPartDataPreview;

	protected CustomValidator valcustDataSourceWebPart;

	protected PlaceHolder pnlWebList;

	protected CustomValidator valcustDataSourceWebList;

	protected DataParameters ctlWebListParameters;

	protected Button btnWebListRun;

	protected DataGrid dbgWebListDataPreview;

	protected Literal litWebListRecordCount;

	protected PlaceHolder pnlBdc;

	protected DataParameters ctlBdcParameters;

	protected Button btnBdcRun;

	protected DataGrid dbgBdcDataPreview;

	protected Literal litBdcRecordCount;

	protected PlaceHolder pnlExcelServices;

	protected DataParameters ctlExcelServicesParameters;

	protected Button btnExcelServicesRun;

	protected DataGrid dbgExcelServicesDataPreview;

	protected Literal litExcelServicesRecordCount;

	private WizardConnectToDataPage WizardPage => (WizardConnectToDataPage)(object)Page;

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		btnWebListRun.Click += btnWebListRun_Click;
		btnBdcRun.Click += btnBdcRun_Click;
		btnExcelServicesRun.Click += btnExcelServicesRun_Click;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
	}

	private void btnWebListRun_Click(object sender, EventArgs e)
	{
		DataSourceWebList dataSourceWebList = (DataSourceWebList)WizardPage.ChartDataBinding.DataSource;
		ctlWebListParameters.SaveUI(dataSourceWebList.Parameters);
		BindWebListDataPreview(dataSourceWebList);
	}

	private void btnBdcRun_Click(object sender, EventArgs e)
	{
		DataSourceBdc dataSourceBdc = (DataSourceBdc)WizardPage.ChartDataBinding.DataSource;
		ctlBdcParameters.SaveUI(dataSourceBdc.Parameters);
		BindBdcDataPreview(dataSourceBdc);
	}

	private void btnExcelServicesRun_Click(object sender, EventArgs e)
	{
		DataSourceExcelService dataSourceExcelService = (DataSourceExcelService)WizardPage.ChartDataBinding.DataSource;
		ctlExcelServicesParameters.SaveUI(dataSourceExcelService.Parameters);
		BindExcelServicesDataPreview(dataSourceExcelService);
	}

	public override void LoadFromModel()
	{
		pnlWebPart.Visible = false;
		pnlWebList.Visible = false;
		pnlBdc.Visible = false;
		pnlExcelServices.Visible = false;
		if (WizardPage.ChartDataBinding.DataSource is DataSourceWebPartTable)
		{
			pnlWebPart.Visible = true;
			BindWebPartInterfaces();
		}
		if (WizardPage.ChartDataBinding.DataSource is DataSourceWebList)
		{
			DataSourceWebList dataSourceWebList = (DataSourceWebList)WizardPage.ChartDataBinding.DataSource;
			pnlWebList.Visible = true;
			ctlWebListParameters.LoadUI(dataSourceWebList.Parameters);
			BindWebListDataPreview(dataSourceWebList);
		}
		if (WizardPage.ChartDataBinding.DataSource is DataSourceBdc)
		{
			DataSourceBdc dataSourceBdc = (DataSourceBdc)WizardPage.ChartDataBinding.DataSource;
			pnlBdc.Visible = true;
			ctlBdcParameters.LoadUI(dataSourceBdc.Parameters);
			BindBdcDataPreview(dataSourceBdc);
		}
		if (WizardPage.ChartDataBinding.DataSource is DataSourceExcelService)
		{
			DataSourceExcelService dataSourceExcelService = (DataSourceExcelService)WizardPage.ChartDataBinding.DataSource;
			pnlExcelServices.Visible = true;
			ctlExcelServicesParameters.LoadUI(dataSourceExcelService.Parameters);
			BindExcelServicesDataPreview(dataSourceExcelService);
		}
	}

	public override void SaveToModel()
	{
		//IL_0290: Unknown result type (might be due to invalid IL or missing references)
		//IL_0297: Expected O, but got Unknown
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Expected O, but got Unknown
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Expected O, but got Unknown
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Expected O, but got Unknown
		if (WizardPage.ChartDataBinding.DataSource is DataSourceWebPartTable)
		{
			DataSourceWebPartTable dataSourceWebPartTable = (DataSourceWebPartTable)WizardPage.ChartDataBinding.DataSource;
			SPLimitedWebPartManager webPartManager = WizardStepControl.GetWebPartManager(WizardPage.ChartWebPartUrl);
			WebPart webPart = webPartManager.WebParts[dataSourceWebPartTable.DataProviderId];
			WebPart webPart2 = webPartManager.WebParts[WizardPage.ChartWebPart.ID];
			SPWebPartConnection val = null;
			foreach (SPWebPartConnection item in (CollectionBase)(object)webPartManager.SPWebPartConnections)
			{
				SPWebPartConnection val2 = item;
				if (val2.ConsumerID == webPart2.ID && val2.ProviderID == webPart.ID)
				{
					val = val2;
					dataSourceWebPartTable.DataProviderPageUrl = WizardPage.ChartWebPartUrl;
					dataSourceWebPartTable.DataProviderId = webPart.ID;
				}
			}
			if (val == null)
			{
				ArrayList arrayList = new ArrayList();
				foreach (SPWebPartConnection item2 in (CollectionBase)(object)webPartManager.SPWebPartConnections)
				{
					SPWebPartConnection val3 = item2;
					if (val3.ConsumerID == webPart2.ID)
					{
						arrayList.Add(val3);
					}
				}
				foreach (SPWebPartConnection item3 in arrayList)
				{
					SPWebPartConnection val4 = item3;
					webPartManager.SPWebPartConnections.Remove(val4);
				}
				if (arrayList.Count > 0)
				{
					WizardPage.SaveInCurrentWorkingSet(WizardPage.ProcessKey + "WPActionResult", null);
				}
				try
				{
					ProviderConnectionPoint providerConnectionPoint = webPartManager.GetProviderConnectionPoints(webPart)[ddlWebPartInterfaces.SelectedValue];
					if (!providerConnectionPoint.GetEnabled(webPart))
					{
						throw new InvalidOperationException(Global.CanNotConnectToWebpartProviderDisabledExceptionMessage);
					}
					ConsumerConnectionPoint consumerConnectionPoint = null;
					if (providerConnectionPoint.InterfaceType == typeof(IWebPartTable))
					{
						consumerConnectionPoint = webPartManager.GetConsumerConnectionPoints(webPart2)["TableConsumer"];
					}
					webPartManager.SPConnectWebParts(webPart, providerConnectionPoint, webPart2, consumerConnectionPoint);
					webPartManager.SaveChanges(webPart);
					dataSourceWebPartTable.DataProviderPageUrl = WizardPage.ChartWebPartUrl;
					dataSourceWebPartTable.DataProviderId = webPart.ID;
				}
				catch (Exception ex)
				{
					valcustDataSourceWebPart.ErrorMessage = ex.Message;
					valcustDataSourceWebPart.IsValid = false;
				}
			}
			SPSite val5 = new SPSite(WizardPage.ChartWebPartUrl);
			SPWeb val6 = val5.OpenWeb();
			SPLimitedWebPartManager limitedWebPartManager = val6.GetLimitedWebPartManager(WizardPage.ChartWebPartUrl, PersonalizationScope.Shared);
			ChartWebPart chartWebPart = (ChartWebPart)limitedWebPartManager.WebParts[WizardPage.ChartWebPart.ID];
			chartWebPart.Chart = WizardPage.ChartWebPart.Chart;
			chartWebPart.DataBindings.Clear();
			chartWebPart.DataBindings.Add(WizardPage.ChartDataBinding);
			chartWebPart.ListUrl = "";
			chartWebPart.UpdateListUrlProperty(chartWebPart.DataBindings);
			chartWebPart.WorkBookUrl = "";
			chartWebPart.UpdateWorkBookUrlProperty(chartWebPart.DataBindings);
			limitedWebPartManager.SaveChanges((WebPart)chartWebPart);
		}
		if (WizardPage.ChartDataBinding.DataSource is DataSourceWebList)
		{
			DataSourceWebList dataSourceWebList = (DataSourceWebList)WizardPage.ChartDataBinding.DataSource;
			ctlWebListParameters.SaveUI(dataSourceWebList.Parameters);
		}
		if (WizardPage.ChartDataBinding.DataSource is DataSourceBdc)
		{
			DataSourceBdc dataSourceBdc = (DataSourceBdc)WizardPage.ChartDataBinding.DataSource;
			ctlBdcParameters.SaveUI(dataSourceBdc.Parameters);
		}
		if (WizardPage.ChartDataBinding.DataSource is DataSourceExcelService)
		{
			DataSourceExcelService dataSourceExcelService = (DataSourceExcelService)WizardPage.ChartDataBinding.DataSource;
			ctlExcelServicesParameters.SaveUI(dataSourceExcelService.Parameters);
		}
	}

	private void BindWebPartInterfaces()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected O, but got Unknown
		ddlWebPartInterfaces.Items.Clear();
		SPSite val = new SPSite(WizardPage.ChartWebPartUrl);
		try
		{
			SPWeb val2 = val.OpenWeb();
			try
			{
				SPLimitedWebPartManager limitedWebPartManager = val2.GetLimitedWebPartManager(WizardPage.ChartWebPartUrl, PersonalizationScope.Shared);
				try
				{
					DataSourceWebPartTable dataSourceWebPartTable = (DataSourceWebPartTable)WizardPage.ChartDataBinding.DataSource;
					WebPart webPart = limitedWebPartManager.WebParts[dataSourceWebPartTable.DataProviderId];
					foreach (ProviderConnectionPoint providerConnectionPoint in limitedWebPartManager.GetProviderConnectionPoints(webPart))
					{
						if (providerConnectionPoint.InterfaceType == typeof(IWebPartTable) && providerConnectionPoint.GetEnabled(webPart))
						{
							ddlWebPartInterfaces.Items.Add(new ListItem(providerConnectionPoint.DisplayName, providerConnectionPoint.ID));
						}
					}
				}
				finally
				{
					((IDisposable)limitedWebPartManager)?.Dispose();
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

	private void BindWebListDataPreview(DataSourceWebList ds)
	{
		try
		{
			DataView dataView = (DataView)ds.Data;
			int count = dataView.Table.Rows.Count;
			while (dataView.Table.Rows.Count > 100)
			{
				dataView.Table.Rows.RemoveAt(100);
			}
			foreach (DataColumn column in dataView.Table.Columns)
			{
				string displayNameFromInternalName = ChartDataBindingHelper.GetDisplayNameFromInternalName(ds.ColumnMapping, column.ColumnName);
				column.ColumnName = displayNameFromInternalName;
			}
			dbgWebListDataPreview.DataSource = dataView;
			dbgWebListDataPreview.DataBind();
			litWebListRecordCount.Text = SPHttpUtility.NoEncode(string.Format(CultureInfo.InvariantCulture, ResourceHelper.GetMossChartGlobalResource("wizardConnectToDataStep3_ascx_litWebListRecordCount_Format"), new object[2] { dataView.Count, count }));
		}
		catch (Exception ex)
		{
			valcustDataSourceWebList.ErrorMessage = ex.Message;
			valcustDataSourceWebList.IsValid = false;
		}
	}

	private static DataTable ModifyOLAPTable(DataTable table)
	{
		DataTable dataTable = new DataTable();
		dataTable.Locale = SPContext.Current.Web.Locale;
		foreach (DataColumn column in table.Columns)
		{
			if (column.DataType != typeof(object))
			{
				dataTable.Columns.Add(new DataColumn(column.ColumnName, column.DataType));
			}
			else
			{
				dataTable.Columns.Add(new DataColumn(column.ColumnName, typeof(string)));
			}
		}
		foreach (DataRow row in table.Rows)
		{
			dataTable.ImportRow(row);
		}
		return dataTable;
	}

	private void BindBdcDataPreview(DataSourceBdc ds)
	{
		try
		{
			DataView dataView = (DataView)ds.Data;
			int count = dataView.Table.Rows.Count;
			while (dataView.Table.Rows.Count > 100)
			{
				dataView.Table.Rows.RemoveAt(100);
			}
			dbgBdcDataPreview.DataSource = dataView;
			dbgBdcDataPreview.DataBind();
			litBdcRecordCount.Text = SPHttpUtility.NoEncode(string.Format(CultureInfo.CurrentCulture, ResourceHelper.GetMossChartGlobalResource("wizardConnectToDataStep3_ascx_litBdcRecordCount_Format"), new object[2] { dataView.Count, count }));
		}
		catch (AuthenticationException)
		{
		}
	}

	private void BindExcelServicesDataPreview(DataSourceExcelService ds)
	{
		DataView dataView = (DataView)ds.Data;
		int count = dataView.Table.Rows.Count;
		while (dataView.Table.Rows.Count > 100)
		{
			dataView.Table.Rows.RemoveAt(100);
		}
		dbgExcelServicesDataPreview.DataSource = dataView;
		dbgExcelServicesDataPreview.DataBind();
		litExcelServicesRecordCount.Text = SPHttpUtility.NoEncode(string.Format(CultureInfo.CurrentCulture, ResourceHelper.GetMossChartGlobalResource("wizardConnectToDataStep3_ascx_litExcelServicesRecordCount_Format"), new object[2] { dataView.Count, count }));
	}

	public void ColumnGridOnItemDataBound(object sender, DataGridItemEventArgs e)
	{
		if (sender == null)
		{
			throw new ArgumentNullException("sender");
		}
		if (e == null)
		{
			throw new ArgumentNullException("e");
		}
		for (int i = 0; i < e.Item.Cells.Count; i = checked(i + 1))
		{
			if (string.Compare(e.Item.Cells[i].Text, "&nbsp;", StringComparison.OrdinalIgnoreCase) != 0)
			{
				e.Item.Cells[i].Text = SPHttpUtility.HtmlEncode(e.Item.Cells[i].Text);
			}
		}
	}
}
