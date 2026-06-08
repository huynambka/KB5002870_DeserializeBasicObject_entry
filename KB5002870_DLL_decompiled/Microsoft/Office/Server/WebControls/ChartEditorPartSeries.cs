using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.DataVisualization.Charting;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Server.Internal.Charting.UI.WebControls;
using Microsoft.Office.Server.Internal.Charting.UI.WebControls.Resources;
using Microsoft.Office.Server.Internal.Charting.WebParts.Resources;

namespace Microsoft.Office.Server.WebControls;

internal class ChartEditorPartSeries : ChartToolPartBase
{
	private class SeriesControls
	{
		public string Name = "";

		public HtmlGenericControl divSeries = new HtmlGenericControl();

		public DropDownList dropDownListType = new DropDownList();

		public DropDownList dropDownListChartAreaName = new DropDownList();

		public HtmlGenericControl divColor = new HtmlGenericControl();

		public ColorPicker colorPickerSeries = new ColorPicker();

		public HtmlGenericControl divPalette = new HtmlGenericControl();

		public DropDownList drowDownListPaletteSeries = new DropDownList();

		public HtmlGenericControl divAxisType = new HtmlGenericControl();

		public DropDownList dropDownListXAxisType = new DropDownList();

		public DropDownList dropDownListYAxisType = new DropDownList();

		public HtmlGenericControl divBorderWidth = new HtmlGenericControl();

		public TextBox textBoxBorderWidth = new TextBox();
	}

	private DropDownList dropDownListSeries;

	private List<SeriesControls> seriesControlsCollection = new List<SeriesControls>();

	private string separator = "#~&";

	public ChartEditorPartSeries()
	{
		Title = GlobalResources.Series;
		ChromeState = PartChromeState.Normal;
	}

	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		dropDownListSeries = new DropDownList();
		dropDownListSeries.CssClass = "UserInput";
		dropDownListSeries.Items.Clear();
		Table table = new Table();
		Unit width = new Unit(150);
		dropDownListSeries.Width = width;
		ChartToolPartBase.AddProperty(table, GlobalResources.Series, dropDownListSeries);
		table.Rows[0].Cells[0].Style[HtmlTextWriterStyle.Width] = "173";
		Controls.Add(table);
		foreach (Series item in base.ChartWebPart.EditorPartPreview.ChartPreview.Series)
		{
			dropDownListSeries.Items.Add(item.Name);
		}
		for (int i = 0; i < base.ChartWebPart.EditorPartPreview.ChartPreview.Series.Count; i = checked(i + 1))
		{
			CreateSeriesControls(base.ChartWebPart.EditorPartPreview.ChartPreview, i);
		}
		dropDownListSeries.Attributes["onchange"] = OnSeriesChangedJavaScriptCode();
	}

	private void CreateSeriesControls(System.Web.UI.DataVisualization.Charting.Chart chart, int seriesIndex)
	{
		SeriesControls seriesControls = new SeriesControls();
		seriesControlsCollection.Add(seriesControls);
		seriesControls.Name = chart.Series[seriesIndex].Name;
		seriesControls.divSeries.ID = chart.Series[seriesIndex].Name;
		seriesControls.divSeries.TagName = "div";
		Controls.Add(seriesControls.divSeries);
		CreateSeriesControls(chart, seriesIndex, seriesControls);
	}

	private void CreateSeriesControls(System.Web.UI.DataVisualization.Charting.Chart chart, int seriesIndex, SeriesControls seriesControls)
	{
		Series series = chart.Series[seriesIndex];
		seriesControls.dropDownListType.CssClass = "UserInput";
		seriesControls.dropDownListChartAreaName.CssClass = "UserInput";
		seriesControls.colorPickerSeries.CssClass = "UserInput";
		seriesControls.drowDownListPaletteSeries.CssClass = "UserInput";
		seriesControls.dropDownListXAxisType.CssClass = "UserInput";
		seriesControls.dropDownListYAxisType.CssClass = "UserInput";
		seriesControls.textBoxBorderWidth.CssClass = "UserInput";
		seriesControls.colorPickerSeries.ResourcePath = ChartToolPartBase.GetControlsResourcePath();
		seriesControls.colorPickerSeries.StyleSheet = ChartToolPartBase.GetStyleSheetFileName();
		seriesControls.colorPickerSeries.CssClass = "UserInput";
		seriesControls.dropDownListType.Items.Clear();
		foreach (SeriesChartType value in Enum.GetValues(typeof(SeriesChartType)))
		{
			switch (value)
			{
			case SeriesChartType.Renko:
			case SeriesChartType.ThreeLineBreak:
			case SeriesChartType.Kagi:
			case SeriesChartType.PointAndFigure:
				continue;
			}
			seriesControls.dropDownListType.Items.Add(value.ToString());
		}
		foreach (ChartArea chartArea in chart.ChartAreas)
		{
			seriesControls.dropDownListChartAreaName.Items.Add(chartArea.Name);
		}
		seriesControls.dropDownListXAxisType.Items.Add(new ListItem(GlobalResources.AxisTypePrimary, AxisType.Primary.ToString()));
		seriesControls.dropDownListXAxisType.Items.Add(new ListItem(GlobalResources.AxisTypeSecondary, AxisType.Secondary.ToString()));
		seriesControls.dropDownListYAxisType.Items.Add(new ListItem(GlobalResources.AxisTypePrimary, AxisType.Primary.ToString()));
		seriesControls.dropDownListYAxisType.Items.Add(new ListItem(GlobalResources.AxisTypeSecondary, AxisType.Secondary.ToString()));
		seriesControls.dropDownListType.SelectedValue = series.ChartType.ToString();
		seriesControls.dropDownListChartAreaName.SelectedValue = series.ChartArea;
		seriesControls.colorPickerSeries.Color = series.Color;
		foreach (ChartColorPalette value2 in Enum.GetValues(typeof(ChartColorPalette)))
		{
			seriesControls.drowDownListPaletteSeries.Items.Add(new ListItem(Resources.ResourceManager.GetString(value2.ToString()), value2.ToString()));
		}
		seriesControls.drowDownListPaletteSeries.SelectedValue = series.Palette.ToString();
		seriesControls.dropDownListXAxisType.SelectedValue = series.XAxisType.ToString();
		seriesControls.dropDownListYAxisType.SelectedValue = series.YAxisType.ToString();
		seriesControls.textBoxBorderWidth.Text = series.BorderWidth.ToString(CultureInfo.InvariantCulture);
		Unit unit = new Unit(150);
		Table table = new Table();
		seriesControls.dropDownListType.Width = unit;
		ChartToolPartBase.AddProperty(table, GlobalResources.SeriesType, seriesControls.dropDownListType);
		seriesControls.dropDownListChartAreaName.Width = unit;
		ChartToolPartBase.AddProperty(table, GlobalResources.SeriesChartArea, seriesControls.dropDownListChartAreaName);
		seriesControls.divSeries.Controls.Add(table);
		seriesControls.divSeries.Controls.Add(seriesControls.divColor);
		table.Rows[0].Cells[0].Style[HtmlTextWriterStyle.Width] = "173";
		table = new Table();
		seriesControls.divColor.Controls.Add(table);
		seriesControls.colorPickerSeries.TextBoxWidth = unit;
		ChartToolPartBase.AddProperty(table, GlobalResources.SeriesColor, seriesControls.colorPickerSeries);
		seriesControls.divSeries.Controls.Add(seriesControls.divPalette);
		table = new Table();
		seriesControls.divPalette.Controls.Add(table);
		seriesControls.drowDownListPaletteSeries.Width = unit;
		ChartToolPartBase.AddProperty(table, GlobalResources.SeriesPalette, seriesControls.drowDownListPaletteSeries);
		seriesControls.divSeries.Controls.Add(seriesControls.divAxisType);
		table.Rows[0].Cells[0].Style[HtmlTextWriterStyle.Width] = "173";
		table = new Table();
		seriesControls.divAxisType.Controls.Add(table);
		seriesControls.dropDownListXAxisType.Width = unit;
		ChartToolPartBase.AddProperty(table, GlobalResources.XAxisType, seriesControls.dropDownListXAxisType);
		seriesControls.dropDownListYAxisType.Width = unit;
		ChartToolPartBase.AddProperty(table, GlobalResources.YAxisType, seriesControls.dropDownListYAxisType);
		seriesControls.divSeries.Controls.Add(seriesControls.divBorderWidth);
		table.Rows[0].Cells[0].Style[HtmlTextWriterStyle.Width] = "173";
		table = new Table();
		seriesControls.divBorderWidth.Controls.Add(table);
		seriesControls.textBoxBorderWidth.Width = unit;
		ChartToolPartBase.AddProperty(table, GlobalResources.SeriesBorderWidth, seriesControls.textBoxBorderWidth);
		table.Rows[0].Cells[0].Style[HtmlTextWriterStyle.Width] = "173";
		string text = seriesIndex.ToString(CultureInfo.InvariantCulture);
		seriesControls.dropDownListType.Attributes["onchange"] = base.ChartWebPart.EditorPartPreview.GetAutoPreviewScriptCondition() + "{ " + base.ChartWebPart.EditorPartPreview.GetCallbackCommand("Series." + text + ".Series.Type", seriesControls.Name, seriesControls.dropDownListType) + " }else {" + OnSeriesTypeChangedScript(seriesControls) + "}";
		seriesControls.dropDownListChartAreaName.Attributes["onchange"] = base.ChartWebPart.EditorPartPreview.GetAutoPreviewScriptCondition() + "{ " + base.ChartWebPart.EditorPartPreview.GetCallbackCommand("Series." + text + ".Series.ChartArea", seriesControls.dropDownListChartAreaName) + " }";
		seriesControls.dropDownListXAxisType.Attributes["onchange"] = base.ChartWebPart.EditorPartPreview.GetAutoPreviewScriptCondition() + "{ " + base.ChartWebPart.EditorPartPreview.GetCallbackCommand("Series." + text + ".Series.XAxisType", seriesControls.dropDownListXAxisType) + " }";
		seriesControls.dropDownListYAxisType.Attributes["onchange"] = base.ChartWebPart.EditorPartPreview.GetAutoPreviewScriptCondition() + "{ " + base.ChartWebPart.EditorPartPreview.GetCallbackCommand("Series." + text + ".Series.YAxisType", seriesControls.dropDownListYAxisType) + " }";
		seriesControls.colorPickerSeries.OnTextBoxColorChanged = base.ChartWebPart.EditorPartPreview.GetCallbackCommand("Series." + text + ".Series.Color", seriesControls.colorPickerSeries.TextBoxControl);
		seriesControls.drowDownListPaletteSeries.Attributes["onchange"] = base.ChartWebPart.EditorPartPreview.GetAutoPreviewScriptCondition() + "{ " + base.ChartWebPart.EditorPartPreview.GetCallbackCommand("Series." + text + ".Series.Palette", seriesControls.drowDownListPaletteSeries) + " }";
		string callbackCommand = base.ChartWebPart.EditorPartPreview.GetCallbackCommand("Series." + text + ".Series.BorderWidth", seriesControls.textBoxBorderWidth);
		seriesControls.textBoxBorderWidth.Attributes["onchange"] = callbackCommand;
		seriesControls.textBoxBorderWidth.Attributes["onkeydown"] = "if (event.keyCode == 13)" + callbackCommand;
		seriesControls.textBoxBorderWidth.Attributes["onblur"] = callbackCommand;
	}

	internal string OnCallbackSeriesTypeChangedScript(string seriesName)
	{
		SeriesControls seriesControls = GetSeriesControls(seriesName);
		return OnSeriesTypeChangedScript(seriesControls);
	}

	private static string OnSeriesTypeChangedScript(SeriesControls seriesControls)
	{
		string text = "var comboBox = document.getElementById('" + seriesControls.dropDownListType.ClientID + "');";
		text += "var selectedSeriesType = comboBox.options[comboBox.selectedIndex].value;";
		text = text + "var divAxisType = document.getElementById('" + seriesControls.divAxisType.ClientID + "');";
		text = text + "var divBorderWidth = document.getElementById('" + seriesControls.divBorderWidth.ClientID + "');";
		text = text + "var divColor = document.getElementById('" + seriesControls.divColor.ClientID + "');";
		text = text + "var divPalette = document.getElementById('" + seriesControls.divPalette.ClientID + "');";
		text = text + "var  textBoxColor =  document.getElementById('" + seriesControls.colorPickerSeries.TextBoxControl.ClientID + "');";
		text = text + "var  combBoxPalette =  document.getElementById('" + seriesControls.drowDownListPaletteSeries.ClientID + "');";
		text += "if( selectedSeriesType == 'Doughnut' || ";
		text += "selectedSeriesType == 'Funnel' || ";
		text += "selectedSeriesType == 'Pie' || ";
		text += "selectedSeriesType == 'Polar' || ";
		text += "selectedSeriesType == 'Pyramid' || ";
		text += "selectedSeriesType == 'Rose' || ";
		text += "selectedSeriesType == 'Radar' ";
		text += ")";
		text += "{";
		text += "divAxisType.style.display = 'none';";
		text += "divColor.style.display = 'none';";
		text += "divPalette.style.display = 'block';";
		text += "}";
		text += " else ";
		text += "{";
		text += "divAxisType.style.display = 'block';";
		text += "divColor.style.display = 'block';";
		text += "divPalette.style.display = 'none';";
		text += "}";
		text += "if( selectedSeriesType == 'Doughnut' || ";
		text += "selectedSeriesType == 'Funnel' || ";
		text += "selectedSeriesType == 'Pie' || ";
		text += "selectedSeriesType == 'Pyramid' ";
		text += ")";
		text += "textBoxColor.value = '';";
		text += " else ";
		text += "combBoxPalette.value = 'None';";
		text += "if( selectedSeriesType == 'Line' ||";
		text += "selectedSeriesType == 'FastLine' || ";
		text += "selectedSeriesType == 'Spline' ";
		text += ")";
		text += "divBorderWidth.style.display = 'block';";
		text += " else ";
		return text + "divBorderWidth.style.display = 'none';";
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
		foreach (Series item in chart.Series)
		{
			ApplyChanges(item, GetSeriesControls(item.Name));
		}
	}

	private static void ApplyChanges(Series series, SeriesControls seriesControls)
	{
		series.ChartType = (SeriesChartType)Enum.Parse(typeof(SeriesChartType), seriesControls.dropDownListType.SelectedValue);
		series.ChartArea = seriesControls.dropDownListChartAreaName.SelectedValue;
		series.Color = seriesControls.colorPickerSeries.Color;
		series.Palette = (ChartColorPalette)Enum.Parse(typeof(ChartColorPalette), seriesControls.drowDownListPaletteSeries.SelectedValue);
		series.XAxisType = (AxisType)Enum.Parse(typeof(AxisType), seriesControls.dropDownListXAxisType.SelectedValue);
		series.YAxisType = (AxisType)Enum.Parse(typeof(AxisType), seriesControls.dropDownListYAxisType.SelectedValue);
		AdjustSeriesPalette(series);
		try
		{
			int val = int.Parse(seriesControls.textBoxBorderWidth.Text, CultureInfo.InvariantCulture);
			series.BorderWidth = Math.Max(val, 0);
			seriesControls.textBoxBorderWidth.Text = series.BorderWidth.ToString(CultureInfo.InvariantCulture);
		}
		catch
		{
			ChartToolPartBase.SetDefaultValue(series, "BorderWidth", seriesControls.textBoxBorderWidth);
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
		foreach (Series item in chart.Series)
		{
			ToggleVisibility(item);
		}
	}

	private void ToggleVisibility(Series series)
	{
		SeriesControls seriesControls = GetSeriesControls(series.Name);
		ToggleVisibility(series, seriesControls);
	}

	internal static void AdjustSeriesPalette(Series series)
	{
		if (series.ChartType == SeriesChartType.Doughnut || series.ChartType == SeriesChartType.Funnel || series.ChartType == SeriesChartType.Pie || series.ChartType == SeriesChartType.Pyramid)
		{
			series.Color = Color.Empty;
		}
		else
		{
			series.Palette = ChartColorPalette.None;
		}
	}

	private void ToggleVisibility(Series series, SeriesControls seriesControls)
	{
		if (dropDownListSeries.SelectedValue == seriesControls.Name)
		{
			seriesControls.divSeries.Style[HtmlTextWriterStyle.Display] = "block";
		}
		else
		{
			seriesControls.divSeries.Style[HtmlTextWriterStyle.Display] = "none";
		}
		if (series.ChartType == SeriesChartType.Doughnut || series.ChartType == SeriesChartType.Funnel || series.ChartType == SeriesChartType.Pie || series.ChartType == SeriesChartType.Polar || series.ChartType == SeriesChartType.Pyramid || series.ChartType == SeriesChartType.Radar)
		{
			seriesControls.divAxisType.Style[HtmlTextWriterStyle.Display] = "none";
			seriesControls.divColor.Style[HtmlTextWriterStyle.Display] = "none";
			seriesControls.divPalette.Style[HtmlTextWriterStyle.Display] = "block";
		}
		else
		{
			seriesControls.divAxisType.Style[HtmlTextWriterStyle.Display] = "block";
			seriesControls.divColor.Style[HtmlTextWriterStyle.Display] = "block";
			seriesControls.divPalette.Style[HtmlTextWriterStyle.Display] = "none";
		}
		if (series.ChartType == SeriesChartType.Line || series.ChartType == SeriesChartType.FastLine || series.ChartType == SeriesChartType.Spline)
		{
			seriesControls.divBorderWidth.Style[HtmlTextWriterStyle.Display] = "block";
		}
		else
		{
			seriesControls.divBorderWidth.Style[HtmlTextWriterStyle.Display] = "none";
		}
	}

	private void EnableControls(System.Web.UI.DataVisualization.Charting.Chart chart)
	{
		foreach (Series item in chart.Series)
		{
			EnableControls(item);
		}
	}

	private void EnableControls(Series series)
	{
		GetSeriesControls(series.Name);
	}

	private SeriesControls GetSeriesControls(string seriesName)
	{
		foreach (SeriesControls item in seriesControlsCollection)
		{
			if (item.Name == seriesName)
			{
				return item;
			}
		}
		return null;
	}

	private string OnSeriesChangedJavaScriptCode()
	{
		string text = "var comboBox = document.getElementById('" + dropDownListSeries.ClientID + "');";
		text += "var selectedSeries = comboBox.options[comboBox.selectedIndex].value;";
		text = text + "var divs = '" + GetSeriesDivClientIDs() + "';";
		text = text + "var split = divs.split('" + separator + "');";
		text += "for ( var i = 0; i < split.length; i++)";
		text += "{";
		text += "var divIDSplit = split[i].split('_');";
		text += "var divID = divIDSplit[divIDSplit.length-1];";
		text += "if(divID == selectedSeries)";
		text += "document.getElementById(split[i]).style.display = 'block';";
		text += " else ";
		text += "document.getElementById(split[i]).style.display = 'none';";
		return text + "}";
	}

	private string GetSeriesDivClientIDs()
	{
		string text = "";
		checked
		{
			for (int i = 0; i < seriesControlsCollection.Count; i++)
			{
				text += seriesControlsCollection[i].divSeries.ClientID;
				if (i < seriesControlsCollection.Count - 1)
				{
					text += separator;
				}
			}
			return text;
		}
	}
}
