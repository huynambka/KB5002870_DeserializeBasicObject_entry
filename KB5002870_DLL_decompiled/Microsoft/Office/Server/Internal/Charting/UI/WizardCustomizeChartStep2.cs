using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.DataVisualization.Charting;
using Microsoft.Office.Server.Internal.Charting.UI.WebControls;
using Microsoft.Office.Server.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Internal.Charting.UI;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class WizardCustomizeChartStep2 : WizardStepControl
{
	protected ChartPreview ctlChartPreview;

	protected PropertiesTheme ctlThemeProperties;

	protected PropertiesSizeType ctlSizeTypeProperties;

	protected Properties3D ctl3DProperties;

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
		int index = 0;
		ctlThemeProperties.LoadUI(ChartWebPart);
		ctlSizeTypeProperties.LoadUI(ChartWebPart);
		ctl3DProperties.LoadUI(ChartWebPart.Chart.ChartAreas[index]);
	}

	public override void SaveToModel()
	{
		ctlThemeProperties.SaveUI(ChartWebPart);
		ctlSizeTypeProperties.SaveUI(ChartWebPart);
		foreach (ChartArea chartArea in ChartWebPart.Chart.ChartAreas)
		{
			ctl3DProperties.SaveUI(chartArea);
		}
	}

	private void ctlChartPreview_Preview(object sender, EventArgs e)
	{
		SaveToModel();
		LoadFromModel();
	}
}
