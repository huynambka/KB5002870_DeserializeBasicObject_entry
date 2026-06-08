using System;
using System.Data;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.DataVisualization.Charting;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Internal.Charting.Utilities;
using Microsoft.Office.Server.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Internal.Charting.UI.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class BindingValue : UserControl, IHasLocalResources
{
	protected DropDownList ddlValueField;

	protected internal Button btnMore;

	protected internal Button btnNew;

	protected internal Button btnDelete;

	protected DropDownList ddlExistingSeries;

	protected TextBox txtNewSeriesName;

	protected CustomValidator valcustNewSeriesName;

	protected DropDownList ddlNewSeriesChartArea;

	protected CustomValidator valcustNewSeriesChartType;

	protected DropDownList ddlNewSeriesChartType;

	public event EventHandler NewBindingValue;

	public event EventHandler DeleteBindingValue;

	protected virtual void OnNewBindingValue(EventArgs e)
	{
		if (this.NewBindingValue != null)
		{
			this.NewBindingValue(this, e);
		}
	}

	protected virtual void OnDeleteBindingValue(EventArgs e)
	{
		if (this.DeleteBindingValue != null)
		{
			this.DeleteBindingValue(this, e);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		btnNew.Click += btnNew_Click;
		btnDelete.Click += btnDelete_Click;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void LoadViewState(object savedState)
	{
		base.LoadViewState(savedState);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override object SaveViewState()
	{
		return base.SaveViewState();
	}

	public void BindLists(System.Web.UI.DataVisualization.Charting.Chart chart, DataTable table)
	{
		Verify.ArgumentNotNull(chart, "chart", 0u, ULSCat.msoulscat_mosschart);
		Verify.ArgumentNotNull(table, "table", 0u, ULSCat.msoulscat_mosschart);
		ddlValueField.Items.Clear();
		ddlExistingSeries.Items.Clear();
		ddlNewSeriesChartArea.Items.Clear();
		ddlNewSeriesChartType.Items.Clear();
		foreach (DataColumn column in table.Columns)
		{
			ddlValueField.Items.Add(column.ColumnName);
		}
		foreach (Series item in chart.Series)
		{
			ddlExistingSeries.Items.Add(item.Name);
		}
		ddlExistingSeries.Items.Add(new ListItem("Create new series...", "_createNewSeries_"));
		foreach (ChartArea chartArea in chart.ChartAreas)
		{
			ddlNewSeriesChartArea.Items.Add(chartArea.Name);
		}
		ResourceHelper.BindListControlToEnumUsingGlobalResources(typeof(SeriesChartType), ddlNewSeriesChartType, "seriesType");
	}

	public void LoadUI(System.Web.UI.DataVisualization.Charting.Chart chart, SeriesDataBinding seriesBinding)
	{
		ddlValueField.SelectedValue = seriesBinding.YFields;
		ddlExistingSeries.SelectedValue = seriesBinding.SeriesName;
		if (chart.Series.Count > 0)
		{
			ddlNewSeriesChartType.SelectedValue = (seriesBinding.SeriesType.HasValue ? seriesBinding.SeriesType.ToString() : chart.Series[0].ChartType.ToString());
			ddlNewSeriesChartArea.SelectedValue = ((seriesBinding.ChartAreaName != null) ? seriesBinding.ChartAreaName : chart.Series[0].ChartArea);
		}
	}

	public void SaveUI(System.Web.UI.DataVisualization.Charting.Chart chart, SeriesDataBinding seriesBinding)
	{
		Verify.ArgumentNotNull(chart, "chart", 0u, ULSCat.msoulscat_mosschart);
		Verify.ArgumentNotNull(seriesBinding, "seriesBinding", 0u, ULSCat.msoulscat_mosschart);
		seriesBinding.YFields = ddlValueField.SelectedValue;
		if (ddlExistingSeries.SelectedValue != "_createNewSeries_")
		{
			seriesBinding.SeriesName = ddlExistingSeries.SelectedValue;
			return;
		}
		string text = txtNewSeriesName.Text;
		if (text.Trim().Length == 0)
		{
			valcustNewSeriesName.IsValid = false;
			return;
		}
		Series series = ((ddlExistingSeries.Items.FindByText(text) != null) ? chart.Series[text] : chart.Series.Add(text));
		series.ChartArea = ddlNewSeriesChartArea.SelectedValue;
		try
		{
			series.ChartType = (SeriesChartType)Enum.Parse(typeof(SeriesChartType), ddlNewSeriesChartType.SelectedValue);
		}
		catch
		{
			valcustNewSeriesChartType.IsValid = false;
			chart.Series.Remove(series);
			return;
		}
		seriesBinding.SeriesName = text;
	}

	private void btnNew_Click(object sender, EventArgs e)
	{
		OnNewBindingValue(null);
	}

	private void btnDelete_Click(object sender, EventArgs e)
	{
		OnDeleteBindingValue(null);
	}
}
