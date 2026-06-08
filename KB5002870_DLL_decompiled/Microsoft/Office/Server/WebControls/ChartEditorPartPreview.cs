using System;
using System.Drawing;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.DataVisualization.Charting;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Server.Internal.Charting.UI.WebControls;
using Microsoft.Office.Server.Internal.Charting.UI.WebControls.Dialogs;
using Microsoft.Office.Server.Internal.Charting.Utilities;
using Microsoft.Office.Server.Internal.Charting.WebParts.Resources;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.Office.Server.WebControls;

internal class ChartEditorPartPreview : ChartToolPartBase
{
	private const string sessionKeyName = "sk_toolpart";

	private string STORAGE__RENDER_CHART = "RenderChart";

	private Chart designtimeChart;

	private Chart renderChart = new Chart();

	private ChartWebPart tempWebPart;

	private Literal litImageTag;

	private Table table = new Table();

	private CheckBox checkBoxAutoPreview;

	private Button buttonPreview;

	protected UpdatePanel chartPreviewUpdatePanel = new UpdatePanel();

	protected Button btnChartPreviewUpdatePanelTrigger = new Button();

	private string chartImageSessionKey;

	public Chart ChartPreview => designtimeChart;

	public string ProcessKey => base.ChartWebPart.ID + "|" + base.ChartWebPart.ProcessKey;

	public ChartEditorPartPreview()
	{
		Title = GlobalResources.Preview;
		ChromeState = PartChromeState.Normal;
	}

	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		HtmlGenericControl htmlGenericControl = new HtmlGenericControl();
		htmlGenericControl.TagName = "div";
		htmlGenericControl.Style[HtmlTextWriterStyle.Display] = "none";
		designtimeChart = new Chart();
		designtimeChart.ID = "chartPreview";
		htmlGenericControl.Controls.Add(designtimeChart);
		Controls.Add(htmlGenericControl);
		litImageTag = new Literal();
		Controls.Add(litImageTag);
		initializePreviewUpdatePanel(htmlGenericControl);
		LoadChart();
		TableRow tableRow = new TableRow();
		table.Rows.Add(tableRow);
		checkBoxAutoPreview = new CheckBox();
		checkBoxAutoPreview.Checked = true;
		checkBoxAutoPreview.Text = SPHttpUtility.HtmlEncode(GlobalResources.AutoPreview);
		checkBoxAutoPreview.CssClass = "UserInput";
		TableCell tableCell = new TableCell();
		tableRow.Cells.Add(tableCell);
		tableCell.Controls.Add(checkBoxAutoPreview);
		buttonPreview = new Button();
		buttonPreview.Text = SPHttpUtility.HtmlEncode(GlobalResources.Preview);
		buttonPreview.CssClass = "UserInput";
		tableCell = new TableCell();
		tableRow.Cells.Add(tableCell);
		tableCell.Controls.Add(buttonPreview);
		Controls.Add(table);
		checkBoxAutoPreview.Attributes["onclick"] = "document.getElementById('" + buttonPreview.ClientID + "').disabled = this.checked;";
		checkBoxAutoPreview.Attributes["onclick"] += "if( this.checked == true ) this.form.submit();";
	}

	private void initializePreviewUpdatePanel(HtmlGenericControl divRenderChart)
	{
		chartPreviewUpdatePanel.UpdateMode = UpdatePanelUpdateMode.Conditional;
		chartPreviewUpdatePanel.ID = "chartPreviewUpdatePanel";
		chartPreviewUpdatePanel.ContentTemplateContainer.Controls.Add(divRenderChart);
		chartPreviewUpdatePanel.ContentTemplateContainer.Controls.Add(litImageTag);
		Controls.Add(chartPreviewUpdatePanel);
		btnChartPreviewUpdatePanelTrigger.ID = "btnChartPreviewUpdatePanelTrigger";
		btnChartPreviewUpdatePanelTrigger.Attributes.Add("style", "display:none");
		Controls.Add(btnChartPreviewUpdatePanelTrigger);
		AsyncPostBackTrigger asyncPostBackTrigger = new AsyncPostBackTrigger();
		asyncPostBackTrigger.ControlID = btnChartPreviewUpdatePanelTrigger.ID;
		asyncPostBackTrigger.EventName = "Click";
		chartPreviewUpdatePanel.Triggers.Add(asyncPostBackTrigger);
		string script = "function triggerchartPreviewUpdatePanel(){document.getElementById('" + btnChartPreviewUpdatePanelTrigger.ClientID + "').click();}";
		Page.ClientScript.RegisterClientScriptBlock(GetType(), "chartPreviewUpdatePanelTriggerScript", script, addScriptTags: true);
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
	}

	protected override void OnPreRender(EventArgs e)
	{
		base.ChartWebPart.EditorPartGeneral.ApplyChanges(ChartPreview);
		base.ChartWebPart.EditorPartSeries.ApplyChanges(ChartPreview);
		base.ChartWebPart.EditorPartChartArea.ApplyChanges(ChartPreview);
		base.ChartWebPart.EditorPartLegend.ApplyChanges(ChartPreview);
		base.ChartWebPart.EditorPartOptions.ApplyChanges(tempWebPart);
		SaveChart();
		litImageTag.Text = SPHttpUtility.NoEncode("<img id=\"" + litImageTag.ClientID + "\" src=\"" + SPHttpUtility.HtmlEncode(GetImageUrl()) + "\">");
		buttonPreview.Enabled = !checkBoxAutoPreview.Checked;
		base.OnPreRender(e);
	}

	public override void RenderControl(HtmlTextWriter output)
	{
		try
		{
			base.RenderControl(output);
		}
		catch (Exception ex)
		{
			output.Write(ex.Message);
		}
	}

	public override void SyncChanges()
	{
		Console.WriteLine("SyncChanges");
	}

	public override bool ApplyChanges()
	{
		base.ChartWebPart.EditorPartGeneral.ApplyChanges(ChartPreview);
		base.ChartWebPart.EditorPartSeries.ApplyChanges(ChartPreview);
		base.ChartWebPart.EditorPartChartArea.ApplyChanges(ChartPreview);
		base.ChartWebPart.EditorPartLegend.ApplyChanges(ChartPreview);
		base.ChartWebPart.EditorPartOptions.ApplyChanges(tempWebPart);
		SaveChart();
		ViewState["FirstLoad"] = null;
		return true;
	}

	private void LoadChart()
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected O, but got Unknown
		if (Page.IsPostBack && ViewState["sk_toolpart"] != null)
		{
			ChartWebPartDataStorage.TryLoad(ViewState["sk_toolpart"].ToString(), ChartDataBindingHelper.GetCurrentUserCredentials(), out tempWebPart);
		}
		if (tempWebPart == null)
		{
			SPSite val = new SPSite(base.ChartWebPart.GetUrl());
			try
			{
				SPWeb val2 = val.OpenWeb();
				try
				{
					SPLimitedWebPartManager limitedWebPartManager = val2.GetLimitedWebPartManager(base.ChartWebPart.GetUrl(), PersonalizationScope.Shared);
					tempWebPart = (ChartWebPart)limitedWebPartManager.WebParts[base.ChartWebPart.ID];
					string value = ChartWebPartDataStorage.Save(tempWebPart, ChartDataBindingHelper.GetCurrentUserCredentials());
					ViewState["sk_toolpart"] = value;
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		ChartHelper.CopyChartProperties(tempWebPart.Chart, designtimeChart);
		designtimeChart.ImageLocation = ChartWebPart.ImageUrl;
		designtimeChart.ImageType = ChartImageType.Png;
	}

	private void SaveChart()
	{
		ChartHelper.CopyChartProperties(designtimeChart, tempWebPart.Chart);
		ViewState["sk_toolpart"] = ChartWebPartDataStorage.Save(tempWebPart, ChartDataBindingHelper.GetCurrentUserCredentials());
		bool bindToDataDesignMode = base.ChartWebPart.BindToDataDesignMode;
		base.ChartWebPart.BindToDataDesignMode = tempWebPart.BindToDataDesignMode;
		base.ChartWebPart.PrepareRenderChart(designtimeChart, renderChart);
		base.ChartWebPart.BindToDataDesignMode = bindToDataDesignMode;
		chartImageSessionKey = ChartWebPartDataStorage.Save(renderChart, ChartDataBindingHelper.GetCurrentUserCredentials());
	}

	private void UpdateImage()
	{
	}

	private string GetImageUrl()
	{
		int num = 200;
		int num2 = 200;
		DateTime now = DateTime.Now;
		return string.Format(CultureInfo.InvariantCulture, ChartWebPart.WebUIUrl + "/Controls/ChartPreviewImage.aspx?pk={0}&ok={1}&ot={2}&mw={3}&mh={4}&fss={5}&sk_toolpart={6}&hash={7}{8}{9}", ProcessKey, STORAGE__RENDER_CHART, "chart", num, num2, "true", chartImageSessionKey, now.Millisecond, now.Hour, now.Minute);
	}

	private void SetSeriesType(System.Web.UI.DataVisualization.Charting.Chart chart, string commandArgument)
	{
		string[] array = commandArgument.ToString().Split(';');
		if (array.Length == 2)
		{
			Series series = chart.Series[array[0]];
			if (series != null)
			{
				series.ChartType = (SeriesChartType)Enum.Parse(typeof(SeriesChartType), array[1]);
				ChartEditorPartSeries.AdjustSeriesPalette(series);
			}
		}
	}

	private static void SetAxisTitleFont(System.Web.UI.DataVisualization.Charting.Chart chart, string commandArgument, bool isAxisX)
	{
		string[] array = commandArgument.Split(';');
		ChartArea chartArea = chart.ChartAreas[array[0]];
	}

	private static void SetPropertyByReflection(System.Web.UI.DataVisualization.Charting.Chart chart, string propertyName, string propertyValue)
	{
		PropertyHelper propertyHelper = new PropertyHelper();
		propertyHelper.SetPropertyByReflection(chart, propertyName, propertyValue);
	}

	private static void SetChartTitleFont(System.Web.UI.DataVisualization.Charting.Chart chart, string commandArgument)
	{
		if (chart.Titles.Count == 0)
		{
			return;
		}
		string[] array = commandArgument.Split(';');
		using Font font = new Font(array[0], (float)Convert.ToDouble(array[1], CultureInfo.InvariantCulture), (FontStyle)Convert.ToInt32(array[2], CultureInfo.InvariantCulture));
		chart.Titles[0].Font = font;
	}

	private static void SetLegendTitleFont(System.Web.UI.DataVisualization.Charting.Chart chart, string commandArgument)
	{
		if (chart.Legends.Count != 0)
		{
			AppearanceConverter.GetFontFromArgument(commandArgument.Split(';'), 0, out var font, out var color);
			chart.Legends[0].TitleFont = font;
			chart.Legends[0].TitleForeColor = color;
		}
	}

	private static void SetChartType(System.Web.UI.DataVisualization.Charting.Chart chart, string type)
	{
		foreach (Series item in chart.Series)
		{
			item.ChartType = (SeriesChartType)Enum.Parse(typeof(SeriesChartType), type);
		}
	}

	private static void SetChartTitle(System.Web.UI.DataVisualization.Charting.Chart chart, string commandArgument)
	{
		string[] array = commandArgument.Split(';');
		if (array.Length != 1)
		{
			return;
		}
		if (string.IsNullOrEmpty(array[0]))
		{
			if (chart.Titles.Count > 0)
			{
				chart.Titles[0].Visible = false;
			}
		}
		else if (chart.Titles.Count == 0)
		{
			chart.Titles.Add(array[0]);
		}
		else
		{
			chart.Titles[0].Text = array[0];
		}
	}

	private static void EnableLegend(System.Web.UI.DataVisualization.Charting.Chart chart, string commandArgument)
	{
		bool flag = string.Compare(commandArgument, "true", StringComparison.OrdinalIgnoreCase) == 0;
		if (flag && chart.Legends.Count == 0)
		{
			chart.Legends.Add(new Legend());
		}
		if (chart.Legends.Count > 0)
		{
			chart.Legends[0].Enabled = flag;
		}
	}

	private void Enable3D(System.Web.UI.DataVisualization.Charting.Chart chart, string commandArgument)
	{
		string[] array = commandArgument.Split(';');
		if (array.Length == 2)
		{
			ChartArea chartArea = chart.ChartAreas[array[0]];
			bool enable3D = string.Compare(array[1], "true", StringComparison.OrdinalIgnoreCase) == 0;
			chartArea.Area3DStyle.Enable3D = enable3D;
		}
	}

	private static void DockLegendInsideChartArea(System.Web.UI.DataVisualization.Charting.Chart chart, string commandArgument)
	{
		if (chart.Legends.Count != 0)
		{
			if (string.Compare(commandArgument, "true", StringComparison.OrdinalIgnoreCase) == 0)
			{
				chart.Legends[0].IsDockedInsideChartArea = true;
			}
			else
			{
				chart.Legends[0].IsDockedInsideChartArea = false;
			}
		}
	}

	private static void LegendDockingChanged(System.Web.UI.DataVisualization.Charting.Chart chart, string commandArgument)
	{
		if (chart.Legends.Count > 0)
		{
			if (commandArgument.EndsWith("rbtPositionTopNear", StringComparison.OrdinalIgnoreCase))
			{
				chart.Legends[0].Alignment = StringAlignment.Near;
				chart.Legends[0].Docking = Docking.Top;
			}
			else if (commandArgument.EndsWith("rbtPositionTopCenter", StringComparison.OrdinalIgnoreCase))
			{
				chart.Legends[0].Alignment = StringAlignment.Center;
				chart.Legends[0].Docking = Docking.Top;
			}
			else if (commandArgument.EndsWith("rbtPositionTopFar", StringComparison.OrdinalIgnoreCase))
			{
				chart.Legends[0].Alignment = StringAlignment.Far;
				chart.Legends[0].Docking = Docking.Top;
			}
			else if (commandArgument.EndsWith("rbtPositionLeftNear", StringComparison.OrdinalIgnoreCase))
			{
				chart.Legends[0].Alignment = StringAlignment.Near;
				chart.Legends[0].Docking = Docking.Left;
			}
			else if (commandArgument.EndsWith("rbtPositionLeftCenter", StringComparison.OrdinalIgnoreCase))
			{
				chart.Legends[0].Alignment = StringAlignment.Center;
				chart.Legends[0].Docking = Docking.Left;
			}
			else if (commandArgument.EndsWith("rbtPositionLeftFar", StringComparison.OrdinalIgnoreCase))
			{
				chart.Legends[0].Alignment = StringAlignment.Far;
				chart.Legends[0].Docking = Docking.Left;
			}
			else if (commandArgument.EndsWith("rbtPositionRightNear", StringComparison.OrdinalIgnoreCase))
			{
				chart.Legends[0].Alignment = StringAlignment.Near;
				chart.Legends[0].Docking = Docking.Right;
			}
			else if (commandArgument.EndsWith("rbtPositionRightCenter", StringComparison.OrdinalIgnoreCase))
			{
				chart.Legends[0].Alignment = StringAlignment.Center;
				chart.Legends[0].Docking = Docking.Right;
			}
			else if (commandArgument.EndsWith("rbtPositionRightFar", StringComparison.OrdinalIgnoreCase))
			{
				chart.Legends[0].Alignment = StringAlignment.Far;
				chart.Legends[0].Docking = Docking.Right;
			}
			else if (commandArgument.EndsWith("rbtPositionBottomNear", StringComparison.OrdinalIgnoreCase))
			{
				chart.Legends[0].Alignment = StringAlignment.Near;
				chart.Legends[0].Docking = Docking.Bottom;
			}
			else if (commandArgument.EndsWith("rbtPositionBottomCenter", StringComparison.OrdinalIgnoreCase))
			{
				chart.Legends[0].Alignment = StringAlignment.Center;
				chart.Legends[0].Docking = Docking.Bottom;
			}
			else if (commandArgument.EndsWith("rbtPositionBottomFar", StringComparison.OrdinalIgnoreCase))
			{
				chart.Legends[0].Alignment = StringAlignment.Far;
				chart.Legends[0].Docking = Docking.Bottom;
			}
		}
	}

	private static void SetLegendTitle(System.Web.UI.DataVisualization.Charting.Chart chart, string commandArgument)
	{
		if (chart.Legends.Count != 0)
		{
			string[] array = commandArgument.Split(';');
			if (array.Length == 8)
			{
				chart.Legends[0].Title = array[0];
				AppearanceConverter.GetFontFromArgument(array, 1, out var font, out var color);
				chart.Legends[0].TitleFont = font;
				chart.Legends[0].TitleForeColor = color;
			}
		}
	}

	private void EnableAxisX(System.Web.UI.DataVisualization.Charting.Chart chart, string commandArgument)
	{
		string[] array = commandArgument.Split(';');
		if (array.Length != 2)
		{
			return;
		}
		ChartArea chartArea = chart.ChartAreas[array[0]];
		if (chartArea == null)
		{
			return;
		}
		try
		{
			chartArea.AxisX.Enabled = (AxisEnabled)Enum.Parse(typeof(AxisEnabled), array[1]);
		}
		catch
		{
		}
	}

	private void EnableAxisY(System.Web.UI.DataVisualization.Charting.Chart chart, string commandArgument)
	{
		string[] array = commandArgument.Split(';');
		if (array.Length != 2)
		{
			return;
		}
		ChartArea chartArea = chart.ChartAreas[array[0]];
		if (chartArea == null)
		{
			return;
		}
		try
		{
			chartArea.AxisY.Enabled = (AxisEnabled)Enum.Parse(typeof(AxisEnabled), array[1]);
		}
		catch
		{
		}
	}

	internal string GetAutoPreviewScriptCondition()
	{
		EnsureChildControls();
		return "if( document.getElementById('" + checkBoxAutoPreview.ClientID + "').checked == true )";
	}

	internal string GetCallbackCommand(string commandName, Control control)
	{
		return GetAutoPreviewScriptCondition() + "triggerchartPreviewUpdatePanel();";
	}

	internal string GetCallbackCommand(string commandName, string argument, Control control)
	{
		return GetAutoPreviewScriptCondition() + "triggerchartPreviewUpdatePanel();";
	}

	internal string GetCallbackCommand(string commandName, string argument, CheckBox checkBox)
	{
		return GetAutoPreviewScriptCondition() + "triggerchartPreviewUpdatePanel();";
	}

	internal string GetCallbackCommand(string commandName, CheckBox checkBox)
	{
		return GetAutoPreviewScriptCondition() + "triggerchartPreviewUpdatePanel();";
	}

	internal string GetCallbackCommand(string commandName, HtmlInputRadioButton radioButton)
	{
		return GetAutoPreviewScriptCondition() + "triggerchartPreviewUpdatePanel();";
	}

	internal string GetCallbackCommand(string commandName, Microsoft.Office.Server.Internal.Charting.UI.WebControls.FontPicker fontPicker)
	{
		return GetAutoPreviewScriptCondition() + "triggerchartPreviewUpdatePanel();";
	}

	internal string GetCallbackCommand(string commandName, string argument, Microsoft.Office.Server.Internal.Charting.UI.WebControls.FontPicker fontPicker)
	{
		return GetAutoPreviewScriptCondition() + "triggerchartPreviewUpdatePanel();";
	}

	internal string GetCallbackCommand(string commandName, Microsoft.Office.Server.Internal.Charting.UI.WebControls.Dialogs.FontPicker fontPicker)
	{
		return GetAutoPreviewScriptCondition() + "triggerchartPreviewUpdatePanel();";
	}

	internal string GetCallbackCommand(string commandName, string argument, Microsoft.Office.Server.Internal.Charting.UI.WebControls.Dialogs.FontPicker fontPicker)
	{
		return GetAutoPreviewScriptCondition() + "triggerchartPreviewUpdatePanel();";
	}

	internal string GetCallbackCommand(string commandName, TextBox textBoxTitle, Microsoft.Office.Server.Internal.Charting.UI.WebControls.FontPicker fontPicker)
	{
		return GetAutoPreviewScriptCondition() + "triggerchartPreviewUpdatePanel();";
	}
}
