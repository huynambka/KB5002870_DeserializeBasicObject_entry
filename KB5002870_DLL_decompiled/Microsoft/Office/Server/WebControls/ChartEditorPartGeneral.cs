using System;
using System.Web.UI.DataVisualization.Charting;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Server.Internal.Charting.UI.WebControls.Dialogs;
using Microsoft.Office.Server.Internal.Charting.Utilities;
using Microsoft.Office.Server.Internal.Charting.WebParts.Resources;

namespace Microsoft.Office.Server.WebControls;

internal class ChartEditorPartGeneral : ChartToolPartBase
{
	private Table table;

	private DropDownList dropDownListTheme;

	private HtmlInputHidden themeFlag;

	private DropDownList dropDownListFrameStyle;

	private HtmlInputHidden chartTypeFlag;

	private TextBox textBoxTitle;

	private FontPicker fontPickerTitle;

	public ChartEditorPartGeneral()
	{
		Title = GlobalResources.General;
		ChromeState = PartChromeState.Normal;
	}

	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		try
		{
			HtmlGenericControl htmlGenericControl = new HtmlGenericControl();
			htmlGenericControl.TagName = "script";
			htmlGenericControl.Attributes["src"] = Constant.Path.ContextLayoutsFolder + "/Chart/WebParts/Resources/ChartToolPart.js";
			htmlGenericControl.Attributes["type"] = "text/javascript";
			Controls.Add(htmlGenericControl);
			themeFlag = new HtmlInputHidden();
			themeFlag.Value = "false";
			Controls.Add(themeFlag);
			chartTypeFlag = new HtmlInputHidden();
			chartTypeFlag.Value = "false";
			Controls.Add(chartTypeFlag);
			dropDownListTheme = new DropDownList();
			dropDownListTheme.CssClass = "UserInput";
			dropDownListTheme.Items.Clear();
			foreach (ChartTheme value in Enum.GetValues(typeof(ChartTheme)))
			{
				dropDownListTheme.Items.Add(new ListItem(ResourceHelper.GetMossChartGlobalResource("PropertiesTheme_ascx_ddlChartTheme_" + value), value.ToString()));
			}
			dropDownListFrameStyle = new DropDownList();
			dropDownListFrameStyle.CssClass = "UserInput";
			foreach (BorderSkinStyle value2 in Enum.GetValues(typeof(BorderSkinStyle)))
			{
				dropDownListFrameStyle.Items.Add(new ListItem(ResourceHelper.GetMossChartGlobalResource("PropertiesBackground_ascx_ddlBorderSkinStyle_" + value2), value2.ToString()));
			}
			textBoxTitle = new TextBox();
			textBoxTitle.CssClass = "UserInput";
			fontPickerTitle = new FontPicker();
			fontPickerTitle.Path = ChartWebPart.LayoutsUrl + "/chart/webcontrols/";
			fontPickerTitle.InputCssClass = "UserInput";
			fontPickerTitle.ButtonSize = "18px";
			if (base.ChartWebPart.EditorPartPreview.ChartPreview.Titles.Count == 0)
			{
				fontPickerTitle.Enabled = false;
			}
			Unit width = new Unit(150);
			table = new Table();
			dropDownListTheme.Width = width;
			ChartToolPartBase.AddProperty(table, GlobalResources.Theme, dropDownListTheme);
			dropDownListFrameStyle.Width = width;
			ChartToolPartBase.AddProperty(table, GlobalResources.FrameStyle, dropDownListFrameStyle);
			textBoxTitle.Width = width;
			ChartToolPartBase.AddProperty(table, GlobalResources.Title, textBoxTitle);
			ChartToolPartBase.AddProperty(table, GlobalResources.TitleFont, fontPickerTitle);
			Controls.Add(table);
			dropDownListTheme.Attributes["onchange"] = "OnThemeChange('" + themeFlag.ClientID + "');" + base.ChartWebPart.EditorPartPreview.GetCallbackCommand("Theme", dropDownListTheme);
			dropDownListFrameStyle.Attributes["onChange"] = base.ChartWebPart.EditorPartPreview.GetCallbackCommand("BorderSkin.SkinStyle", dropDownListFrameStyle);
			textBoxTitle.Attributes["onblur"] = base.ChartWebPart.EditorPartPreview.GetCallbackCommand("ChartTitle", textBoxTitle);
			fontPickerTitle.OnChangeJS = base.ChartWebPart.EditorPartPreview.GetCallbackCommand("TitleFont", fontPickerTitle);
		}
		catch (Exception exception)
		{
			base.ChartWebPart.ErrorSummary.AddException(exception);
		}
	}

	public override void SyncChanges()
	{
		try
		{
			dropDownListTheme.SelectedValue = ChartHelper.FindCurrentTheme(base.ChartWebPart.EditorPartPreview.ChartPreview).ToString();
			dropDownListFrameStyle.SelectedValue = base.ChartWebPart.EditorPartPreview.ChartPreview.BorderSkin.SkinStyle.ToString();
			if (base.ChartWebPart.EditorPartPreview.ChartPreview.Titles.Count > 0)
			{
				textBoxTitle.Text = base.ChartWebPart.EditorPartPreview.ChartPreview.Titles[0].Text;
				fontPickerTitle.SelectedFont = base.ChartWebPart.EditorPartPreview.ChartPreview.Titles[0].Font;
			}
			else
			{
				fontPickerTitle.Enabled = false;
			}
		}
		catch (Exception exception)
		{
			base.ChartWebPart.ErrorSummary.AddException(exception);
		}
	}

	public override bool ApplyChanges()
	{
		ApplyChanges(base.ChartWebPart.Chart);
		return true;
	}

	internal void ApplyChanges(Chart chart)
	{
		if (dropDownListTheme.SelectedValue != null && themeFlag.Value == "true")
		{
			Transparency transparency = ChartHelper.FindCurrentTransparency(chart);
			ChartHelper.ApplyTheme(chart, dropDownListTheme.SelectedValue);
			ChartHelper.ApplyTransparency(chart, transparency);
		}
		if (dropDownListFrameStyle.SelectedValue != null)
		{
			chart.BorderSkin.SkinStyle = (BorderSkinStyle)Enum.Parse(typeof(BorderSkinStyle), dropDownListFrameStyle.SelectedValue);
		}
		if (string.IsNullOrEmpty(textBoxTitle.Text))
		{
			if (chart.Titles.Count > 0)
			{
				chart.Titles.RemoveAt(0);
			}
			return;
		}
		if (chart.Titles.Count == 0)
		{
			chart.Titles.Add(textBoxTitle.Text);
		}
		chart.Titles[0].Text = textBoxTitle.Text;
		chart.Titles[0].Font = fontPickerTitle.SelectedFont;
		chart.Titles[0].Visible = true;
	}
}
