using System;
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
public class PropertiesBackground : UserControl, IHasLocalResources
{
	protected ImageDropDownList ddlBorderSkinStyle;

	protected FillPicker fillPickerChart;

	protected BorderPicker borderPickerChart;

	protected FillPicker fillPickerChartArea;

	protected BorderPicker borderPickerChartArea;

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		fillPickerChart.ResourcePath = ChartPreview.GetControlsResourcePath();
		fillPickerChart.StyleSheet = ChartPreview.GetStyleSheetFileName();
		FillPicker fillPicker = fillPickerChart;
		string inputCssClass = (fillPickerChart.LabelCssClass = "ms-input");
		fillPicker.InputCssClass = inputCssClass;
		fillPickerChart.TextBoxWidth = 177;
		fillPickerChart.GradientStyleType = typeof(GradientStyle);
		fillPickerChart.HatchingStyleType = typeof(ChartHatchStyle);
		borderPickerChart.ResourcePath = ChartPreview.GetControlsResourcePath();
		borderPickerChart.StyleSheet = ChartPreview.GetStyleSheetFileName();
		BorderPicker borderPicker = borderPickerChart;
		string inputCssClass2 = (borderPickerChart.LabelCssClass = "ms-input");
		borderPicker.InputCssClass = inputCssClass2;
		borderPickerChart.TextBoxWidth = 177;
		borderPickerChart.LineStyleType = typeof(ChartDashStyle);
		fillPickerChartArea.ResourcePath = ChartPreview.GetControlsResourcePath();
		fillPickerChartArea.StyleSheet = ChartPreview.GetStyleSheetFileName();
		FillPicker fillPicker2 = fillPickerChartArea;
		string inputCssClass3 = (fillPickerChartArea.LabelCssClass = "ms-input");
		fillPicker2.InputCssClass = inputCssClass3;
		fillPickerChartArea.TextBoxWidth = 177;
		fillPickerChartArea.GradientStyleType = typeof(GradientStyle);
		fillPickerChartArea.HatchingStyleType = typeof(ChartHatchStyle);
		borderPickerChartArea.ResourcePath = ChartPreview.GetControlsResourcePath();
		borderPickerChartArea.StyleSheet = ChartPreview.GetStyleSheetFileName();
		BorderPicker borderPicker2 = borderPickerChartArea;
		string inputCssClass4 = (borderPickerChartArea.LabelCssClass = "ms-input");
		borderPicker2.InputCssClass = inputCssClass4;
		borderPickerChartArea.TextBoxWidth = 177;
		borderPickerChartArea.LineStyleType = typeof(ChartDashStyle);
	}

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
	protected override void CreateChildControls()
	{
		base.CreateChildControls();
		HtmlGenericControl htmlGenericControl = new HtmlGenericControl();
		htmlGenericControl.TagName = "script";
		htmlGenericControl.Attributes["type"] = "text/javascript";
		htmlGenericControl.InnerHtml = OnThemeChangeDoneScript();
		Controls.Add(htmlGenericControl);
	}

	private string OnThemeChangeDoneScript()
	{
		string text = "function OnThemChangeDone(result, context)";
		text += "{";
		text = text + "var arguments = result.split('" + ChartPreview.SEPARATOR + "');";
		text += "Control_ServerCallbackDone(arguments[0], context);";
		text = text + "document.getElementById('" + fillPickerChart.TextBoxControl.ClientID + "').value = arguments[2];";
		text = text + "document.getElementById('" + fillPickerChart.StartColorControl.ClientID + "').value = arguments[2];";
		text = text + "document.getElementById('" + fillPickerChart.EndColorControl.ClientID + "').value = arguments[3];";
		text = text + "document.getElementById('" + fillPickerChart.GradientStyleControl.ClientID + "').value = arguments[4];";
		text = text + "document.getElementById('" + fillPickerChart.HatchingStyleControl.ClientID + "').value = arguments[5];";
		text = text + "document.getElementById('" + borderPickerChart.TextBoxControl.ClientID + "').value = arguments[6];";
		text = text + "document.getElementById('" + borderPickerChart.LineColorControl.ClientID + "').value = arguments[7];";
		text = text + "document.getElementById('" + borderPickerChart.LineStyleControl.ClientID + "').value = arguments[8];";
		text = text + "document.getElementById('" + borderPickerChart.LineThicknessControl.ClientID + "').value = arguments[9];";
		text = text + "document.getElementById('" + fillPickerChartArea.TextBoxControl.ClientID + "').value = arguments[10];";
		text = text + "document.getElementById('" + fillPickerChartArea.StartColorControl.ClientID + "').value = arguments[10];";
		text = text + "document.getElementById('" + fillPickerChartArea.EndColorControl.ClientID + "').value = arguments[11];";
		text = text + "document.getElementById('" + fillPickerChartArea.GradientStyleControl.ClientID + "').value = arguments[12];";
		text = text + "document.getElementById('" + fillPickerChartArea.HatchingStyleControl.ClientID + "').value = arguments[13];";
		text = text + "document.getElementById('" + borderPickerChartArea.TextBoxControl.ClientID + "').value = arguments[14];";
		text = text + "document.getElementById('" + borderPickerChartArea.LineColorControl.ClientID + "').value = arguments[15];";
		text = text + "document.getElementById('" + borderPickerChartArea.LineStyleControl.ClientID + "').value = arguments[16];";
		text = text + "document.getElementById('" + borderPickerChartArea.LineThicknessControl.ClientID + "').value = arguments[17];";
		text = text + "var onChangeJS = " + ddlBorderSkinStyle.ClientID + ".OnChangeJS;";
		text = text + ddlBorderSkinStyle.ClientID + ".OnChangeJS = null;";
		text = text + "_Iddlc.ChangeHighlight(" + ddlBorderSkinStyle.ClientID + ", 0, true);";
		text = text + "_Iddlc.ChangeSelection(" + ddlBorderSkinStyle.ClientID + ", 0);";
		text = text + ddlBorderSkinStyle.ClientID + ".OnChangeJS = onChangeJS;";
		return text + "}";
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
			ddlBorderSkinStyle.OnChangeJS = chartPreview.GetCallbackFunction("BorderSkinStyle", ddlBorderSkinStyle);
			FillPicker fillPicker = fillPickerChart;
			string onApply = (fillPickerChart.OnStartColorChanged = chartPreview.GetCallbackFunction("ChartFill", "", fillPickerChart));
			fillPicker.OnApply = onApply;
			borderPickerChart.OnApply = chartPreview.GetCallbackFunction("ChartBorder", "", borderPickerChart);
			FillPicker fillPicker2 = fillPickerChartArea;
			string onApply2 = (fillPickerChartArea.OnStartColorChanged = chartPreview.GetCallbackFunction("ChartAreaFill", "", fillPickerChartArea));
			fillPicker2.OnApply = onApply2;
			borderPickerChartArea.OnApply = chartPreview.GetCallbackFunction("ChartAreaBorder", "", borderPickerChartArea);
		}
	}

	private void BindLists()
	{
		ResourceHelper.BindImageListControlToEnumUsingGlobalResources(typeof(BorderSkinStyle), ddlBorderSkinStyle, "PropertiesBackground_ascx_ddlBorderSkinStyle");
	}

	public void LoadUI(ChartWebPart chartWebPart)
	{
		Verify.ArgumentNotNull(chartWebPart, "chartWebPart", 0u, ULSCat.msoulscat_mosschart);
		ddlBorderSkinStyle.SelectedValues = chartWebPart.Chart.BorderSkin.SkinStyle.ToString();
		fillPickerChart.StartColor = chartWebPart.Chart.BackColor;
		fillPickerChart.EndColor = chartWebPart.Chart.BackSecondaryColor;
		fillPickerChart.GradientStyle = chartWebPart.Chart.BackGradientStyle;
		fillPickerChart.HatchingStyle = chartWebPart.Chart.BackHatchStyle;
		borderPickerChart.LineColor = chartWebPart.Chart.BorderColor;
		borderPickerChart.LineStyle = chartWebPart.Chart.BorderStyle;
		borderPickerChart.LineThickness = Convert.ToSingle(chartWebPart.Chart.BorderWidth);
		if (chartWebPart.Chart.ChartAreas.Count > 0)
		{
			fillPickerChartArea.StartColor = chartWebPart.Chart.ChartAreas[0].BackColor;
			fillPickerChartArea.EndColor = chartWebPart.Chart.ChartAreas[0].BackSecondaryColor;
			fillPickerChartArea.GradientStyle = chartWebPart.Chart.ChartAreas[0].BackGradientStyle;
			fillPickerChartArea.HatchingStyle = chartWebPart.Chart.ChartAreas[0].BackHatchStyle;
			borderPickerChartArea.LineColor = chartWebPart.Chart.ChartAreas[0].BorderColor;
			borderPickerChartArea.LineStyle = chartWebPart.Chart.ChartAreas[0].BorderDashStyle;
			borderPickerChartArea.LineThickness = chartWebPart.Chart.ChartAreas[0].BorderWidth;
		}
	}

	public void SaveUI(ChartWebPart chartWebPart)
	{
		Verify.ArgumentNotNull(chartWebPart, "chartWebPart", 0u, ULSCat.msoulscat_mosschart);
		chartWebPart.Chart.BorderSkin.SkinStyle = (BorderSkinStyle)Enum.Parse(typeof(BorderSkinStyle), ddlBorderSkinStyle.SelectedValues);
		chartWebPart.Chart.BackColor = fillPickerChart.StartColor;
		chartWebPart.Chart.BackSecondaryColor = fillPickerChart.EndColor;
		chartWebPart.Chart.BackGradientStyle = (GradientStyle)fillPickerChart.GradientStyle;
		chartWebPart.Chart.BackHatchStyle = (ChartHatchStyle)fillPickerChart.HatchingStyle;
		chartWebPart.Chart.BorderColor = borderPickerChart.LineColor;
		chartWebPart.Chart.BorderlineDashStyle = (ChartDashStyle)borderPickerChart.LineStyle;
		checked
		{
			chartWebPart.Chart.BorderWidth = (int)borderPickerChart.LineThickness;
			foreach (ChartArea chartArea in chartWebPart.Chart.ChartAreas)
			{
				chartArea.BackColor = fillPickerChartArea.StartColor;
				chartArea.BackSecondaryColor = fillPickerChartArea.EndColor;
				chartArea.BackGradientStyle = (GradientStyle)fillPickerChartArea.GradientStyle;
				chartArea.BackHatchStyle = (ChartHatchStyle)fillPickerChartArea.HatchingStyle;
				chartArea.BorderColor = borderPickerChartArea.LineColor;
				chartArea.BorderDashStyle = (ChartDashStyle)borderPickerChartArea.LineStyle;
				chartArea.BorderWidth = (int)borderPickerChartArea.LineThickness;
			}
		}
	}
}
