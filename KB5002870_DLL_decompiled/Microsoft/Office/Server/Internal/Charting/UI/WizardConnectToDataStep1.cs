using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Internal.Charting.Data;
using Microsoft.Office.Server.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Internal.Charting.UI;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class WizardConnectToDataStep1 : WizardStepControl
{
	protected RadioButton rbtDataSourceWebPart;

	protected RadioButton rbtDataSourceWebList;

	protected RadioButton rbtDataSourceBdc;

	protected RadioButton rbtDataSourceExcelServices;

	protected TableRow trDataSourceBdcHr;

	protected TableRow trDataSourceBdc;

	protected TableRow trDataSourceExcelServicesHr;

	protected TableRow trDataSourceExcelServices;

	private WizardConnectToDataPage WizardPage => (WizardConnectToDataPage)(object)Page;

	public event EventHandler ChartAlreadyHasChartBindingInfo;

	protected virtual void OnChartAlreadyHasChartBindingInfo(EventArgs e)
	{
		if (this.ChartAlreadyHasChartBindingInfo != null)
		{
			this.ChartAlreadyHasChartBindingInfo(this, e);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		trDataSourceBdcHr.Visible = true;
		trDataSourceBdc.Visible = true;
		trDataSourceExcelServicesHr.Visible = true;
		trDataSourceExcelServices.Visible = true;
	}

	public override void LoadFromModel()
	{
		if (!base.IsPostBack)
		{
			switch (WizardPage.ChartWebPart.DataBindings.Count)
			{
			case 1:
				WizardPage.ChartDataBinding = (ChartDataBinding)WizardPage.ChartWebPart.DataBindings[0];
				OnChartAlreadyHasChartBindingInfo(null);
				return;
			}
		}
		string text = base.Request["dumpcsk"];
		if (!string.IsNullOrEmpty(text))
		{
			ChartWebPartDataStorage.UpdateData(text, ChartDataBindingHelper.GetCurrentUserCredentials(), null);
		}
		WizardPage.ChartWebPart.DataBindings.Clear();
	}

	public override void SaveToModel()
	{
		WizardPage.ChartDataBinding = new ChartDataBinding();
		if (rbtDataSourceWebPart.Checked)
		{
			WizardPage.ChartDataBinding.DataSource = new DataSourceWebPartTable();
		}
		if (rbtDataSourceWebList.Checked)
		{
			WizardPage.ChartDataBinding.DataSource = new DataSourceWebList();
		}
		if (rbtDataSourceBdc.Checked)
		{
			WizardPage.ChartDataBinding.DataSource = new DataSourceBdc();
		}
		if (rbtDataSourceExcelServices.Checked)
		{
			WizardPage.ChartDataBinding.DataSource = new DataSourceExcelService();
		}
		WizardPage.SaveInCurrentWorkingSet(WizardPage.ProcessKey + "ChartDataBinding", WizardPage.ChartDataBinding);
	}
}
