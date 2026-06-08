using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.DataVisualization.Charting;
using System.Web.UI.HtmlControls;
using Microsoft.Office.Server.Internal.Charting.Utilities;
using Microsoft.Office.Server.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Internal.Charting.UI.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class PropertiesTheme : UserControl, IHasLocalResources
{
	public enum DrawingStyle
	{
		Default,
		Cylinder,
		Emboss,
		LightToDark,
		Wedge
	}

	public enum PieDrawingStyle
	{
		Default,
		SoftEdge,
		Concave
	}

	protected ImageDropDownList ddlChartTheme;

	protected HtmlTableRow trChartDrawingStyleColumnRow;

	protected ImageDropDownList ddlChartDrawingStyleColumnRow;

	protected HtmlTableRow trChartDrawingStylePie;

	protected ImageDropDownList ddlChartDrawingStylePie;

	protected ImageDropDownList ddlTransparency;

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (!base.IsPostBack)
		{
			BindLists();
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		SetCallbackFunctions();
	}

	private void SetCallbackFunctions()
	{
		ChartPreview chartPreview = ChartPreview.FindChartPreviewControl(Page);
		if (chartPreview != null)
		{
			ddlChartTheme.OnChangeJS = chartPreview.GetCallbackFunction(string.Format(CultureInfo.InvariantCulture, "'ThemeTransparency::'+document.getElementById('{0}').value+'::'+document.getElementById('{1}').value", new object[2] { ddlChartTheme.ClientID, ddlTransparency.ClientID }));
			ddlTransparency.OnChangeJS = chartPreview.GetCallbackFunction(string.Format(CultureInfo.InvariantCulture, "'ThemeTransparency::'+document.getElementById('{0}').value+'::'+document.getElementById('{1}').value", new object[2] { ddlChartTheme.ClientID, ddlTransparency.ClientID }));
			ddlChartDrawingStyleColumnRow.OnChangeJS = chartPreview.GetCallbackFunction("DrawingStyleColumnRow", ddlChartDrawingStyleColumnRow);
			ddlChartDrawingStylePie.OnChangeJS = chartPreview.GetCallbackFunction("DrawingStylePie", ddlChartDrawingStylePie);
		}
	}

	private void BindLists()
	{
		ResourceHelper.BindImageListControlToEnumUsingGlobalResources(typeof(ChartTheme), ddlChartTheme, "PropertiesTheme_ascx_ddlChartTheme");
		ResourceHelper.BindImageListControlToEnumUsingGlobalResources(typeof(DrawingStyle), ddlChartDrawingStyleColumnRow, "PropertiesTheme_ascx_ddlChartDrawingStyleColumnRow");
		ResourceHelper.BindImageListControlToEnumUsingGlobalResources(typeof(PieDrawingStyle), ddlChartDrawingStylePie, "PropertiesTheme_ascx_ddlChartDrawingStylePie");
		ResourceHelper.BindImageListControlToEnumUsingGlobalResources(typeof(Transparency), ddlTransparency, "PropertiesTheme_ascx_ddlTransparency");
		ddlTransparency.SelectedValues = "Alfa100";
	}

	public void LoadUI(ChartWebPart chartWebPart)
	{
		Verify.ArgumentNotNull(chartWebPart, "chartWebPart", 0u, ULSCat.msoulscat_mosschart);
		Series series = chartWebPart.Chart.Series[0];
		ChartArea chartArea = chartWebPart.Chart.ChartAreas[0];
		ddlChartTheme.SelectedValues = ChartHelper.FindCurrentTheme(chartWebPart.Chart).ToString();
		Transparency transparency = ChartHelper.FindCurrentTransparency(chartWebPart.Chart);
		ddlTransparency.SelectedValues = transparency.ToString();
		trChartDrawingStyleColumnRow.Visible = false;
		trChartDrawingStylePie.Visible = false;
		switch (series.ChartType)
		{
		case SeriesChartType.Bar:
		case SeriesChartType.StackedBar:
		case SeriesChartType.StackedBar100:
		case SeriesChartType.Column:
		case SeriesChartType.StackedColumn:
		case SeriesChartType.StackedColumn100:
		case SeriesChartType.RangeBar:
		case SeriesChartType.RangeColumn:
			ddlChartDrawingStyleColumnRow.SelectedValues = series["DrawingStyle"];
			trChartDrawingStyleColumnRow.Visible = true;
			break;
		case SeriesChartType.Pie:
		case SeriesChartType.Doughnut:
			if (!chartArea.Area3DStyle.Enable3D)
			{
				ddlChartDrawingStylePie.SelectedValues = series["PieDrawingStyle"];
				trChartDrawingStylePie.Visible = true;
			}
			break;
		case SeriesChartType.Area:
		case SeriesChartType.SplineArea:
		case SeriesChartType.StackedArea:
		case SeriesChartType.StackedArea100:
		case SeriesChartType.Stock:
		case SeriesChartType.Candlestick:
		case SeriesChartType.Range:
		case SeriesChartType.SplineRange:
			break;
		}
	}

	public void SaveUI(ChartWebPart chartWebPart)
	{
		Verify.ArgumentNotNull(chartWebPart, "chartWebPart", 0u, ULSCat.msoulscat_mosschart);
		if (ddlChartTheme.SelectedValues != "Custom")
		{
			ChartHelper.ApplyTheme(chartWebPart.Chart, ddlChartTheme.SelectedValues);
			chartWebPart.DesignerChartTheme = (ChartTheme)Enum.Parse(typeof(ChartTheme), ddlChartTheme.SelectedValues);
		}
		if (trChartDrawingStyleColumnRow.Visible)
		{
			ChartHelper.ApplyDrawingStyleColumnRow(chartWebPart.Chart, ddlChartDrawingStyleColumnRow.SelectedValues);
		}
		if (trChartDrawingStylePie.Visible)
		{
			ChartHelper.ApplyDrawingStylePie(chartWebPart.Chart, ddlChartDrawingStylePie.SelectedValues);
		}
		Transparency transparency = (Transparency)Enum.Parse(typeof(Transparency), ddlTransparency.SelectedValues);
		if (transparency != Transparency.Alfa100)
		{
			ChartHelper.ApplyTransparency(chartWebPart.Chart, transparency);
		}
		else
		{
			chartWebPart.Chart.PaletteCustomColors = null;
		}
	}
}
