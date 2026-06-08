using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.DataVisualization.Charting;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Internal.Charting.Utilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Internal.Charting.UI.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class BindingSeriesInfo : UserControl, IHasLocalResources
{
	protected TextBox txtSeriesName;

	protected DropDownList ddlSeriesType;

	protected HtmlTableRow trChartArea;

	protected DropDownList ddlChartArea;

	protected HtmlTableRow trLegend;

	protected DropDownList ddlLegend;

	protected HtmlTableRow trXAxisType;

	protected DropDownList ddlXAxisType;

	protected HtmlTableRow trYAxisType;

	protected DropDownList ddlYAxisType;

	public string SeriesName => txtSeriesName.Text;

	public event EventHandler SeriesTypeChanged;

	protected virtual void OnSeriesTypeChanged(EventArgs e)
	{
		if (this.SeriesTypeChanged != null)
		{
			this.SeriesTypeChanged(this, e);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		ddlSeriesType.SelectedIndexChanged += ddlSeriesType_SelectedIndexChanged;
	}

	public void BindLists(System.Web.UI.DataVisualization.Charting.Chart chart)
	{
		Verify.ArgumentNotNull(chart, "chart", 0u, ULSCat.msoulscat_mosschart);
		ddlSeriesType.Items.Clear();
		ddlChartArea.Items.Clear();
		ddlLegend.Items.Clear();
		ResourceHelper.BindListControlToEnumUsingGlobalResources(typeof(SeriesChartType), ddlSeriesType, "BindingSeriesInfo_ascx_seriesType");
		string[] array = "ThreeLineBreak,Kagi,ThreeLineBreak".Split(',');
		foreach (string item in array)
		{
			try
			{
				ddlSeriesType.Items.Remove(item);
			}
			catch
			{
			}
		}
		foreach (ChartArea chartArea in chart.ChartAreas)
		{
			ddlChartArea.Items.Add(chartArea.Name);
		}
		trChartArea.Visible = ddlChartArea.Items.Count > 1;
		foreach (Legend legend in chart.Legends)
		{
			ddlLegend.Items.Add(legend.Name);
		}
		trLegend.Visible = ddlLegend.Items.Count > 1;
		ResourceHelper.BindListControlToEnumUsingGlobalResources(typeof(AxisType), ddlXAxisType, "BindingSeriesInfo_ascx_ddlAxisType");
		ResourceHelper.BindListControlToEnumUsingGlobalResources(typeof(AxisType), ddlYAxisType, "BindingSeriesInfo_ascx_ddlAxisType");
	}

	public void LoadUI(Series series)
	{
		Verify.ArgumentNotNull(series, "series", 0u, ULSCat.msoulscat_mosschart);
		txtSeriesName.Text = series.Name;
		ddlSeriesType.SelectedValue = series.ChartType.ToString();
		ddlChartArea.SelectedValue = series.ChartArea;
		ddlLegend.SelectedValue = series.Legend;
		ddlXAxisType.SelectedValue = series.XAxisType.ToString();
		ddlYAxisType.SelectedValue = series.YAxisType.ToString();
	}

	public void SaveUI(Series series)
	{
		Verify.ArgumentNotNull(series, "series", 0u, ULSCat.msoulscat_mosschart);
		series.Name = txtSeriesName.Text;
		series.ChartType = (SeriesChartType)Enum.Parse(typeof(SeriesChartType), ddlSeriesType.SelectedValue);
		series.ChartArea = ddlChartArea.SelectedValue;
		series.Legend = ddlLegend.SelectedValue;
		series.XAxisType = (AxisType)Enum.Parse(typeof(AxisType), ddlXAxisType.SelectedValue);
		series.YAxisType = (AxisType)Enum.Parse(typeof(AxisType), ddlYAxisType.SelectedValue);
	}

	private void ddlSeriesType_SelectedIndexChanged(object sender, EventArgs e)
	{
		OnSeriesTypeChanged(null);
	}
}
