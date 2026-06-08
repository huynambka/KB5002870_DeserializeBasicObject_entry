using System;
using System.ComponentModel;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.RecordsManagement.Preservation;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Discovery.WebControls;

[DefaultProperty("Text")]
[ToolboxData("<{0}:ComplianceTimeBasedHoldControl runat=server></{0}:ComplianceTimeBasedHoldControl>")]
public class ComplianceTimeBasedHoldControl : WebControl
{
	internal const string DiscoverySources = "Discovery_Sources";

	private const string HiddenConstraints = "HiddenConstraints";

	internal const string DiscoveryProperties = "Discovery_Properties";

	internal const string SharePointDPSourcesXmlString = "Discovery_Sharepoint_Xml";

	private TextBox timePeriodTextBox;

	private DropDownList timePeriodTypeDropDown;

	private RadioButton disableHoldRadioButton;

	private RadioButton holdItemRelativeToModifiedRadioButton;

	private RadioButton holdItemRelativeToCreatedRadioButton;

	public int TimePeriod
	{
		get
		{
			if (!int.TryParse(timePeriodTextBox.Text, out var result))
			{
				return 0;
			}
			return result;
		}
		set
		{
			timePeriodTextBox.Text = value.ToString(CultureInfo.CurrentCulture);
		}
	}

	public HoldPeriodType ItemHoldPeriodType
	{
		get
		{
			if (timePeriodTypeDropDown.SelectedItem == null || !Enum.TryParse<HoldPeriodType>(timePeriodTypeDropDown.SelectedValue, out var result))
			{
				return HoldPeriodType.Year;
			}
			return result;
		}
		set
		{
			switch (value)
			{
			case HoldPeriodType.Year:
				timePeriodTypeDropDown.Items[0].Selected = true;
				break;
			case HoldPeriodType.Month:
				timePeriodTypeDropDown.Items[1].Selected = true;
				break;
			case HoldPeriodType.Day:
				timePeriodTypeDropDown.Items[2].Selected = true;
				break;
			}
		}
	}

	public HoldPeriodSourceType HoldSource
	{
		get
		{
			if (holdItemRelativeToCreatedRadioButton.Checked)
			{
				return HoldPeriodSourceType.Created;
			}
			if (holdItemRelativeToModifiedRadioButton.Checked)
			{
				return HoldPeriodSourceType.Modified;
			}
			return HoldPeriodSourceType.Disabled;
		}
		set
		{
			switch (value)
			{
			case HoldPeriodSourceType.Created:
				holdItemRelativeToCreatedRadioButton.Checked = true;
				break;
			case HoldPeriodSourceType.Modified:
				holdItemRelativeToModifiedRadioButton.Checked = true;
				break;
			case HoldPeriodSourceType.Disabled:
				disableHoldRadioButton.Checked = true;
				break;
			}
		}
	}

	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		Label label = new Label();
		label.Text = SPUtility.GetLocalizedString("$Resources:dlccore,TbhTimePeriod;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
		Controls.Add(label);
		Controls.Add(new LiteralControl("<br />"));
		timePeriodTextBox = new TextBox();
		Controls.Add(timePeriodTextBox);
		Controls.Add(new LiteralControl("&nbsp;"));
		timePeriodTypeDropDown = new DropDownList();
		timePeriodTypeDropDown.Items.Add(new ListItem(SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryItemHoldPeriodType_Years;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID), HoldPeriodType.Year.ToString()));
		timePeriodTypeDropDown.Items.Add(new ListItem(SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryItemHoldPeriodType_Months;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID), HoldPeriodType.Month.ToString()));
		timePeriodTypeDropDown.Items.Add(new ListItem(SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryItemHoldPeriodType_Days;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID), HoldPeriodType.Day.ToString()));
		Controls.Add(timePeriodTypeDropDown);
		Controls.Add(new LiteralControl("<br />"));
		Label label2 = new Label();
		label2.Text = SPUtility.GetLocalizedString("$Resources:dlccore,TbhHoldOptions;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
		Controls.Add(label2);
		Controls.Add(new LiteralControl("<br />"));
		holdItemRelativeToCreatedRadioButton = new RadioButton();
		holdItemRelativeToCreatedRadioButton.Text = SPUtility.GetLocalizedString("$Resources:dlccore,sourceGroupPreserveItemHoldPeriodCreatedRadioLabel;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
		holdItemRelativeToCreatedRadioButton.GroupName = "radioPreserveEnabled";
		Controls.Add(holdItemRelativeToCreatedRadioButton);
		Controls.Add(new LiteralControl("<br />"));
		holdItemRelativeToModifiedRadioButton = new RadioButton();
		holdItemRelativeToModifiedRadioButton.Text = SPUtility.GetLocalizedString("$Resources:dlccore,sourceGroupPreserveItemHoldPeriodModifiedRadioLabel;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
		holdItemRelativeToModifiedRadioButton.GroupName = "radioPreserveEnabled";
		Controls.Add(holdItemRelativeToModifiedRadioButton);
		Controls.Add(new LiteralControl("<br />"));
		disableHoldRadioButton = new RadioButton();
		disableHoldRadioButton.Text = SPUtility.GetLocalizedString("$Resources:dlccore,sourceGroupPreserveDisabledRadioLabel;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
		disableHoldRadioButton.GroupName = "radioPreserveEnabled";
		Controls.Add(disableHoldRadioButton);
	}

	protected override void OnPreRender(EventArgs e)
	{
		ScriptLink.RegisterOnDemand(Page, "SP.js", false);
		ScriptLink.RegisterScriptAfterUI(Page, "EDiscovery.SourcePickerControl.js", false);
		ScriptLink.RegisterOnDemand(Page, "Discovery.Resources.resx", false);
		string text = "EDiscoverySourcePickerControlIncludeOnce";
		SPPageContentManager.RegisterStartupScript(Page, GetType(), text, GetJavascriptBlock());
		base.OnPreRender(e);
	}

	private string GetJavascriptBlock()
	{
		return "function isRadioButtonChecked(id)\r\n            {\r\n                var r = $get(id);\r\n                return r && r.checked;\r\n            }\r\n            function formatDate(d)\r\n            {\r\n                return (d.getMonth() + 1) + '/' + d.getDate() + '/' + d.getFullYear();\r\n            }\r\n            function getDateQuery()\r\n            {\r\n                var date = new Date();\r\n                var text = $get('" + timePeriodTextBox.ClientID + "').value;\r\n\r\n                if (text)\r\n                {\r\n                    var unitsDropDown = $get('" + timePeriodTypeDropDown.ClientID + "');\r\n                    if (unitsDropDown.value == 'Day')\r\n                    {\r\n                        date.setDate(date.getDate() - text);\r\n                    }\r\n                    else if (unitsDropDown.value == 'Month')\r\n                    {\r\n                        date.setMonth(date.getMonth()-text)\r\n                    }\r\n                    else if (unitsDropDown.value == 'Year')\r\n                    {\r\n                        date.setFullYear(date.getFullYear()-text)\r\n                    }\r\n\r\n                    if (isRadioButtonChecked('" + holdItemRelativeToCreatedRadioButton.ClientID + "'))\r\n                    {\r\n                        return 'Created>=' + formatDate(date);\r\n                    }\r\n                    else if (isRadioButtonChecked('" + holdItemRelativeToModifiedRadioButton.ClientID + "'))\r\n                    {\r\n                        return '(LastModifiedTime>=' + formatDate(date) + ' OR Created>=' + formatDate(date) + ')';\r\n                    }\r\n                    else\r\n                    {\r\n                        return '';\r\n                    }\r\n                }\r\n            }\r\n            function markSourcePickerLoaded()\r\n            {\r\n                Discovery.SourcePickerControl.registerTimeBasedQueryOnSDP();\r\n            }\r\n            function loadSourcePicker()\r\n            {\r\n                EnsureScript('EDiscovery.SourcePickerControl.js', typeof(EDiscovery), null);\r\n                ExecuteOrDelayUntilScriptLoaded(markSourcePickerLoaded, 'EDiscovery.SourcePickerControl.js');\r\n            }\r\n            var app = Sys.Application;\r\n            app.add_load(loadSourcePicker);\r\n                    ";
	}
}
