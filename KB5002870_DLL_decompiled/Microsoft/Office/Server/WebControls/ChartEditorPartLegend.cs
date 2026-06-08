using System;
using System.Web.UI.DataVisualization.Charting;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Server.Internal.Charting.UI.WebControls;
using Microsoft.Office.Server.Internal.Charting.Utilities;
using Microsoft.Office.Server.Internal.Charting.WebParts.Resources;

namespace Microsoft.Office.Server.WebControls;

internal class ChartEditorPartLegend : ChartToolPartBase
{
	private Table table;

	private HtmlGenericControl divLegendSettings = new HtmlGenericControl();

	private CheckBox checkBoxEnabled;

	private CheckBox checkBoxdockInsideChartArea;

	private DropDownList dropDownListChartAreaName;

	private DropDownList dropDownListStyle;

	private TextBox textBoxTitle;

	private FontPicker fontPickerTitle;

	private DockingSelector dockingselectorLegend;

	public ChartEditorPartLegend()
	{
		Title = GlobalResources.Legend;
		ChromeState = PartChromeState.Normal;
	}

	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		try
		{
			checkBoxEnabled = new CheckBox();
			checkBoxdockInsideChartArea = new CheckBox();
			checkBoxEnabled.ID = "checkBoxEnabled";
			checkBoxdockInsideChartArea.ID = "checkBoxdockInsideChartArea";
			dropDownListChartAreaName = new DropDownList();
			dropDownListChartAreaName.ID = "dropDownListChartAreaName";
			dropDownListChartAreaName.CssClass = "UserInput";
			foreach (ChartArea chartArea in base.ChartWebPart.EditorPartPreview.ChartPreview.ChartAreas)
			{
				dropDownListChartAreaName.Items.Add(chartArea.Name);
			}
			dropDownListStyle = new DropDownList();
			dropDownListStyle.ID = "dropDownListStyle";
			dropDownListStyle.CssClass = "UserInput";
			foreach (LegendStyle value in Enum.GetValues(typeof(LegendStyle)))
			{
				dropDownListStyle.Items.Add(new ListItem(ResourceHelper.GetMossChartGlobalResource("PropertiesLegend_ascx_ddlLegendStyle_" + value), value.ToString()));
			}
			textBoxTitle = new TextBox();
			textBoxTitle.ID = "textBoxTitle";
			textBoxTitle.CssClass = "UserInput";
			fontPickerTitle = new FontPicker();
			fontPickerTitle.ID = "fontPickerTitle";
			fontPickerTitle.ResourcePath = ChartToolPartBase.GetControlsResourcePath();
			fontPickerTitle.StyleSheet = ChartToolPartBase.GetStyleSheetFileName();
			fontPickerTitle.InputCssClass = "UserInput";
			fontPickerTitle.LabelCssClass = "UserInput";
			dockingselectorLegend = new DockingSelector();
			dockingselectorLegend.ID = "dockingselectorLegend";
			Unit unit = new Unit(150);
			table = new Table();
			ChartToolPartBase.AddPropertyCheckBox(table, GlobalResources.Enabled, checkBoxEnabled);
			Controls.Add(table);
			divLegendSettings = new HtmlGenericControl();
			divLegendSettings.TagName = "div";
			divLegendSettings.ID = "divLegendSettings";
			table = new Table();
			ChartToolPartBase.AddPropertyCheckBox(table, GlobalResources.DockInsideChartArea, checkBoxdockInsideChartArea);
			dropDownListChartAreaName.Width = unit;
			ChartToolPartBase.AddProperty(table, GlobalResources.LegendChartArea, dropDownListChartAreaName);
			dropDownListStyle.Width = unit;
			ChartToolPartBase.AddProperty(table, GlobalResources.LegendStyle, dropDownListStyle);
			textBoxTitle.Width = unit;
			ChartToolPartBase.AddProperty(table, GlobalResources.Title, textBoxTitle);
			fontPickerTitle.TextBoxWidth = unit;
			ChartToolPartBase.AddProperty(table, GlobalResources.TitleFont, fontPickerTitle);
			ChartToolPartBase.AddProperty(table, GlobalResources.Docking, dockingselectorLegend);
			divLegendSettings.Controls.Add(table);
			Controls.Add(divLegendSettings);
			LoadData();
			EnableControls();
			checkBoxEnabled.Attributes["onclick"] = base.ChartWebPart.EditorPartPreview.GetAutoPreviewScriptCondition() + "{ " + base.ChartWebPart.EditorPartPreview.GetCallbackCommand("LegendEnabled", checkBoxEnabled) + "; }else " + OnLegendEnableChangedScript();
			checkBoxdockInsideChartArea.Attributes["onclick"] = base.ChartWebPart.EditorPartPreview.GetCallbackCommand("LegendInsideChartArea", checkBoxdockInsideChartArea);
			dropDownListChartAreaName.Attributes["onChange"] = base.ChartWebPart.EditorPartPreview.GetCallbackCommand("Legends.0.Legend.DockedToChartArea", dropDownListChartAreaName);
			dropDownListStyle.Attributes["onChange"] = base.ChartWebPart.EditorPartPreview.GetCallbackCommand("Legends.0.Legend.LegendStyle", dropDownListStyle);
			string text = "OnTitleTextChanged('" + textBoxTitle.ClientID + "','" + fontPickerTitle.FontNameControl.ClientID + "','" + fontPickerTitle.ButtonControl.ClientID + "','" + fontPickerTitle.IFrameControl.ClientID + "','" + ChartToolPartBase.GetControlsResourcePath() + "');";
			textBoxTitle.Attributes["onchange"] = text;
			textBoxTitle.Attributes["onkeydown"] = "if (event.keyCode == 13) " + text;
			textBoxTitle.Attributes["onblur"] = text + base.ChartWebPart.EditorPartPreview.GetCallbackCommand("LegendTitle", textBoxTitle, fontPickerTitle);
			FontPicker fontPicker = fontPickerTitle;
			string onFontNameChanged = (fontPickerTitle.OnFontDialogApply = base.ChartWebPart.EditorPartPreview.GetCallbackCommand("LegendFont", fontPickerTitle));
			fontPicker.OnFontNameChanged = onFontNameChanged;
			dockingselectorLegend.rbtPositionTopNear.Attributes["onclick"] = base.ChartWebPart.EditorPartPreview.GetCallbackCommand("LegendDockingChanged", dockingselectorLegend.rbtPositionTopNear);
			dockingselectorLegend.rbtPositionTopCenter.Attributes["onclick"] = base.ChartWebPart.EditorPartPreview.GetCallbackCommand("LegendDockingChanged", dockingselectorLegend.rbtPositionTopCenter);
			dockingselectorLegend.rbtPositionTopFar.Attributes["onclick"] = base.ChartWebPart.EditorPartPreview.GetCallbackCommand("LegendDockingChanged", dockingselectorLegend.rbtPositionTopFar);
			dockingselectorLegend.rbtPositionLeftNear.Attributes["onclick"] = base.ChartWebPart.EditorPartPreview.GetCallbackCommand("LegendDockingChanged", dockingselectorLegend.rbtPositionLeftNear);
			dockingselectorLegend.rbtPositionLeftCenter.Attributes["onclick"] = base.ChartWebPart.EditorPartPreview.GetCallbackCommand("LegendDockingChanged", dockingselectorLegend.rbtPositionLeftCenter);
			dockingselectorLegend.rbtPositionLeftFar.Attributes["onclick"] = base.ChartWebPart.EditorPartPreview.GetCallbackCommand("LegendDockingChanged", dockingselectorLegend.rbtPositionLeftFar);
			dockingselectorLegend.rbtPositionBottomNear.Attributes["onclick"] = base.ChartWebPart.EditorPartPreview.GetCallbackCommand("LegendDockingChanged", dockingselectorLegend.rbtPositionBottomNear);
			dockingselectorLegend.rbtPositionBottomCenter.Attributes["onclick"] = base.ChartWebPart.EditorPartPreview.GetCallbackCommand("LegendDockingChanged", dockingselectorLegend.rbtPositionBottomCenter);
			dockingselectorLegend.rbtPositionBottomFar.Attributes["onclick"] = base.ChartWebPart.EditorPartPreview.GetCallbackCommand("LegendDockingChanged", dockingselectorLegend.rbtPositionBottomFar);
			dockingselectorLegend.rbtPositionRightNear.Attributes["onclick"] = base.ChartWebPart.EditorPartPreview.GetCallbackCommand("LegendDockingChanged", dockingselectorLegend.rbtPositionRightNear);
			dockingselectorLegend.rbtPositionRightCenter.Attributes["onclick"] = base.ChartWebPart.EditorPartPreview.GetCallbackCommand("LegendDockingChanged", dockingselectorLegend.rbtPositionRightCenter);
			dockingselectorLegend.rbtPositionRightFar.Attributes["onclick"] = base.ChartWebPart.EditorPartPreview.GetCallbackCommand("LegendDockingChanged", dockingselectorLegend.rbtPositionRightFar);
		}
		catch (Exception exception)
		{
			base.ChartWebPart.ErrorSummary.AddException(exception);
		}
	}

	private string OnLegendEnableChangedScript()
	{
		EnsureChildControls();
		return "OnLegendEnableChanged('" + checkBoxEnabled.ClientID + "', '" + dropDownListStyle.ClientID + "','" + textBoxTitle.ClientID + "','" + fontPickerTitle.FontNameControl.ClientID + "','" + fontPickerTitle.ButtonControl.ClientID + "','" + divLegendSettings.ClientID + "');";
	}

	internal string OnCallbackLegendInsideChartAreaScript()
	{
		EnsureChildControls();
		return ChartToolPartBase.ToggleCheckBoxScript(checkBoxdockInsideChartArea.ClientID);
	}

	internal string OnCallbackLegendEnableChangedScript()
	{
		EnsureChildControls();
		return ChartToolPartBase.ToggleCheckBoxScript(checkBoxEnabled.ClientID) + OnLegendEnableChangedScript();
	}

	internal static string OnCallbackDockingChangedScript(string radioButtonID)
	{
		return ChartToolPartBase.PressRadioButtonScript(radioButtonID);
	}

	private void LoadData()
	{
		if (base.ChartWebPart.EditorPartPreview.ChartPreview.Legends.Count > 0)
		{
			checkBoxEnabled.Checked = base.ChartWebPart.EditorPartPreview.ChartPreview.Legends[0].Enabled;
			checkBoxdockInsideChartArea.Checked = base.ChartWebPart.EditorPartPreview.ChartPreview.Legends[0].IsDockedInsideChartArea && base.ChartWebPart.EditorPartPreview.ChartPreview.Legends[0].DockedToChartArea != "NotSet";
			dropDownListStyle.SelectedValue = base.ChartWebPart.EditorPartPreview.ChartPreview.Legends[0].LegendStyle.ToString();
			dockingselectorLegend.LoadUI(base.ChartWebPart.EditorPartPreview.ChartPreview.Legends[0]);
			textBoxTitle.Text = base.ChartWebPart.EditorPartPreview.ChartPreview.Legends[0].Title;
			fontPickerTitle.Font = base.ChartWebPart.EditorPartPreview.ChartPreview.Legends[0].TitleFont;
			fontPickerTitle.FontColor = base.ChartWebPart.EditorPartPreview.ChartPreview.Legends[0].TitleForeColor;
		}
		else
		{
			checkBoxEnabled.Checked = false;
		}
	}

	private void EnableControls()
	{
		bool flag = true;
		if (base.ChartWebPart.EditorPartPreview.ChartPreview.Legends.Count == 0)
		{
			flag = false;
		}
		else if (!base.ChartWebPart.EditorPartPreview.ChartPreview.Legends[0].Enabled)
		{
			flag = false;
		}
		divLegendSettings.Disabled = !flag;
		TextBox textBox = textBoxTitle;
		bool enabled = (dropDownListStyle.Enabled = flag);
		textBox.Enabled = enabled;
		bool flag3 = flag;
		if (base.ChartWebPart.EditorPartPreview.ChartPreview.Legends.Count > 0)
		{
			flag3 &= !string.IsNullOrEmpty(base.ChartWebPart.EditorPartPreview.ChartPreview.Legends[0].Title);
		}
		fontPickerTitle.Enabled = flag3;
	}

	protected override void OnPreRender(EventArgs e)
	{
		EnableControls();
		base.OnPreRender(e);
	}

	public override void SyncChanges()
	{
		LoadData();
	}

	public override bool ApplyChanges()
	{
		ApplyChanges(base.ChartWebPart.Chart);
		return true;
	}

	internal void ApplyChanges(System.Web.UI.DataVisualization.Charting.Chart chart)
	{
		if (checkBoxEnabled.Checked && chart.Legends.Count == 0)
		{
			chart.Legends.Add(new Legend());
		}
		if (chart.Legends.Count > 0)
		{
			chart.Legends[0].Enabled = checkBoxEnabled.Checked;
			chart.Legends[0].IsDockedInsideChartArea = false;
			if (checkBoxdockInsideChartArea.Checked && chart.ChartAreas[dropDownListChartAreaName.SelectedValue] != null)
			{
				chart.Legends[0].IsDockedInsideChartArea = true;
				chart.Legends[0].DockedToChartArea = dropDownListChartAreaName.SelectedValue;
			}
			if (dropDownListStyle.SelectedValue != null)
			{
				chart.Legends[0].LegendStyle = (LegendStyle)Enum.Parse(typeof(LegendStyle), dropDownListStyle.SelectedValue);
			}
			chart.Legends[0].Title = textBoxTitle.Text;
			chart.Legends[0].TitleFont = fontPickerTitle.Font;
			if (fontPickerTitle.IsValidColor)
			{
				chart.Legends[0].TitleForeColor = fontPickerTitle.FontColor;
			}
			dockingselectorLegend.SaveUI(chart.Legends[0]);
		}
	}
}
