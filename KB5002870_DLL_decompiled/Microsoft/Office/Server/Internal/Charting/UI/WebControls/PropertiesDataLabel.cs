using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.DataVisualization.Charting;
using System.Web.UI.HtmlControls;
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
public class PropertiesDataLabel : UserControl, IHasLocalResources
{
	public enum LabelValue
	{
		ShowLabelAsValue,
		XValue,
		YValue,
		SeriesName,
		AxisLabel,
		DataPointIndex,
		YPercent,
		YTotal,
		YAverage,
		YMin,
		YMax,
		YFirstValue,
		YLastValue,
		Other
	}

	public enum ColumnLabelStyle
	{
		Auto,
		BottomLeft,
		Bottom,
		BottomRight,
		Center,
		Left,
		Right,
		Top,
		TopLeft,
		TopRight
	}

	public enum BarLabelStyle
	{
		Left,
		Right,
		Center,
		Outside
	}

	public enum PieLabelStyle
	{
		Inside,
		Outside,
		Ellipse
	}

	public enum PyramidLabelStyle
	{
		Inside,
		Outside,
		OutsideInColumn
	}

	private const string labelStyleColumnAttribute = "LabelStyle";

	private const string labelStyleBarAttribute = "BarLabelStyle";

	private const string labelStylePieAttribute = "PieLabelStyle";

	private const string labelStylePyramidAttribute = "LabelStyle";

	private const int labelStyleColumnDefaultValue = 7;

	private const int labelStyleBarDefaultValue = 3;

	private const int labelStylePieDefaultValue = 0;

	private const int labelStylePyramidDefaultValue = 2;

	protected CheckBox chkVisible;

	protected CheckBox chkAutoPositioning;

	protected TextBox txtAngle;

	protected HtmlTableRow trPosition;

	protected HtmlTableRow trDataLabelDetails;

	protected DropDownList ddlPosition;

	protected DropDownList ddlValue;

	protected Microsoft.Office.Server.Internal.Charting.UI.WebControls.Dialogs.FontPicker fontPickerLabel;

	protected Microsoft.Office.Server.Internal.Charting.UI.WebControls.Dialogs.ColorPicker colorPickerLabel;

	protected Microsoft.Office.Server.Internal.Charting.UI.WebControls.Dialogs.FormatPicker formatPickerLabel;

	protected TextBox txtOtherValue;

	public static string LabelStyleColumnAttribute => "LabelStyle";

	public static string LabelStyleBarAttribute => "BarLabelStyle";

	public static string LabelStylePieAttribute => "PieLabelStyle";

	public static string LabelStylePyramidAttribute => "LabelStyle";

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
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		SetCallbackFunctions();
		Page.ClientScript.RegisterClientScriptBlock(Page.GetType(), "jsHelpers", "<script type=\"text/javascript\" language=\"javascript\" src=\"scripts/jsHelpers.js\"></script>\n\r");
	}

	private void SetCallbackFunctions()
	{
		ChartPreview chartPreview = ChartPreview.FindChartPreviewControl(Page);
		if (chartPreview != null)
		{
			chkVisible.Attributes.Add("onclick", "PropertiesDataLabel_ShowHide();" + chartPreview.GetCallbackFunction(string.Format(CultureInfo.InvariantCulture, "'DataLabelValue::'+document.getElementById('{0}').checked+'::'+document.getElementById('{1}').value+'::'+document.getElementById('{2}').value", new object[3] { chkVisible.ClientID, ddlValue.ClientID, txtOtherValue.ClientID })));
			ddlValue.Attributes.Add("onchange", "ShowHideElements(this.value=='Other', 'trDataLabelOtherValue');" + chartPreview.GetCallbackFunction(string.Format(CultureInfo.InvariantCulture, "'DataLabelValue::'+document.getElementById('{0}').checked+'::'+document.getElementById('{1}').value+'::'+document.getElementById('{2}').value", new object[3] { chkVisible.ClientID, ddlValue.ClientID, txtOtherValue.ClientID })));
			fontPickerLabel.OnChangeJS = chartPreview.GetCallbackFunction("DataLabelFont", fontPickerLabel);
			colorPickerLabel.OnChangeJS = chartPreview.GetCallbackFunction("DataLabelFontColor", colorPickerLabel.ClientID + "_ARGB", "value");
			formatPickerLabel.OnChangeJS = chartPreview.GetCallbackFunction("DataLabelFormat", formatPickerLabel.ClientID + "_Format", "value");
			txtOtherValue.Attributes.Add("onchange", chartPreview.GetCallbackFunction(string.Format(CultureInfo.InvariantCulture, "'DataLabelValue::'+document.getElementById('{0}').checked+'::'+document.getElementById('{1}').value+'::'+document.getElementById('{2}').value", new object[3] { chkVisible.ClientID, ddlValue.ClientID, txtOtherValue.ClientID })));
			chkAutoPositioning.Attributes.Add("onclick", "PropertiesDataLabel_ShowHide();" + chartPreview.GetCallbackFunction(string.Format(CultureInfo.InvariantCulture, "'DataLabelPosition::'+document.getElementById('{0}').checked+'::'+document.getElementById('{1}').value+'::'+(document.getElementById('{2}') ? document.getElementById('{2}').value : '')", new object[3] { chkAutoPositioning.ClientID, txtAngle.ClientID, ddlPosition.ClientID })));
			if (trDataLabelDetails.Visible)
			{
				txtAngle.Attributes.Add("onchange", chartPreview.GetCallbackFunction(string.Format(CultureInfo.InvariantCulture, "'DataLabelPosition::'+document.getElementById('{0}').checked+'::'+document.getElementById('{1}').value+'::'+(document.getElementById('{2}') ? document.getElementById('{2}').value : '')", new object[3] { chkAutoPositioning.ClientID, txtAngle.ClientID, ddlPosition.ClientID })));
				ddlPosition.Attributes.Add("onchange", chartPreview.GetCallbackFunction(string.Format(CultureInfo.InvariantCulture, "'DataLabelPosition::'+document.getElementById('{0}').checked+'::'+document.getElementById('{1}').value+'::'+(document.getElementById('{2}') ? document.getElementById('{2}').value : '')", new object[3] { chkAutoPositioning.ClientID, txtAngle.ClientID, ddlPosition.ClientID })));
			}
			else
			{
				txtAngle.Attributes.Add("onchange", chartPreview.GetCallbackFunction(string.Format(CultureInfo.InvariantCulture, "'DataLabelPosition::'+'{0}'+'::'+document.getElementById('{1}').value+'::'+(document.getElementById('{2}') ? document.getElementById('{2}').value : '')", new object[3] { "false", txtAngle.ClientID, ddlPosition.ClientID })));
				ddlPosition.Attributes.Add("onchange", chartPreview.GetCallbackFunction(string.Format(CultureInfo.InvariantCulture, "'DataLabelPosition::'+'{0}'+'::'+document.getElementById('{1}').value+'::'+(document.getElementById('{2}') ? document.getElementById('{2}').value : '')", new object[3] { "false", txtAngle.ClientID, ddlPosition.ClientID })));
			}
		}
	}

	private void BindLists()
	{
		ResourceHelper.BindListControlToEnumUsingGlobalResources(typeof(LabelValue), ddlValue, "PropertiesDataLabel_ascx_ddlValue");
	}

	private void BindLabelStyleList(Type enumType, int defaultVal, string val)
	{
		ResourceHelper.BindListControlToEnumUsingGlobalResources(enumType, ddlPosition, "PropertiesDataLabel_ascx_ddlPosition");
		try
		{
			ddlPosition.SelectedValue = val;
		}
		catch
		{
			ddlPosition.SelectedValue = Enum.GetName(enumType, defaultVal);
		}
	}

	public void LoadUI(Series series)
	{
		Verify.ArgumentNotNull(series, "series", 0u, ULSCat.msoulscat_mosschart);
		bool flag = string.IsNullOrEmpty(series.Label);
		chkVisible.Checked = series.IsValueShownAsLabel || !flag;
		fontPickerLabel.SelectedFont = series.Font;
		colorPickerLabel.SelectedColor = series.LabelForeColor;
		formatPickerLabel.Format = series.LabelFormat;
		if (series.IsValueShownAsLabel || flag)
		{
			ddlValue.SelectedValue = LabelValue.ShowLabelAsValue.ToString();
			txtOtherValue.Text = "";
		}
		else if (string.Compare(series.Label, "#VALX", StringComparison.OrdinalIgnoreCase) == 0)
		{
			ddlValue.SelectedValue = LabelValue.XValue.ToString();
			txtOtherValue.Text = "";
		}
		else if (string.Compare(series.Label, "#VALY", StringComparison.OrdinalIgnoreCase) == 0)
		{
			ddlValue.SelectedValue = LabelValue.YValue.ToString();
			txtOtherValue.Text = "";
		}
		else if (string.Compare(series.Label, "#SERIESNAME", StringComparison.OrdinalIgnoreCase) == 0)
		{
			ddlValue.SelectedValue = LabelValue.SeriesName.ToString();
			txtOtherValue.Text = "";
		}
		else if (string.Compare(series.Label, "#AXISLABEL", StringComparison.OrdinalIgnoreCase) == 0)
		{
			ddlValue.SelectedValue = LabelValue.AxisLabel.ToString();
			txtOtherValue.Text = "";
		}
		else if (string.Compare(series.Label, "#INDEX", StringComparison.OrdinalIgnoreCase) == 0)
		{
			ddlValue.SelectedValue = LabelValue.DataPointIndex.ToString();
			txtOtherValue.Text = "";
		}
		else if (string.Compare(series.Label, "#PERCENT", StringComparison.OrdinalIgnoreCase) == 0)
		{
			ddlValue.SelectedValue = LabelValue.YPercent.ToString();
			txtOtherValue.Text = "";
		}
		else if (string.Compare(series.Label, "#TOTAL", StringComparison.OrdinalIgnoreCase) == 0)
		{
			ddlValue.SelectedValue = LabelValue.YTotal.ToString();
			txtOtherValue.Text = "";
		}
		else if (string.Compare(series.Label, "#AVG", StringComparison.OrdinalIgnoreCase) == 0)
		{
			ddlValue.SelectedValue = LabelValue.YAverage.ToString();
			txtOtherValue.Text = "";
		}
		else if (string.Compare(series.Label, "#MIN", StringComparison.OrdinalIgnoreCase) == 0)
		{
			ddlValue.SelectedValue = LabelValue.YMin.ToString();
			txtOtherValue.Text = "";
		}
		else if (string.Compare(series.Label, "#MAX", StringComparison.OrdinalIgnoreCase) == 0)
		{
			ddlValue.SelectedValue = LabelValue.YMax.ToString();
			txtOtherValue.Text = "";
		}
		else if (string.Compare(series.Label, "#FIRST", StringComparison.OrdinalIgnoreCase) == 0)
		{
			ddlValue.SelectedValue = LabelValue.YFirstValue.ToString();
			txtOtherValue.Text = "";
		}
		else if (string.Compare(series.Label, "#LAST", StringComparison.OrdinalIgnoreCase) == 0)
		{
			ddlValue.SelectedValue = LabelValue.YLastValue.ToString();
			txtOtherValue.Text = "";
		}
		else
		{
			ddlValue.SelectedValue = LabelValue.Other.ToString();
			txtOtherValue.Text = series.Label;
		}
		chkAutoPositioning.Checked = series.SmartLabelStyle.Enabled;
		txtAngle.Text = series.LabelAngle.ToString(CultureInfo.InvariantCulture);
		switch (series.ChartType)
		{
		default:
			trPosition.Visible = true;
			trDataLabelDetails.Visible = true;
			BindLabelStyleList(typeof(ColumnLabelStyle), 7, series[LabelStyleColumnAttribute]);
			break;
		case SeriesChartType.Bar:
		case SeriesChartType.StackedBar:
		case SeriesChartType.StackedBar100:
		case SeriesChartType.RangeBar:
			trPosition.Visible = true;
			BindLabelStyleList(typeof(BarLabelStyle), 3, series[LabelStyleBarAttribute]);
			break;
		case SeriesChartType.Pie:
			trDataLabelDetails.Visible = false;
			break;
		case SeriesChartType.Doughnut:
			trDataLabelDetails.Visible = false;
			trPosition.Visible = true;
			BindLabelStyleList(typeof(PieLabelStyle), 0, series[LabelStylePieAttribute]);
			break;
		case SeriesChartType.Funnel:
		case SeriesChartType.Pyramid:
			trPosition.Visible = true;
			BindLabelStyleList(typeof(PyramidLabelStyle), 2, series[series.ChartType.ToString() + LabelStylePyramidAttribute]);
			break;
		case SeriesChartType.ErrorBar:
		case SeriesChartType.BoxPlot:
		case SeriesChartType.Renko:
		case SeriesChartType.ThreeLineBreak:
		case SeriesChartType.Kagi:
		case SeriesChartType.PointAndFigure:
			trPosition.Visible = false;
			break;
		}
	}

	public void SaveUI(Series series)
	{
		Verify.ArgumentNotNull(series, "series", 0u, ULSCat.msoulscat_mosschart);
		if (!chkVisible.Checked)
		{
			series.IsValueShownAsLabel = false;
			series.Label = "";
		}
		else
		{
			series.IsValueShownAsLabel = ddlValue.SelectedValue == LabelValue.ShowLabelAsValue.ToString();
			series.Font = fontPickerLabel.SelectedFont;
			series.LabelForeColor = colorPickerLabel.SelectedColor;
			series.LabelFormat = formatPickerLabel.Format;
			switch ((LabelValue)Enum.Parse(typeof(LabelValue), ddlValue.SelectedValue))
			{
			case LabelValue.ShowLabelAsValue:
				series.IsValueShownAsLabel = true;
				series.Label = "";
				break;
			case LabelValue.XValue:
				series.IsValueShownAsLabel = false;
				series.Label = "#VALX";
				break;
			case LabelValue.YValue:
				series.IsValueShownAsLabel = false;
				series.Label = "#VALY";
				break;
			case LabelValue.SeriesName:
				series.IsValueShownAsLabel = false;
				series.Label = "#SERIESNAME";
				break;
			case LabelValue.AxisLabel:
				series.IsValueShownAsLabel = false;
				series.Label = "#AXISLABEL";
				break;
			case LabelValue.DataPointIndex:
				series.IsValueShownAsLabel = false;
				series.Label = "#INDEX";
				break;
			case LabelValue.YPercent:
				series.IsValueShownAsLabel = false;
				series.Label = "#PERCENT";
				break;
			case LabelValue.YTotal:
				series.IsValueShownAsLabel = false;
				series.Label = "#TOTAL";
				break;
			case LabelValue.YAverage:
				series.IsValueShownAsLabel = false;
				series.Label = "#AVG";
				break;
			case LabelValue.YMin:
				series.IsValueShownAsLabel = false;
				series.Label = "#MIN";
				break;
			case LabelValue.YMax:
				series.IsValueShownAsLabel = false;
				series.Label = "#MAX";
				break;
			case LabelValue.YFirstValue:
				series.IsValueShownAsLabel = false;
				series.Label = "#FIRST";
				break;
			case LabelValue.YLastValue:
				series.IsValueShownAsLabel = false;
				series.Label = "#LAST";
				break;
			case LabelValue.Other:
				series.IsValueShownAsLabel = false;
				series.Label = txtOtherValue.Text;
				break;
			}
		}
		if (!chkAutoPositioning.Checked)
		{
			series.LabelAngle = Convert.ToInt32(txtAngle.Text, CultureInfo.InvariantCulture);
			switch (series.ChartType)
			{
			default:
				series[LabelStyleColumnAttribute] = ddlPosition.SelectedValue;
				break;
			case SeriesChartType.Bar:
			case SeriesChartType.StackedBar:
			case SeriesChartType.StackedBar100:
			case SeriesChartType.RangeBar:
				series[LabelStyleBarAttribute] = ddlPosition.SelectedValue;
				break;
			case SeriesChartType.Pie:
			case SeriesChartType.Doughnut:
				series[LabelStylePieAttribute] = ddlPosition.SelectedValue;
				break;
			case SeriesChartType.Funnel:
			case SeriesChartType.Pyramid:
				series[series.ChartType.ToString() + LabelStylePyramidAttribute] = ddlPosition.SelectedValue;
				break;
			case SeriesChartType.ErrorBar:
			case SeriesChartType.BoxPlot:
			case SeriesChartType.Renko:
			case SeriesChartType.ThreeLineBreak:
			case SeriesChartType.Kagi:
			case SeriesChartType.PointAndFigure:
				break;
			}
		}
		else
		{
			series.SmartLabelStyle.Enabled = chkAutoPositioning.Checked;
		}
	}
}
