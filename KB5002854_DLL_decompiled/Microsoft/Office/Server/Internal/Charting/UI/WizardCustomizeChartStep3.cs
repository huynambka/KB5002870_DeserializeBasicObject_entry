using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.DataVisualization.Charting;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Internal.Charting.UI.WebControls;
using Microsoft.Office.Server.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Internal.Charting.UI;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class WizardCustomizeChartStep3 : WizardStepControl
{
	protected ChartPreview ctlChartPreview;

	protected Button buttonApplyPreview;

	protected PropertiesTitle ctlTitleProperties;

	protected PropertiesLegend ctlLegendProperties;

	protected PropertiesAxis ctlXAxisProperties;

	protected PropertiesAxis ctlYAxisProperties;

	protected PropertiesAxis ctlX2AxisProperties;

	protected PropertiesAxis ctlY2AxisProperties;

	protected PropertiesDataLabel ctlDataLabelProperties;

	protected PropertiesDataMarker ctlDataMarkerProperties;

	protected PropertiesInteractivitySeries ctlSeriesInteractivityProperties;

	private ChartWebPart ChartWebPart => ((WizardCustomizeChartPage)(object)Page).ChartWebPart;

	internal override ChartPreview ChartPreview => ctlChartPreview;

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		ctlChartPreview.Preview += ctlChartPreview_Preview;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		ctlChartPreview.ProcessKey = ((WizardCustomizeChartPage)(object)Page).ProcessKey;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
	}

	public override void LoadFromModel()
	{
		base.LoadFromModel();
		int index = 0;
		int index2 = 0;
		int index3 = 0;
		int index4 = 0;
		if (ChartWebPart.Chart.Titles.Count == 0)
		{
			ChartWebPart.Chart.Titles.Add("");
		}
		ctlTitleProperties.LoadUI(ChartWebPart.Chart.Titles[index]);
		ctlLegendProperties.LoadUI(ChartWebPart.Chart.Legends[index2], ChartWebPart.Chart);
		ctlXAxisProperties.LoadUI(ChartWebPart.Chart, ChartWebPart.Chart.ChartAreas[index3].AxisX, "X");
		ctlYAxisProperties.LoadUI(ChartWebPart.Chart, ChartWebPart.Chart.ChartAreas[index3].AxisY, "Y");
		ctlX2AxisProperties.LoadUI(ChartWebPart.Chart, ChartWebPart.Chart.ChartAreas[index3].AxisX2, "X2");
		ctlY2AxisProperties.LoadUI(ChartWebPart.Chart, ChartWebPart.Chart.ChartAreas[index3].AxisY2, "Y2");
		ctlDataLabelProperties.LoadUI(ChartWebPart.Chart.Series[index4]);
		ctlDataMarkerProperties.LoadUI(ChartWebPart.Chart.Series[index4]);
		ctlSeriesInteractivityProperties.LoadUI(ChartWebPart.Chart);
	}

	public override void SaveToModel()
	{
		base.SaveToModel();
		foreach (Title title in ChartWebPart.Chart.Titles)
		{
			ctlTitleProperties.SaveUI(title);
		}
		foreach (Legend legend in ChartWebPart.Chart.Legends)
		{
			ctlLegendProperties.SaveUI(legend);
		}
		foreach (ChartArea chartArea in ChartWebPart.Chart.ChartAreas)
		{
			ctlXAxisProperties.SaveUI(chartArea.AxisX);
			ctlYAxisProperties.SaveUI(chartArea.AxisY);
		}
		foreach (Series item in ChartWebPart.Chart.Series)
		{
			ctlDataLabelProperties.SaveUI(item);
			ctlDataMarkerProperties.SaveUI(item);
		}
		ctlSeriesInteractivityProperties.SaveUI(ChartWebPart.Chart);
	}

	private void ctlChartPreview_Preview(object sender, EventArgs e)
	{
		SaveToModel();
		LoadFromModel();
	}
}
