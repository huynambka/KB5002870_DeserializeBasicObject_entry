using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.DataVisualization.Charting;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Server.Internal.Charting.UI.WebControls.Dialogs;
using Microsoft.Office.Server.Internal.Charting.Utilities;
using Microsoft.Office.Server.Internal.Charting.WebParts.Resources;

namespace Microsoft.Office.Server.WebControls;

internal class ChartEditorPartChartArea : ChartToolPartBase
{
	private class ChartAreaControls
	{
		public string Name = "";

		public HtmlGenericControl divChartArea = new HtmlGenericControl();

		public DropDownList dropDownListAxisName = new DropDownList();

		public DropDownList dropDownListEnabledX = new DropDownList();

		public DropDownList dropDownListEnabledY = new DropDownList();

		public TextBox textBoxTitleX = new TextBox();

		public TextBox textBoxTitleY = new TextBox();

		public FontPicker fontPickerTitleX = new FontPicker();

		public FontPicker fontPickerTitleY = new FontPicker();

		public CheckBox checkBoxShowAxisLabelX = new CheckBox();

		public CheckBox checkBoxShowAxisLabelY = new CheckBox();

		public CheckBox checkBoxMajorGridLineX = new CheckBox();

		public CheckBox checkBoxMajorGridLineY = new CheckBox();

		public DropDownList dropDownListMajorTickMarkX = new DropDownList();

		public DropDownList dropDownListMajorTickMarkY = new DropDownList();

		public CheckBox checkBoxSideMarginX = new CheckBox();

		public CheckBox checkBoxSideMarginY = new CheckBox();

		public CheckBox checkBoxInterlacedX = new CheckBox();

		public CheckBox checkBoxInterlacedY = new CheckBox();

		public HtmlGenericControl divX = new HtmlGenericControl();

		public HtmlGenericControl divY = new HtmlGenericControl();

		public Table tableEnabledX = new Table();

		public Table tableEnabledY = new Table();

		public HtmlGenericControl divSettingsX = new HtmlGenericControl();

		public HtmlGenericControl divSettingsY = new HtmlGenericControl();

		public Table tableSettingsX = new Table();

		public Table tableSettingsY = new Table();

		public CheckBox checkBox3DEnabled = new CheckBox();

		public TextBox textBoxRotationHorizontal = new TextBox();

		public TextBox textBoxRotationVertical = new TextBox();

		public TextBox textBoxPerspective = new TextBox();

		public TextBox textBoxWallThickness = new TextBox();

		public CheckBox checkBoxRightAngle = new CheckBox();

		public CheckBox checkBoxClusteredSeries = new CheckBox();

		public HtmlGenericControl div3DSettings = new HtmlGenericControl();
	}

	private DropDownList dropDownListChartArea;

	private Panel panelAxes;

	private Panel panel3D;

	private List<ChartAreaControls> areaControlsCollection = new List<ChartAreaControls>();

	private string separator = "#~&";

	public ChartEditorPartChartArea()
	{
		Title = GlobalResources.ChartArea;
		ChromeState = PartChromeState.Normal;
	}

	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		dropDownListChartArea = new DropDownList();
		dropDownListChartArea.CssClass = "UserInput";
		dropDownListChartArea.Items.Clear();
		Table table = new Table();
		Unit width = new Unit(150);
		dropDownListChartArea.Width = width;
		ChartToolPartBase.AddProperty(table, GlobalResources.ChartArea, dropDownListChartArea);
		table.Rows[0].Cells[0].Style[HtmlTextWriterStyle.Width] = "173";
		Controls.Add(table);
		foreach (ChartArea chartArea in base.ChartWebPart.EditorPartPreview.ChartPreview.ChartAreas)
		{
			dropDownListChartArea.Items.Add(chartArea.Name);
		}
		for (int i = 0; i < base.ChartWebPart.EditorPartPreview.ChartPreview.ChartAreas.Count; i = checked(i + 1))
		{
			CreateChartAreaControls(base.ChartWebPart.EditorPartPreview.ChartPreview, i);
		}
		dropDownListChartArea.Attributes["onchange"] = OnChartAreaChangedJavaScriptCode();
	}

	private void CreateChartAreaControls(System.Web.UI.DataVisualization.Charting.Chart chart, int areaIndex)
	{
		ChartAreaControls chartAreaControls = new ChartAreaControls();
		areaControlsCollection.Add(chartAreaControls);
		chartAreaControls.Name = chart.ChartAreas[areaIndex].Name;
		chartAreaControls.divChartArea.ID = chart.ChartAreas[areaIndex].Name;
		chartAreaControls.divChartArea.TagName = "div";
		Controls.Add(chartAreaControls.divChartArea);
		panelAxes = new Panel();
		panelAxes.GroupingText = GlobalResources.Axes;
		panelAxes.CssClass = "UserInput";
		chartAreaControls.divChartArea.Controls.Add(panelAxes);
		CreateAxesControls(panelAxes, chart, areaIndex, chartAreaControls);
		panel3D = new Panel();
		panel3D.GroupingText = GlobalResources.ThreeD;
		panel3D.CssClass = "UserInput";
		chartAreaControls.divChartArea.Controls.Add(panel3D);
		Create3DStyleControls(panel3D, chart, areaIndex, chartAreaControls);
	}

	private void CreateAxesControls(Panel panel, System.Web.UI.DataVisualization.Charting.Chart chart, int areaIndex, ChartAreaControls areaControls)
	{
		ChartArea chartArea = chart.ChartAreas[areaIndex];
		areaControls.dropDownListAxisName.CssClass = "UserInput";
		areaControls.dropDownListEnabledX.CssClass = "UserInput";
		areaControls.dropDownListEnabledY.CssClass = "UserInput";
		areaControls.textBoxTitleX.CssClass = "UserInput";
		areaControls.textBoxTitleY.CssClass = "UserInput";
		areaControls.fontPickerTitleX.Path = ChartWebPart.LayoutsUrl + "/Chart/webcontrols/";
		areaControls.fontPickerTitleX.InputCssClass = "UserInput";
		areaControls.fontPickerTitleX.ButtonSize = "18px";
		areaControls.fontPickerTitleY.Path = ChartWebPart.LayoutsUrl + "/chart/webcontrols/";
		areaControls.fontPickerTitleY.InputCssClass = "UserInput";
		areaControls.fontPickerTitleY.ButtonSize = "18px";
		areaControls.checkBoxShowAxisLabelX.CssClass = "UserInput";
		areaControls.checkBoxShowAxisLabelY.CssClass = "UserInput";
		areaControls.checkBoxMajorGridLineX.CssClass = "UserInput";
		areaControls.checkBoxMajorGridLineY.CssClass = "UserInput";
		areaControls.dropDownListMajorTickMarkX.CssClass = "UserInput";
		areaControls.dropDownListMajorTickMarkY.CssClass = "UserInput";
		areaControls.checkBoxSideMarginX.CssClass = "UserInput";
		areaControls.checkBoxSideMarginY.CssClass = "UserInput";
		areaControls.checkBoxInterlacedX.CssClass = "UserInput";
		areaControls.checkBoxInterlacedY.CssClass = "UserInput";
		areaControls.dropDownListAxisName.Items.Add(new ListItem(GlobalResources.XAxis, "XAxis"));
		areaControls.dropDownListAxisName.Items.Add(new ListItem(GlobalResources.YAxis, "YAxis"));
		foreach (AxisEnabled value in Enum.GetValues(typeof(AxisEnabled)))
		{
			areaControls.dropDownListEnabledX.Items.Add(new ListItem(ResourceHelper.GetMossChartGlobalResource("PropertiesAxis_ascx_ddlEnabled_" + value), value.ToString()));
			areaControls.dropDownListEnabledY.Items.Add(new ListItem(ResourceHelper.GetMossChartGlobalResource("PropertiesAxis_ascx_ddlEnabled_" + value), value.ToString()));
		}
		foreach (TickMarkStyle value2 in Enum.GetValues(typeof(TickMarkStyle)))
		{
			areaControls.dropDownListMajorTickMarkX.Items.Add(new ListItem(ResourceHelper.GetMossChartGlobalResource("PropertiesAxis_ascx_ddlTickmark_" + value2), value2.ToString()));
			areaControls.dropDownListMajorTickMarkY.Items.Add(new ListItem(ResourceHelper.GetMossChartGlobalResource("PropertiesAxis_ascx_ddlTickmark_" + value2), value2.ToString()));
		}
		Axis axisX = chartArea.AxisX;
		EnableControlsX(axisX, areaControls);
		areaControls.dropDownListEnabledX.SelectedValue = axisX.Enabled.ToString();
		areaControls.textBoxTitleX.Text = axisX.Title;
		areaControls.fontPickerTitleX.SelectedFont = axisX.TitleFont;
		areaControls.checkBoxShowAxisLabelX.Checked = axisX.LabelStyle.Enabled;
		areaControls.checkBoxSideMarginX.Checked = axisX.IsMarginVisible;
		areaControls.checkBoxInterlacedX.Checked = axisX.IsInterlaced;
		areaControls.checkBoxMajorGridLineX.Checked = axisX.MajorGrid.Enabled;
		areaControls.dropDownListMajorTickMarkX.SelectedValue = axisX.MajorTickMark.TickMarkStyle.ToString();
		Axis axisY = chartArea.AxisY;
		EnableControlsY(axisY, areaControls);
		areaControls.dropDownListEnabledY.SelectedValue = axisY.Enabled.ToString();
		areaControls.textBoxTitleY.Text = axisY.Title;
		areaControls.fontPickerTitleY.SelectedFont = axisY.TitleFont;
		areaControls.checkBoxShowAxisLabelY.Checked = axisY.LabelStyle.Enabled;
		areaControls.checkBoxSideMarginY.Checked = axisY.IsMarginVisible;
		areaControls.checkBoxInterlacedY.Checked = axisY.IsInterlaced;
		areaControls.checkBoxMajorGridLineY.Checked = axisY.MajorGrid.Enabled;
		areaControls.dropDownListMajorTickMarkY.SelectedValue = axisY.MajorTickMark.TickMarkStyle.ToString();
		areaControls.checkBoxSideMarginY.Checked = axisY.IsMarginVisible;
		Unit width = new Unit(150);
		Table table = new Table();
		areaControls.dropDownListAxisName.Width = width;
		ChartToolPartBase.AddProperty(table, GlobalResources.AxisName, areaControls.dropDownListAxisName);
		table.Rows[0].Cells[0].Style[HtmlTextWriterStyle.Width] = "173";
		panel.Controls.Add(table);
		panel.Controls.Add(areaControls.divX);
		areaControls.divX.Controls.Add(areaControls.tableEnabledX);
		areaControls.divX.Controls.Add(areaControls.divSettingsX);
		areaControls.divSettingsX.Controls.Add(areaControls.tableSettingsX);
		panel.Controls.Add(areaControls.divY);
		areaControls.divY.Controls.Add(areaControls.tableEnabledY);
		areaControls.divY.Controls.Add(areaControls.divSettingsY);
		areaControls.divSettingsY.Controls.Add(areaControls.tableSettingsY);
		areaControls.dropDownListEnabledX.Width = width;
		areaControls.dropDownListEnabledY.Width = width;
		ChartToolPartBase.AddProperty(areaControls.tableEnabledX, GlobalResources.Enabled, areaControls.dropDownListEnabledX);
		areaControls.tableEnabledX.Rows[0].Cells[0].Style[HtmlTextWriterStyle.Width] = "173";
		ChartToolPartBase.AddProperty(areaControls.tableEnabledY, GlobalResources.Enabled, areaControls.dropDownListEnabledY);
		areaControls.tableEnabledY.Rows[0].Cells[0].Style[HtmlTextWriterStyle.Width] = "173";
		areaControls.textBoxTitleX.Width = width;
		areaControls.textBoxTitleY.Width = width;
		ChartToolPartBase.AddProperty(areaControls.tableSettingsX, GlobalResources.Title, areaControls.textBoxTitleX);
		ChartToolPartBase.AddProperty(areaControls.tableSettingsY, GlobalResources.Title, areaControls.textBoxTitleY);
		ChartToolPartBase.AddProperty(areaControls.tableSettingsX, GlobalResources.TitleFont, areaControls.fontPickerTitleX);
		ChartToolPartBase.AddProperty(areaControls.tableSettingsY, GlobalResources.TitleFont, areaControls.fontPickerTitleY);
		areaControls.dropDownListMajorTickMarkX.Width = width;
		areaControls.dropDownListMajorTickMarkY.Width = width;
		ChartToolPartBase.AddProperty(areaControls.tableSettingsX, GlobalResources.TickMarks, areaControls.dropDownListMajorTickMarkX);
		ChartToolPartBase.AddProperty(areaControls.tableSettingsY, GlobalResources.TickMarks, areaControls.dropDownListMajorTickMarkY);
		ChartToolPartBase.AddPropertyCheckBox(areaControls.tableSettingsX, GlobalResources.ShowAxisLabel, areaControls.checkBoxShowAxisLabelX);
		ChartToolPartBase.AddPropertyCheckBox(areaControls.tableSettingsY, GlobalResources.ShowAxisLabel, areaControls.checkBoxShowAxisLabelY);
		ChartToolPartBase.AddPropertyCheckBox(areaControls.tableSettingsX, GlobalResources.GridLines, areaControls.checkBoxMajorGridLineX);
		ChartToolPartBase.AddPropertyCheckBox(areaControls.tableSettingsY, GlobalResources.GridLines, areaControls.checkBoxMajorGridLineY);
		ChartToolPartBase.AddPropertyCheckBox(areaControls.tableSettingsX, GlobalResources.SideMargin, areaControls.checkBoxSideMarginX);
		ChartToolPartBase.AddPropertyCheckBox(areaControls.tableSettingsY, GlobalResources.SideMargin, areaControls.checkBoxSideMarginY);
		ChartToolPartBase.AddPropertyCheckBox(areaControls.tableSettingsX, GlobalResources.Interlaced, areaControls.checkBoxInterlacedX);
		ChartToolPartBase.AddPropertyCheckBox(areaControls.tableSettingsY, GlobalResources.Interlaced, areaControls.checkBoxInterlacedY);
		areaControls.dropDownListAxisName.Attributes["onchange"] = string.Format(CultureInfo.InvariantCulture, JavaScriptUtil.GetJScriptFunctionCallFormatString("ToggleAxesControlsVisibility", 5), areaControls.divX.ClientID, areaControls.divY.ClientID, areaControls.dropDownListAxisName.ClientID, GlobalResources.XAxis, GlobalResources.YAxis);
		areaControls.dropDownListEnabledX.Attributes["onchange"] = base.ChartWebPart.EditorPartPreview.GetAutoPreviewScriptCondition() + "{ " + base.ChartWebPart.EditorPartPreview.GetCallbackCommand("EnableAxisX", areaControls.Name, areaControls.dropDownListEnabledX) + " }else {" + OnAxesXEnableChangedScript(areaControls) + "}";
		areaControls.dropDownListEnabledY.Attributes["onchange"] = base.ChartWebPart.EditorPartPreview.GetAutoPreviewScriptCondition() + "{ " + base.ChartWebPart.EditorPartPreview.GetCallbackCommand("EnableAxisY", areaControls.Name, areaControls.dropDownListEnabledY) + " }else {" + OnAxesYEnableChangedScript(areaControls) + "}";
		string text = areaIndex.ToString(CultureInfo.InvariantCulture);
		areaControls.textBoxTitleX.Attributes["onblur"] = base.ChartWebPart.EditorPartPreview.GetCallbackCommand("ChartAreas." + text + ".ChartArea.AxisX.Title", areaControls.textBoxTitleX);
		areaControls.fontPickerTitleX.OnChangeJS = base.ChartWebPart.EditorPartPreview.GetCallbackCommand("AxisXTitleFont", areaControls.Name, areaControls.fontPickerTitleX);
		areaControls.dropDownListMajorTickMarkX.Attributes["onchange"] = base.ChartWebPart.EditorPartPreview.GetCallbackCommand("ChartAreas." + text + ".ChartArea.AxisX.MajorTickMark.Style", areaControls.dropDownListMajorTickMarkX);
		areaControls.checkBoxShowAxisLabelX.Attributes["onclick"] = base.ChartWebPart.EditorPartPreview.GetAutoPreviewScriptCondition() + "{ " + base.ChartWebPart.EditorPartPreview.GetCallbackCommand("ChartAreas." + text + ".ChartArea.AxisX.LabelStyle.Enabled", areaControls.Name, areaControls.checkBoxShowAxisLabelX) + "; }";
		areaControls.checkBoxMajorGridLineX.Attributes["onclick"] = base.ChartWebPart.EditorPartPreview.GetAutoPreviewScriptCondition() + "{ " + base.ChartWebPart.EditorPartPreview.GetCallbackCommand("ChartAreas." + text + ".ChartArea.AxisX.MajorGrid.Enabled", areaControls.Name, areaControls.checkBoxMajorGridLineX) + "; }";
		areaControls.checkBoxSideMarginX.Attributes["onclick"] = base.ChartWebPart.EditorPartPreview.GetAutoPreviewScriptCondition() + "{ " + base.ChartWebPart.EditorPartPreview.GetCallbackCommand("ChartAreas." + text + ".ChartArea.AxisX.Margin", areaControls.Name, areaControls.checkBoxSideMarginX) + "; }";
		areaControls.checkBoxInterlacedX.Attributes["onclick"] = base.ChartWebPart.EditorPartPreview.GetAutoPreviewScriptCondition() + "{ " + base.ChartWebPart.EditorPartPreview.GetCallbackCommand("ChartAreas." + text + ".ChartArea.AxisX.Interlaced", areaControls.Name, areaControls.checkBoxInterlacedX) + ";}";
		areaControls.textBoxTitleY.Attributes["onblur"] = base.ChartWebPart.EditorPartPreview.GetCallbackCommand("ChartAreas." + text + ".ChartArea.AxisY.Title", areaControls.textBoxTitleY);
		areaControls.fontPickerTitleY.OnChangeJS = base.ChartWebPart.EditorPartPreview.GetCallbackCommand("AxisYTitleFont", areaControls.Name, areaControls.fontPickerTitleY);
		areaControls.dropDownListMajorTickMarkY.Attributes["onchange"] = base.ChartWebPart.EditorPartPreview.GetCallbackCommand("ChartAreas." + text + ".ChartArea.AxisY.MajorTickMark.Style", areaControls.dropDownListMajorTickMarkY);
		areaControls.checkBoxShowAxisLabelY.Attributes["onclick"] = base.ChartWebPart.EditorPartPreview.GetAutoPreviewScriptCondition() + "{ " + base.ChartWebPart.EditorPartPreview.GetCallbackCommand("ChartAreas." + text + ".ChartArea.AxisY.LabelStyle.Enabled", areaControls.Name, areaControls.checkBoxShowAxisLabelY) + "; }";
		areaControls.checkBoxMajorGridLineY.Attributes["onclick"] = base.ChartWebPart.EditorPartPreview.GetAutoPreviewScriptCondition() + "{ " + base.ChartWebPart.EditorPartPreview.GetCallbackCommand("ChartAreas." + text + ".ChartArea.AxisY.MajorGrid.Enabled", areaControls.Name, areaControls.checkBoxMajorGridLineY) + "; }";
		areaControls.checkBoxSideMarginY.Attributes["onclick"] = base.ChartWebPart.EditorPartPreview.GetAutoPreviewScriptCondition() + "{ " + base.ChartWebPart.EditorPartPreview.GetCallbackCommand("ChartAreas." + text + ".ChartArea.AxisY.Margin", areaControls.Name, areaControls.checkBoxSideMarginY) + "; }";
		areaControls.checkBoxInterlacedY.Attributes["onclick"] = base.ChartWebPart.EditorPartPreview.GetAutoPreviewScriptCondition() + "{ " + base.ChartWebPart.EditorPartPreview.GetCallbackCommand("ChartAreas." + text + ".ChartArea.AxisY.Interlaced", areaControls.Name, areaControls.checkBoxInterlacedY) + ";}";
	}

	private void Create3DStyleControls(Panel panel, System.Web.UI.DataVisualization.Charting.Chart chart, int areaIndex, ChartAreaControls areaControls)
	{
		ChartArea chartArea = chart.ChartAreas[areaIndex];
		areaControls.textBoxRotationHorizontal.CssClass = "UserInput";
		areaControls.textBoxRotationVertical.CssClass = "UserInput";
		areaControls.textBoxPerspective.CssClass = "UserInput";
		areaControls.textBoxWallThickness.CssClass = "UserInput";
		Unit width = new Unit(150);
		Table table = new Table();
		ChartToolPartBase.AddPropertyCheckBox(table, GlobalResources.Enabled, areaControls.checkBox3DEnabled);
		panel.Controls.Add(table);
		areaControls.div3DSettings = new HtmlGenericControl();
		areaControls.div3DSettings.TagName = "div";
		table = new Table();
		areaControls.textBoxRotationHorizontal.Width = width;
		ChartToolPartBase.AddProperty(table, GlobalResources.RotationHorizontal, areaControls.textBoxRotationHorizontal);
		areaControls.textBoxRotationVertical.Width = width;
		ChartToolPartBase.AddProperty(table, GlobalResources.RotationVertical, areaControls.textBoxRotationVertical);
		areaControls.textBoxPerspective.Width = width;
		ChartToolPartBase.AddProperty(table, GlobalResources.Perspective, areaControls.textBoxPerspective);
		areaControls.textBoxWallThickness.Width = width;
		ChartToolPartBase.AddProperty(table, GlobalResources.WallThickness, areaControls.textBoxWallThickness);
		ChartToolPartBase.AddPropertyCheckBox(table, GlobalResources.RightAngle, areaControls.checkBoxRightAngle);
		ChartToolPartBase.AddPropertyCheckBox(table, GlobalResources.ClusteredSeries, areaControls.checkBoxClusteredSeries);
		areaControls.div3DSettings.Controls.Add(table);
		panel.Controls.Add(areaControls.div3DSettings);
		areaControls.checkBox3DEnabled.Checked = chartArea.Area3DStyle.Enable3D;
		areaControls.textBoxRotationHorizontal.Text = chartArea.Area3DStyle.Inclination.ToString(CultureInfo.InvariantCulture);
		areaControls.textBoxRotationVertical.Text = chartArea.Area3DStyle.Rotation.ToString(CultureInfo.InvariantCulture);
		areaControls.textBoxPerspective.Text = chartArea.Area3DStyle.Perspective.ToString(CultureInfo.InvariantCulture);
		areaControls.textBoxWallThickness.Text = chartArea.Area3DStyle.WallWidth.ToString(CultureInfo.InvariantCulture);
		areaControls.checkBoxRightAngle.Checked = chartArea.Area3DStyle.IsRightAngleAxes;
		areaControls.checkBoxClusteredSeries.Checked = chartArea.Area3DStyle.IsClustered;
		string text = areaIndex.ToString(CultureInfo.InvariantCulture);
		areaControls.checkBox3DEnabled.Attributes["onclick"] = base.ChartWebPart.EditorPartPreview.GetAutoPreviewScriptCondition() + "{ " + base.ChartWebPart.EditorPartPreview.GetCallbackCommand("3DEnabled", areaControls.Name, areaControls.checkBox3DEnabled) + "; }else " + On3DEnableChangedScript(areaControls);
		areaControls.textBoxRotationHorizontal.Attributes["onblur"] = base.ChartWebPart.EditorPartPreview.GetCallbackCommand("ChartAreas." + text + ".ChartArea.Area3DStyle.XAngle", areaControls.textBoxRotationHorizontal);
		areaControls.textBoxRotationVertical.Attributes["onblur"] = base.ChartWebPart.EditorPartPreview.GetCallbackCommand("ChartAreas." + text + ".ChartArea.Area3DStyle.YAngle", areaControls.textBoxRotationVertical);
		areaControls.textBoxPerspective.Attributes["onblur"] = base.ChartWebPart.EditorPartPreview.GetCallbackCommand("ChartAreas." + text + ".ChartArea.Area3DStyle.Perspective", areaControls.textBoxPerspective);
		areaControls.textBoxWallThickness.Attributes["onblur"] = base.ChartWebPart.EditorPartPreview.GetCallbackCommand("ChartAreas." + text + ".ChartArea.Area3DStyle.WallWidth", areaControls.textBoxWallThickness);
		areaControls.checkBoxRightAngle.Attributes["onclick"] = base.ChartWebPart.EditorPartPreview.GetCallbackCommand("ChartAreas." + text + ".ChartArea.Area3DStyle.RightAngleAxes", areaControls.Name, areaControls.checkBoxRightAngle);
		areaControls.checkBoxClusteredSeries.Attributes["onclick"] = base.ChartWebPart.EditorPartPreview.GetCallbackCommand("ChartAreas." + text + ".ChartArea.Area3DStyle.Clustered", areaControls.Name, areaControls.checkBoxClusteredSeries);
	}

	private string On3DEnableChangedScript(ChartAreaControls areaControls)
	{
		EnsureChildControls();
		return string.Format(CultureInfo.InvariantCulture, JavaScriptUtil.GetJScriptFunctionCallFormatString("On3DEnableChanged", 6), areaControls.checkBox3DEnabled.ClientID, areaControls.textBoxRotationHorizontal.ClientID, areaControls.textBoxRotationVertical.ClientID, areaControls.textBoxPerspective.ClientID, areaControls.textBoxWallThickness.ClientID, areaControls.div3DSettings.ClientID);
	}

	internal string OnCallback3DEnableChangedScript(string chartArea)
	{
		EnsureChildControls();
		ChartAreaControls areaControls = GetAreaControls(chartArea);
		return ChartToolPartBase.ToggleCheckBoxScript(areaControls.checkBox3DEnabled.ClientID) + On3DEnableChangedScript(areaControls);
	}

	internal string OnCallbackRightAngleScript(string chartArea)
	{
		EnsureChildControls();
		ChartAreaControls areaControls = GetAreaControls(chartArea);
		return ChartToolPartBase.ToggleCheckBoxScript(areaControls.checkBoxRightAngle.ClientID);
	}

	internal string OnCallbackClusteredSeriesScript(string chartArea)
	{
		EnsureChildControls();
		ChartAreaControls areaControls = GetAreaControls(chartArea);
		return ChartToolPartBase.ToggleCheckBoxScript(areaControls.checkBoxClusteredSeries.ClientID);
	}

	internal string OnCallbackShowAxisLabelChangedScript(bool isAxisX, string areaName)
	{
		ChartAreaControls areaControls = GetAreaControls(areaName);
		return OnCallbackShowAxisLabelChangedScript(isAxisX, areaControls.checkBoxShowAxisLabelX, areaControls.checkBoxShowAxisLabelY);
	}

	private string OnCallbackShowAxisLabelChangedScript(bool isAxisX, CheckBox checkBoxShowAxisLabelX, CheckBox checkBoxShowAxisLabelY)
	{
		EnsureChildControls();
		if (isAxisX)
		{
			return ChartToolPartBase.ToggleCheckBoxScript(checkBoxShowAxisLabelX.ClientID);
		}
		return ChartToolPartBase.ToggleCheckBoxScript(checkBoxShowAxisLabelY.ClientID);
	}

	internal string OnCallbackMajorGridLineLabelChangedScript(bool isAxisX, string areaName)
	{
		ChartAreaControls areaControls = GetAreaControls(areaName);
		return OnCallbackMajorGridLineLabelChangedScript(isAxisX, areaControls.checkBoxMajorGridLineX, areaControls.checkBoxMajorGridLineY);
	}

	private string OnCallbackMajorGridLineLabelChangedScript(bool isAxisX, CheckBox checkBoxMajorGridLineX, CheckBox checkBoxMajorGridLineY)
	{
		EnsureChildControls();
		if (isAxisX)
		{
			return ChartToolPartBase.ToggleCheckBoxScript(checkBoxMajorGridLineX.ClientID);
		}
		return ChartToolPartBase.ToggleCheckBoxScript(checkBoxMajorGridLineY.ClientID);
	}

	internal string OnCallbackSideMarginChangedScript(bool isAxisX, string areaName)
	{
		ChartAreaControls areaControls = GetAreaControls(areaName);
		return OnCallbackSideMarginChangedScript(isAxisX, areaControls.checkBoxSideMarginX, areaControls.checkBoxSideMarginY);
	}

	private string OnCallbackSideMarginChangedScript(bool isAxisX, CheckBox checkBoxSideMarginX, CheckBox checkBoxSideMarginY)
	{
		EnsureChildControls();
		if (isAxisX)
		{
			return ChartToolPartBase.ToggleCheckBoxScript(checkBoxSideMarginX.ClientID);
		}
		return ChartToolPartBase.ToggleCheckBoxScript(checkBoxSideMarginY.ClientID);
	}

	internal string OnCallbackInterlacedChangedScript(bool isAxisX, string areaName)
	{
		ChartAreaControls areaControls = GetAreaControls(areaName);
		return OnCallbackInterlacedChangedScript(isAxisX, areaControls.checkBoxInterlacedX, areaControls.checkBoxInterlacedY);
	}

	private string OnCallbackInterlacedChangedScript(bool isAxisX, CheckBox checkBoxInterlacedX, CheckBox checkBoxInterlacedY)
	{
		EnsureChildControls();
		if (isAxisX)
		{
			return ChartToolPartBase.ToggleCheckBoxScript(checkBoxInterlacedX.ClientID);
		}
		return ChartToolPartBase.ToggleCheckBoxScript(checkBoxInterlacedY.ClientID);
	}

	internal string OnAxesXEnableChangedScript(string areaName)
	{
		return OnAxesXEnableChangedScript(GetAreaControls(areaName));
	}

	private static string OnAxesXEnableChangedScript(ChartAreaControls axesControls)
	{
		return OnAxesEnableChangedScript(axesControls.dropDownListEnabledX.ClientID, axesControls.divSettingsX.ClientID, axesControls.dropDownListMajorTickMarkX.ClientID, axesControls.textBoxTitleX.ClientID, axesControls.fontPickerTitleX.ClientID + "_Name", axesControls.fontPickerTitleX.ClientID + "_Size");
	}

	internal string OnAxesYEnableChangedScript(string areaName)
	{
		return OnAxesYEnableChangedScript(GetAreaControls(areaName));
	}

	private static string OnAxesYEnableChangedScript(ChartAreaControls axesControls)
	{
		return OnAxesEnableChangedScript(axesControls.dropDownListEnabledY.ClientID, axesControls.divSettingsY.ClientID, axesControls.dropDownListMajorTickMarkY.ClientID, axesControls.textBoxTitleY.ClientID, axesControls.fontPickerTitleX.ClientID + "_Name", axesControls.fontPickerTitleX.ClientID + "_Size");
	}

	private static string OnAxesEnableChangedScript(string dropDownListID, string divID, string dropDownListTickMarkID, string textBoxTitleID, string texBoxtFontID, string buttontFontID)
	{
		return "OnAxisEnableChanged('" + dropDownListID + "', '" + divID + "', '" + dropDownListTickMarkID + "', '" + textBoxTitleID + "', '" + texBoxtFontID + "', '" + buttontFontID + "');";
	}

	private static void EnableControlsX(Axis currentAxis, ChartAreaControls axesControls)
	{
		bool flag = ((currentAxis != null && currentAxis.Enabled != AxisEnabled.False) ? true : false);
		TextBox textBoxTitleX = axesControls.textBoxTitleX;
		bool flag3;
		bool enabled = (axesControls.dropDownListMajorTickMarkX.Enabled = (flag3 = flag));
		textBoxTitleX.Enabled = enabled;
		if (currentAxis != null)
		{
			flag3 &= !string.IsNullOrEmpty(currentAxis.Title);
		}
		axesControls.divSettingsX.Disabled = !flag;
	}

	private static void EnableControlsY(Axis currentAxis, ChartAreaControls axesControls)
	{
		bool flag = true;
		flag = ((currentAxis != null && currentAxis.Enabled != AxisEnabled.False) ? true : false);
		TextBox textBoxTitleY = axesControls.textBoxTitleY;
		bool flag3;
		bool enabled = (axesControls.dropDownListMajorTickMarkY.Enabled = (flag3 = flag));
		textBoxTitleY.Enabled = enabled;
		if (currentAxis != null)
		{
			flag3 &= !string.IsNullOrEmpty(currentAxis.Title);
		}
		axesControls.divSettingsY.Disabled = !flag;
	}

	public override void SyncChanges()
	{
	}

	public override bool ApplyChanges()
	{
		ApplyChanges(base.ChartWebPart.Chart);
		return true;
	}

	internal void ApplyChanges(System.Web.UI.DataVisualization.Charting.Chart chart)
	{
		foreach (ChartArea chartArea in chart.ChartAreas)
		{
			ApplyChanges(chartArea, GetAreaControls(chartArea.Name));
		}
	}

	private static void ApplyChanges(ChartArea area, ChartAreaControls areaControls)
	{
		ApplyAxesChanges(area, areaControls);
		Apply3DChanges(area, areaControls);
	}

	private static void Apply3DChanges(ChartArea area, ChartAreaControls areaControls)
	{
		area.Area3DStyle.Enable3D = areaControls.checkBox3DEnabled.Checked;
		try
		{
			int val = int.Parse(areaControls.textBoxRotationHorizontal.Text, CultureInfo.InvariantCulture);
			area.Area3DStyle.Inclination = Math.Max(Math.Min(90, val), -90);
			areaControls.textBoxRotationHorizontal.Text = area.Area3DStyle.Inclination.ToString(CultureInfo.InvariantCulture);
		}
		catch
		{
			ChartToolPartBase.SetDefaultValue(area.Area3DStyle, "XAngle", areaControls.textBoxRotationHorizontal);
		}
		try
		{
			int val2 = int.Parse(areaControls.textBoxRotationVertical.Text, CultureInfo.InvariantCulture);
			area.Area3DStyle.Rotation = Math.Max(Math.Min(180, val2), -180);
			areaControls.textBoxRotationVertical.Text = area.Area3DStyle.Rotation.ToString(CultureInfo.InvariantCulture);
		}
		catch
		{
			ChartToolPartBase.SetDefaultValue(area.Area3DStyle, "YAngle", areaControls.textBoxRotationVertical);
		}
		try
		{
			int val3 = int.Parse(areaControls.textBoxPerspective.Text, CultureInfo.InvariantCulture);
			area.Area3DStyle.Perspective = Math.Max(Math.Min(100, val3), 0);
			areaControls.textBoxPerspective.Text = area.Area3DStyle.Perspective.ToString(CultureInfo.InvariantCulture);
		}
		catch
		{
			ChartToolPartBase.SetDefaultValue(area.Area3DStyle, "Perspective", areaControls.textBoxPerspective);
		}
		try
		{
			int val4 = int.Parse(areaControls.textBoxWallThickness.Text, CultureInfo.InvariantCulture);
			area.Area3DStyle.WallWidth = Math.Max(Math.Min(30, val4), 0);
			areaControls.textBoxWallThickness.Text = area.Area3DStyle.WallWidth.ToString(CultureInfo.InvariantCulture);
		}
		catch
		{
			ChartToolPartBase.SetDefaultValue(area.Area3DStyle, "WallWidth", areaControls.textBoxWallThickness);
		}
		area.Area3DStyle.IsRightAngleAxes = areaControls.checkBoxRightAngle.Checked;
		area.Area3DStyle.IsClustered = areaControls.checkBoxClusteredSeries.Checked;
	}

	private static void ApplyAxesChanges(ChartArea area, ChartAreaControls areaControls)
	{
		Axis axisX = area.AxisX;
		if (axisX != null)
		{
			axisX.Enabled = (AxisEnabled)Enum.Parse(typeof(AxisEnabled), areaControls.dropDownListEnabledX.SelectedValue);
			axisX.Title = areaControls.textBoxTitleX.Text;
			axisX.TitleFont = areaControls.fontPickerTitleX.SelectedFont;
			axisX.LabelStyle.Enabled = areaControls.checkBoxShowAxisLabelX.Checked;
			axisX.IsMarginVisible = areaControls.checkBoxSideMarginX.Checked;
			axisX.IsInterlaced = areaControls.checkBoxInterlacedX.Checked;
			axisX.MajorGrid.Enabled = areaControls.checkBoxMajorGridLineX.Checked;
			axisX.MajorTickMark.TickMarkStyle = (TickMarkStyle)Enum.Parse(typeof(TickMarkStyle), areaControls.dropDownListMajorTickMarkX.SelectedValue);
		}
		Axis axisY = area.AxisY;
		if (axisY != null)
		{
			axisY.Enabled = (AxisEnabled)Enum.Parse(typeof(AxisEnabled), areaControls.dropDownListEnabledY.SelectedValue);
			axisY.Title = areaControls.textBoxTitleY.Text;
			axisY.TitleFont = areaControls.fontPickerTitleY.SelectedFont;
			axisY.LabelStyle.Enabled = areaControls.checkBoxShowAxisLabelY.Checked;
			axisY.IsMarginVisible = areaControls.checkBoxSideMarginY.Checked;
			axisY.IsInterlaced = areaControls.checkBoxInterlacedY.Checked;
			axisY.MajorGrid.Enabled = areaControls.checkBoxMajorGridLineY.Checked;
			axisY.MajorTickMark.TickMarkStyle = (TickMarkStyle)Enum.Parse(typeof(TickMarkStyle), areaControls.dropDownListMajorTickMarkY.SelectedValue);
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		EnableControls(base.ChartWebPart.EditorPartPreview.ChartPreview);
		base.OnPreRender(e);
	}

	public override void RenderControl(HtmlTextWriter writer)
	{
		ToggleVisibility(base.ChartWebPart.EditorPartPreview.ChartPreview);
		EnableControls(base.ChartWebPart.EditorPartPreview.ChartPreview);
		base.RenderControl(writer);
	}

	private void ToggleVisibility(System.Web.UI.DataVisualization.Charting.Chart chart)
	{
		foreach (ChartArea chartArea in chart.ChartAreas)
		{
			ToggleVisibility(chartArea);
		}
	}

	private void ToggleVisibility(ChartArea area)
	{
		ChartAreaControls areaControls = GetAreaControls(area.Name);
		ToggleVisibility(areaControls);
	}

	private void ToggleVisibility(ChartAreaControls areaControls)
	{
		if (dropDownListChartArea.SelectedValue == areaControls.Name)
		{
			areaControls.divChartArea.Style[HtmlTextWriterStyle.Display] = "block";
		}
		else
		{
			areaControls.divChartArea.Style[HtmlTextWriterStyle.Display] = "none";
		}
		string value;
		string value2;
		if (areaControls.dropDownListAxisName.SelectedValue == GlobalResources.XAxis)
		{
			value = "block";
			value2 = "none";
		}
		else
		{
			value = "none";
			value2 = "block";
		}
		areaControls.divX.Style[HtmlTextWriterStyle.Display] = value;
		areaControls.divY.Style[HtmlTextWriterStyle.Display] = value2;
	}

	private void EnableControls(System.Web.UI.DataVisualization.Charting.Chart chart)
	{
		foreach (ChartArea chartArea in chart.ChartAreas)
		{
			EnableControls(chartArea);
		}
	}

	private void EnableControls(ChartArea area)
	{
		ChartAreaControls areaControls = GetAreaControls(area.Name);
		EnableAxesControls(area, areaControls);
		Enable3DControls(area, areaControls);
	}

	private static void EnableAxesControls(ChartArea area, ChartAreaControls areaControls)
	{
		EnableControlsX(area.AxisX, areaControls);
		EnableControlsY(area.AxisY, areaControls);
	}

	private static void Enable3DControls(ChartArea area, ChartAreaControls areaControls)
	{
		bool flag = true;
		if (!area.Area3DStyle.Enable3D)
		{
			flag = false;
		}
		areaControls.div3DSettings.Disabled = !flag;
		TextBox textBoxRotationHorizontal = areaControls.textBoxRotationHorizontal;
		TextBox textBoxRotationVertical = areaControls.textBoxRotationVertical;
		TextBox textBoxPerspective = areaControls.textBoxPerspective;
		bool flag2 = (areaControls.textBoxWallThickness.Enabled = flag);
		bool flag4 = (textBoxPerspective.Enabled = flag2);
		bool enabled = (textBoxRotationVertical.Enabled = flag4);
		textBoxRotationHorizontal.Enabled = enabled;
	}

	private ChartAreaControls GetAreaControls(string areaName)
	{
		foreach (ChartAreaControls item in areaControlsCollection)
		{
			if (item.Name == areaName)
			{
				return item;
			}
		}
		return null;
	}

	private string OnChartAreaChangedJavaScriptCode()
	{
		string text = "var comboBox = document.getElementById('" + dropDownListChartArea.ClientID + "');";
		text += "var selectedChartArea = comboBox.options[comboBox.selectedIndex].value;";
		text = text + "var divs = '" + GetChartAreaDivClientIDs() + "';";
		text = text + "var split = divs.split('" + separator + "');";
		text += "for ( var i = 0; i < split.length; i++)";
		text += "{";
		text += "var divIDSplit = split[i].split('_');";
		text += "var divID = divIDSplit[divIDSplit.length-1];";
		text += "if(divID == selectedChartArea)";
		text += "document.getElementById(split[i]).style.display = 'block';";
		text += " else ";
		text += "document.getElementById(split[i]).style.display = 'none';";
		return text + "}";
	}

	private string GetChartAreaDivClientIDs()
	{
		string text = "";
		checked
		{
			for (int i = 0; i < areaControlsCollection.Count; i++)
			{
				text += areaControlsCollection[i].divChartArea.ClientID;
				if (i < areaControlsCollection.Count - 1)
				{
					text += separator;
				}
			}
			return text;
		}
	}
}
