using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.DataVisualization.Charting;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Internal.Charting.UI.WebControls.Dialogs;
using Microsoft.Office.Server.Internal.Charting.Utilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Internal.Charting.UI.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class PropertiesLegend : UserControl, IHasLocalResources
{
	protected CheckBox chkShowLegend;

	protected TextBox txtLegendTitle;

	protected Microsoft.Office.Server.Internal.Charting.UI.WebControls.Dialogs.FontPicker fontPickerLegend;

	protected Microsoft.Office.Server.Internal.Charting.UI.WebControls.Dialogs.ColorPicker colorPickerLegend;

	protected Microsoft.Office.Server.Internal.Charting.UI.WebControls.Dialogs.FontPicker fontPickerLegendTitle;

	protected Microsoft.Office.Server.Internal.Charting.UI.WebControls.Dialogs.ColorPicker colorPickerLegendTitle;

	protected CheckBox chkDockLegendToChartArea;

	protected CheckBox chkShowLegendInsideChartArea;

	protected DropDownList ddlChartArea;

	protected DropDownList ddlLegendStyle;

	protected PositionSelector ctlPositionSelectorLegend;

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (!base.IsPostBack)
		{
			BindLists();
		}
		PrepareClientScript();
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
			chkShowLegend.Attributes.Add("onclick", "ShowHideClasses(); " + chartPreview.GetCallbackFunction("ShowLegend", chkShowLegend, "checked"));
			fontPickerLegend.OnChangeJS = chartPreview.GetCallbackFunction("LegendFont", fontPickerLegend);
			colorPickerLegend.OnChangeJS = chartPreview.GetCallbackFunction("LegendFontColor", colorPickerLegend.ClientID + "_ARGB", "value");
			txtLegendTitle.Attributes.Add("onchange", chartPreview.GetCallbackFunction("LegendTitle", txtLegendTitle));
			fontPickerLegendTitle.OnChangeJS = chartPreview.GetCallbackFunction("LegendTitleFont", fontPickerLegendTitle);
			colorPickerLegendTitle.OnChangeJS = chartPreview.GetCallbackFunction("LegendTitleFontColor", colorPickerLegendTitle.ClientID + "_ARGB", "value");
			chkDockLegendToChartArea.Attributes.Add("onclick", "ShowHideClasses();" + chartPreview.GetCallbackFunction(string.Format(CultureInfo.InvariantCulture, "'DockLegendToChartArea::'+this.checked+'::'+document.getElementById('{0}').value", new object[1] { ddlChartArea.ClientID })));
			ddlChartArea.Attributes.Add("onchange", chartPreview.GetCallbackFunction(string.Format(CultureInfo.InvariantCulture, "'DockLegendToChartArea::'+document.getElementById('{0}').checked+'::'+this.value", new object[1] { chkDockLegendToChartArea.ClientID })));
			chkShowLegendInsideChartArea.Attributes.Add("onclick", chartPreview.GetCallbackFunction("ShowLegendInsideChartArea", chkShowLegendInsideChartArea, "checked"));
			ddlLegendStyle.Attributes.Add("onchange", chartPreview.GetCallbackFunction("LegendStyle", ddlLegendStyle, "value"));
			ctlPositionSelectorLegend.SetCallbackFunctions("PositionSelectorLegend", chartPreview);
		}
	}

	private void PrepareClientScript()
	{
		Page.ClientScript.RegisterClientScriptBlock(Page.GetType(), "jsHelpers", "<script type=\"text/javascript\" language=\"javascript\" src=\"scripts/jsHelpers.js\"></script>\n\r");
	}

	private void BindLists()
	{
		ResourceHelper.BindListControlToEnumUsingGlobalResources(typeof(LegendStyle), ddlLegendStyle, "PropertiesLegend_ascx_ddlLegendStyle");
	}

	public void LoadUI(Legend legend, System.Web.UI.DataVisualization.Charting.Chart chart)
	{
		Verify.ArgumentNotNull(legend, "legend", 0u, ULSCat.msoulscat_mosschart);
		Verify.ArgumentNotNull(chart, "chart", 0u, ULSCat.msoulscat_mosschart);
		chkShowLegend.Checked = legend.Enabled;
		fontPickerLegend.SelectedFont = legend.Font;
		colorPickerLegend.SelectedColor = legend.ForeColor;
		txtLegendTitle.Text = legend.Title;
		fontPickerLegendTitle.SelectedFont = legend.TitleFont;
		colorPickerLegendTitle.SelectedColor = legend.TitleForeColor;
		chkDockLegendToChartArea.Checked = legend.DockedToChartArea != "NotSet" && !string.IsNullOrEmpty(legend.DockedToChartArea);
		chkShowLegendInsideChartArea.Checked = legend.IsDockedInsideChartArea;
		ddlLegendStyle.SelectedValue = legend.LegendStyle.ToString();
		ctlPositionSelectorLegend.LoadUI(legend);
		ddlChartArea.Items.Clear();
		foreach (ChartArea chartArea in chart.ChartAreas)
		{
			ddlChartArea.Items.Add(chartArea.Name);
		}
		if (legend.DockedToChartArea != "NotSet")
		{
			ddlChartArea.SelectedValue = legend.DockedToChartArea;
		}
	}

	public void SaveUI(Legend legend)
	{
		Verify.ArgumentNotNull(legend, "legend", 0u, ULSCat.msoulscat_mosschart);
		legend.Enabled = chkShowLegend.Checked;
		if (legend.Enabled)
		{
			legend.Font = fontPickerLegend.SelectedFont;
			legend.ForeColor = colorPickerLegend.SelectedColor;
			legend.Title = txtLegendTitle.Text;
			legend.TitleFont = fontPickerLegendTitle.SelectedFont;
			legend.TitleForeColor = colorPickerLegendTitle.SelectedColor;
			legend.IsDockedInsideChartArea = chkShowLegendInsideChartArea.Checked;
			if (chkDockLegendToChartArea.Checked)
			{
				legend.DockedToChartArea = ddlChartArea.SelectedValue;
			}
			else
			{
				legend.DockedToChartArea = "NotSet";
			}
			legend.LegendStyle = (LegendStyle)Enum.Parse(typeof(LegendStyle), ddlLegendStyle.SelectedValue);
			ctlPositionSelectorLegend.SaveUI(legend);
		}
	}
}
