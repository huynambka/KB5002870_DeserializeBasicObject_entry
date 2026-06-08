using System;
using System.Drawing;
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
public class PropertiesAxis : UserControl, IHasLocalResources
{
	protected PlaceHolder pnlAxisNotAvailable;

	protected PlaceHolder pnlAxisAvailable;

	protected DropDownList ddlEnabled;

	protected CheckBox chkShowTitle;

	protected HtmlTableRow trTitleDetails1;

	protected HtmlTableRow trTitleDetails2;

	protected HtmlTableRow trTitleDetails3;

	protected TextBox txtTitle;

	protected Microsoft.Office.Server.Internal.Charting.UI.WebControls.Dialogs.FontPicker fontPickerAxisTitle;

	protected Microsoft.Office.Server.Internal.Charting.UI.WebControls.Dialogs.ColorPicker colorPickerAxisTitle;

	protected DropDownList ddlTitleAlign;

	protected CheckBox chkShowAxisLabels;

	protected HtmlTableRow trAxisLabelsDetails1;

	protected HtmlTableRow trAxisLabelsDetails2;

	protected Microsoft.Office.Server.Internal.Charting.UI.WebControls.Dialogs.FontPicker fontPickerAxisLabels;

	protected Microsoft.Office.Server.Internal.Charting.UI.WebControls.Dialogs.ColorPicker colorPickerAxisLabels;

	protected Microsoft.Office.Server.Internal.Charting.UI.WebControls.Dialogs.FormatPicker formatPickerAxisLabels;

	protected CheckBox chkInterlaced;

	protected CheckBox chkStartFromZero;

	protected CheckBox chkLogarithmicScale;

	protected CheckBox chkSideMargins;

	protected CheckBox chkReversed;

	protected CheckBox chkScaleBreaks;

	protected TextBox txtMinimum;

	protected TextBox txtMaximum;

	protected CheckBox chkShowMajorGridlines;

	protected HtmlTableRow trMajorGridlinesDetails1;

	protected HtmlTableRow trMajorGridlinesDetails2;

	protected TextBox txtMajorGridlinesInterval;

	protected DropDownList ddlMajorGridlinesIntervalType;

	protected CustomValidator valMajorGridlinesInterval;

	protected DropDownList ddlMajorGridlinesTickmark;

	protected CheckBox chkShowMinorGridlines;

	protected HtmlTableRow trMinorGridlinesDetails1;

	protected HtmlTableRow trMinorGridlinesDetails2;

	protected TextBox txtMinorGridlinesInterval;

	protected DropDownList ddlMinorGridlinesIntervalType;

	protected CustomValidator valMinorGridlinesInterval;

	protected DropDownList ddlMinorGridlinesTickmark;

	private string axisName
	{
		get
		{
			return (string)ViewState["axisName"];
		}
		set
		{
			ViewState["axisName"] = value;
		}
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
	}

	private void SetCallbackFunctions()
	{
		ChartPreview chartPreview = ChartPreview.FindChartPreviewControl(Page);
		if (chartPreview != null)
		{
			ddlEnabled.Attributes.Add("onchange", chartPreview.GetCallbackFunction("AxisEnabled", axisName, ddlEnabled));
			chkShowTitle.Attributes.Add("onclick", string.Format(CultureInfo.InvariantCulture, "ShowHideElements(this.checked, '{0}', '{1}', '{2}');", new object[3] { trTitleDetails1.ClientID, trTitleDetails2.ClientID, trTitleDetails3.ClientID }) + chartPreview.GetCallbackFunction(string.Format(CultureInfo.InvariantCulture, "'AxisShowTitle::{0}::'+document.getElementById('{1}').checked+'::'+document.getElementById('{2}').value", new object[3] { axisName, chkShowTitle.ClientID, txtTitle.ClientID })));
			txtTitle.Attributes.Add("onchange", chartPreview.GetCallbackFunction(string.Format(CultureInfo.InvariantCulture, "'AxisShowTitle::{0}::'+document.getElementById('{1}').checked+'::'+document.getElementById('{2}').value", new object[3] { axisName, chkShowTitle.ClientID, txtTitle.ClientID })));
			fontPickerAxisTitle.OnChangeJS = chartPreview.GetCallbackFunction("AxisTitleFont", axisName, fontPickerAxisTitle);
			colorPickerAxisTitle.OnChangeJS = chartPreview.GetCallbackFunction("AxisTitleFontColor", axisName, colorPickerAxisTitle.ClientID + "_ARGB", "value");
			ddlTitleAlign.Attributes.Add("onchange", chartPreview.GetCallbackFunction("AxisTitleAlign", axisName, ddlTitleAlign));
			chkShowAxisLabels.Attributes.Add("onclick", string.Format(CultureInfo.InvariantCulture, "ShowHideElements(this.checked, '{0}', '{1}');", new object[2] { trAxisLabelsDetails1.ClientID, trAxisLabelsDetails2.ClientID }) + chartPreview.GetCallbackFunction("AxisShowAxisLabels", axisName, chkShowAxisLabels, "checked"));
			fontPickerAxisLabels.OnChangeJS = chartPreview.GetCallbackFunction("AxisLabelFont", axisName, fontPickerAxisLabels);
			colorPickerAxisLabels.OnChangeJS = chartPreview.GetCallbackFunction("AxisLabelFontColor", axisName, colorPickerAxisLabels.ClientID + "_ARGB", "value");
			formatPickerAxisLabels.OnChangeJS = chartPreview.GetCallbackFunction("AxisLabelFormat", axisName, formatPickerAxisLabels.ClientID + "_Format", "value");
			chkInterlaced.Attributes.Add("onclick", chartPreview.GetCallbackFunction("AxisInterlaced", axisName, chkInterlaced, "checked"));
			chkStartFromZero.Attributes.Add("onclick", chartPreview.GetCallbackFunction("AxisStartFromZero", axisName, chkStartFromZero, "checked"));
			chkLogarithmicScale.Attributes.Add("onclick", chartPreview.GetCallbackFunction("AxisLogarithmicScale", axisName, chkLogarithmicScale, "checked"));
			chkSideMargins.Attributes.Add("onclick", chartPreview.GetCallbackFunction("AxisSideMargins", axisName, chkSideMargins, "checked"));
			chkReversed.Attributes.Add("onclick", chartPreview.GetCallbackFunction("AxisReversed", axisName, chkReversed, "checked"));
			chkScaleBreaks.Attributes.Add("onclick", chartPreview.GetCallbackFunction("AxisScaleBreaks", axisName, chkScaleBreaks, "checked"));
			txtMinimum.Attributes.Add("onchange", chartPreview.GetCallbackFunction("AxisMinimum", axisName, txtMinimum));
			txtMaximum.Attributes.Add("onchange", chartPreview.GetCallbackFunction("AxisMaximum", axisName, txtMaximum));
			chkShowMajorGridlines.Attributes.Add("onclick", string.Format(CultureInfo.InvariantCulture, "ShowHideElements(this.checked, '{0}', '{1}');", new object[2] { trMajorGridlinesDetails1.ClientID, trMajorGridlinesDetails2.ClientID }) + chartPreview.GetCallbackFunction("AxisShowMajorGridlines", axisName, chkShowMajorGridlines, "checked"));
			txtMajorGridlinesInterval.Attributes.Add("onchange", chartPreview.GetCallbackFunction("AxisMajorGridlinesInterval", axisName, txtMajorGridlinesInterval));
			ddlMajorGridlinesIntervalType.Attributes.Add("onchange", chartPreview.GetCallbackFunction("AxisMajorGridlinesIntervalType", axisName, ddlMajorGridlinesIntervalType));
			ddlMajorGridlinesTickmark.Attributes.Add("onchange", chartPreview.GetCallbackFunction("AxisMajorGridlinesTickmark", axisName, ddlMajorGridlinesTickmark));
			chkShowMinorGridlines.Attributes.Add("onclick", string.Format(CultureInfo.InvariantCulture, "ShowHideElements(this.checked, '{0}', '{1}');", new object[2] { trMinorGridlinesDetails1.ClientID, trMinorGridlinesDetails2.ClientID }) + chartPreview.GetCallbackFunction("AxisShowMinorGridlines", axisName, chkShowMinorGridlines, "checked"));
			txtMinorGridlinesInterval.Attributes.Add("onchange", chartPreview.GetCallbackFunction("AxisMinorGridlinesInterval", axisName, txtMinorGridlinesInterval));
			ddlMinorGridlinesIntervalType.Attributes.Add("onchange", chartPreview.GetCallbackFunction("AxisMinorGridlinesIntervalType", axisName, ddlMinorGridlinesIntervalType));
			ddlMinorGridlinesTickmark.Attributes.Add("onchange", chartPreview.GetCallbackFunction("AxisMinorGridlinesTickmark", axisName, ddlMinorGridlinesTickmark));
		}
	}

	private void BindLists()
	{
		ResourceHelper.BindListControlToEnumUsingGlobalResources(typeof(AxisEnabled), ddlEnabled, "PropertiesAxis_ascx_ddlEnabled");
		ResourceHelper.BindListControlToEnumUsingGlobalResources(typeof(StringAlignment), ddlTitleAlign, "PropertiesAxis_ascx_ddlTitleAlign");
		ResourceHelper.BindListControlToEnumUsingGlobalResources(typeof(DateTimeIntervalType), ddlMajorGridlinesIntervalType, "PropertiesAxis_ascx_ddlGridlinesIntervalType");
		ResourceHelper.BindListControlToEnumUsingGlobalResources(typeof(DateTimeIntervalType), ddlMinorGridlinesIntervalType, "PropertiesAxis_ascx_ddlGridlinesIntervalType");
		ResourceHelper.BindListControlToEnumUsingGlobalResources(typeof(TickMarkStyle), ddlMajorGridlinesTickmark, "PropertiesAxis_ascx_ddlTickmark");
		ResourceHelper.BindListControlToEnumUsingGlobalResources(typeof(TickMarkStyle), ddlMinorGridlinesTickmark, "PropertiesAxis_ascx_ddlTickmark");
	}

	public void LoadUI(System.Web.UI.DataVisualization.Charting.Chart chart, Axis axis, string name)
	{
		Verify.ArgumentNotNull(chart, "chart", 0u, ULSCat.msoulscat_mosschart);
		Verify.ArgumentNotNull(axis, "axis", 0u, ULSCat.msoulscat_mosschart);
		Verify.ArgumentNotEmpty(name, "name", 0u, ULSCat.msoulscat_mosschart);
		bool flag = false;
		foreach (Series item in chart.Series)
		{
			if (ChartHelper.GetSeriesAxisType(item.ChartType) != ChartHelper.SeriesAxisType.NonAxis)
			{
				flag = true;
				break;
			}
		}
		pnlAxisNotAvailable.Visible = !flag;
		pnlAxisAvailable.Visible = flag;
		axisName = name;
		if (flag)
		{
			ddlEnabled.SelectedValue = axis.Enabled.ToString();
			chkShowTitle.Checked = !string.IsNullOrEmpty(axis.Title) && !string.IsNullOrEmpty(axis.Title.Trim());
			txtTitle.Text = axis.Title;
			fontPickerAxisTitle.SelectedFont = axis.TitleFont;
			colorPickerAxisTitle.SelectedColor = axis.TitleForeColor;
			ddlTitleAlign.SelectedValue = axis.TitleAlignment.ToString();
			chkShowAxisLabels.Checked = axis.LabelStyle.Enabled;
			fontPickerAxisLabels.SelectedFont = axis.LabelStyle.Font;
			colorPickerAxisLabels.SelectedColor = axis.LabelStyle.ForeColor;
			formatPickerAxisLabels.Format = axis.LabelStyle.Format;
			chkInterlaced.Checked = axis.IsInterlaced;
			chkStartFromZero.Checked = axis.IsStartedFromZero;
			chkLogarithmicScale.Checked = axis.IsLogarithmic;
			chkSideMargins.Checked = axis.IsMarginVisible;
			chkReversed.Checked = axis.IsReversed;
			chkScaleBreaks.Checked = axis.ScaleBreakStyle.Enabled;
			chkScaleBreaks.Visible = name.StartsWith("Y", StringComparison.OrdinalIgnoreCase);
			txtMinimum.Text = axis.Minimum.ToString(CultureInfo.InvariantCulture);
			if (txtMinimum.Text == "NaN")
			{
				txtMinimum.Text = "";
			}
			txtMaximum.Text = axis.Maximum.ToString(CultureInfo.InvariantCulture);
			if (txtMaximum.Text == "NaN")
			{
				txtMaximum.Text = "";
			}
			chkShowMajorGridlines.Checked = axis.MajorGrid.Enabled;
			txtMajorGridlinesInterval.Text = ((axis.Interval > 0.0) ? axis.Interval.ToString(CultureInfo.InvariantCulture) : "");
			ddlMajorGridlinesIntervalType.SelectedValue = axis.IntervalType.ToString();
			ddlMajorGridlinesTickmark.SelectedValue = (axis.MajorGrid.Enabled ? axis.MajorTickMark.TickMarkStyle.ToString() : "None");
			chkShowMinorGridlines.Checked = axis.MinorGrid.Enabled;
			txtMinorGridlinesInterval.Text = ((axis.MinorGrid.Interval > 0.0) ? axis.MinorGrid.Interval.ToString(CultureInfo.InvariantCulture) : "");
			ddlMajorGridlinesIntervalType.SelectedValue = axis.MinorGrid.IntervalType.ToString();
			ddlMinorGridlinesTickmark.SelectedValue = (axis.MinorGrid.Enabled ? axis.MinorTickMark.TickMarkStyle.ToString() : "None");
		}
	}

	public void SaveUI(Axis axis)
	{
		Verify.ArgumentNotNull(axis, "axis", 0u, ULSCat.msoulscat_mosschart);
		axis.Enabled = (AxisEnabled)Enum.Parse(typeof(AxisEnabled), ddlEnabled.SelectedValue);
		if (axis.Enabled == AxisEnabled.False)
		{
			return;
		}
		if (chkShowTitle.Checked)
		{
			axis.Title = txtTitle.Text;
			axis.TitleFont = fontPickerAxisTitle.SelectedFont;
			axis.TitleForeColor = colorPickerAxisTitle.SelectedColor;
			axis.TitleAlignment = (StringAlignment)Enum.Parse(typeof(StringAlignment), ddlTitleAlign.SelectedValue);
		}
		else
		{
			axis.Title = "";
		}
		axis.LabelStyle.Enabled = chkShowAxisLabels.Checked;
		if (axis.LabelStyle.Enabled)
		{
			axis.LabelStyle.Font = fontPickerAxisLabels.SelectedFont;
			axis.LabelStyle.ForeColor = colorPickerAxisLabels.SelectedColor;
			axis.LabelStyle.Format = formatPickerAxisLabels.Format;
		}
		axis.IsInterlaced = chkInterlaced.Checked;
		axis.IsStartedFromZero = chkStartFromZero.Checked;
		axis.IsLogarithmic = chkLogarithmicScale.Checked;
		axis.IsMarginVisible = chkSideMargins.Checked;
		axis.IsReversed = chkReversed.Checked;
		axis.ScaleBreakStyle.Enabled = chkScaleBreaks.Checked;
		try
		{
			axis.Minimum = Convert.ToDouble(txtMinimum.Text, CultureInfo.InvariantCulture);
		}
		catch
		{
			try
			{
				axis.Minimum = Convert.ToDouble(Convert.ToDateTime(txtMinimum.Text, CultureInfo.InvariantCulture), CultureInfo.InvariantCulture);
			}
			catch
			{
				axis.Minimum = double.NaN;
			}
		}
		try
		{
			axis.Maximum = Convert.ToDouble(txtMaximum.Text, CultureInfo.InvariantCulture);
		}
		catch
		{
			try
			{
				axis.Maximum = Convert.ToDouble(Convert.ToDateTime(txtMaximum.Text, CultureInfo.InvariantCulture), CultureInfo.InvariantCulture);
			}
			catch
			{
				axis.Maximum = double.NaN;
			}
		}
		axis.MajorGrid.Enabled = chkShowMajorGridlines.Checked;
		try
		{
			axis.Interval = Convert.ToDouble(txtMajorGridlinesInterval.Text, CultureInfo.InvariantCulture);
		}
		catch
		{
			axis.Interval = 0.0;
		}
		axis.IntervalType = (DateTimeIntervalType)Enum.Parse(typeof(DateTimeIntervalType), ddlMajorGridlinesIntervalType.SelectedValue);
		axis.MajorTickMark.TickMarkStyle = (TickMarkStyle)Enum.Parse(typeof(TickMarkStyle), ddlMajorGridlinesTickmark.SelectedValue);
		axis.MajorTickMark.Enabled = axis.MajorTickMark.TickMarkStyle != TickMarkStyle.None;
		axis.MinorGrid.Enabled = chkShowMinorGridlines.Checked;
		try
		{
			axis.MinorGrid.Interval = Convert.ToDouble(txtMinorGridlinesInterval.Text, CultureInfo.InvariantCulture);
		}
		catch
		{
			axis.MinorGrid.Interval = 0.0;
		}
		axis.MinorGrid.IntervalType = (DateTimeIntervalType)Enum.Parse(typeof(DateTimeIntervalType), ddlMinorGridlinesIntervalType.SelectedValue);
		axis.MinorTickMark.TickMarkStyle = (TickMarkStyle)Enum.Parse(typeof(TickMarkStyle), ddlMinorGridlinesTickmark.SelectedValue);
		axis.MinorTickMark.Enabled = axis.MajorTickMark.TickMarkStyle != TickMarkStyle.None;
	}

	internal static Axis GetAxisByName(ChartArea chartArea, string name)
	{
		return name switch
		{
			"X" => chartArea.AxisX, 
			"Y" => chartArea.AxisY, 
			"X2" => chartArea.AxisX2, 
			"Y2" => chartArea.AxisY2, 
			_ => null, 
		};
	}
}
