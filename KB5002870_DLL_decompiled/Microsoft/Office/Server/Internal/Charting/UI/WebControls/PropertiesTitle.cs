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
public class PropertiesTitle : UserControl, IHasLocalResources
{
	protected CheckBox chkShowChartTitle;

	protected TextBox txtChartTitle;

	protected Microsoft.Office.Server.Internal.Charting.UI.WebControls.Dialogs.FontPicker fontPickerChartTitle;

	protected Microsoft.Office.Server.Internal.Charting.UI.WebControls.Dialogs.ColorPicker colorPickerChartTitle;

	protected PositionSelector ctlPositionSelectorTitle;

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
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
			chkShowChartTitle.Attributes.Add("onclick", string.Format(CultureInfo.InvariantCulture, "ShowHideClass(document.getElementById('{0}').checked, 'rowTitleDetails');", new object[1] { chkShowChartTitle.ClientID }) + chartPreview.GetCallbackFunction("ShowChartTitle", chkShowChartTitle, "checked"));
			txtChartTitle.Attributes.Add("onchange", chartPreview.GetCallbackFunction("ChartTitle", txtChartTitle));
			fontPickerChartTitle.OnChangeJS = chartPreview.GetCallbackFunction("ChartTitleFont", fontPickerChartTitle);
			colorPickerChartTitle.OnChangeJS = chartPreview.GetCallbackFunction("ChartTitleFontColor", colorPickerChartTitle.ClientID + "_ARGB", "value");
			ctlPositionSelectorTitle.SetCallbackFunctions("PositionSelectorTitle", chartPreview);
		}
	}

	public void LoadUI(Title title)
	{
		Verify.ArgumentNotNull(title, "title", 0u, ULSCat.msoulscat_mosschart);
		chkShowChartTitle.Checked = title.Visible && !string.IsNullOrEmpty(title.Text);
		txtChartTitle.Text = title.Text;
		fontPickerChartTitle.SelectedFont = title.Font;
		colorPickerChartTitle.SelectedColor = title.ForeColor;
		ctlPositionSelectorTitle.LoadUI(title);
	}

	public void SaveUI(Title title)
	{
		Verify.ArgumentNotNull(title, "title", 0u, ULSCat.msoulscat_mosschart);
		title.Visible = chkShowChartTitle.Checked;
		title.Text = txtChartTitle.Text;
		title.Font = fontPickerChartTitle.SelectedFont;
		title.ForeColor = colorPickerChartTitle.SelectedColor;
		ctlPositionSelectorTitle.SaveUI(title);
	}
}
