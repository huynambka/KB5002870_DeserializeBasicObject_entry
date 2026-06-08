using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.DataVisualization.Charting;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Internal.Charting.Utilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Internal.Charting.UI.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class PropertiesDataMarker : UserControl, IHasLocalResources
{
	protected PlaceHolder pnlMarkersNotAvailable;

	protected PlaceHolder pnlMarkersAvailable;

	protected CheckBox chkVisible;

	protected DropDownList ddlStyle;

	protected TextBox txtSize;

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (!base.IsPostBack)
		{
			BindLists();
		}
		Page.ClientScript.RegisterClientScriptBlock(Page.GetType(), "jsHelpers", "<script type=\"text/javascript\" language=\"javascript\" src=\"scripts/jsHelpers.js\"></script>\n\r");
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
			chkVisible.Attributes.Add("onclick", "ShowHideClass(this.checked, 'rowDataMarkerDetails');" + chartPreview.GetCallbackFunction(string.Format(CultureInfo.InvariantCulture, "'DataMarkerStyle::'+document.getElementById('{0}').checked+'::'+document.getElementById('{1}').value", new object[2] { chkVisible.ClientID, ddlStyle.ClientID })));
			ddlStyle.Attributes.Add("onclick", chartPreview.GetCallbackFunction(string.Format(CultureInfo.InvariantCulture, "'DataMarkerStyle::'+document.getElementById('{0}').checked+'::'+document.getElementById('{1}').value", new object[2] { chkVisible.ClientID, ddlStyle.ClientID })));
			txtSize.Attributes.Add("onchange", chartPreview.GetCallbackFunction("DataMarkerSize", txtSize));
		}
	}

	private void BindLists()
	{
		ResourceHelper.BindListControlToEnumUsingGlobalResources(typeof(MarkerStyle), ddlStyle, "PropertiesDataMarker_ascx_ddlStyle");
		ddlStyle.Items.Remove("None");
	}

	public void LoadUI(Series series)
	{
		Verify.ArgumentNotNull(series, "series", 0u, ULSCat.msoulscat_mosschart);
		switch (series.ChartType)
		{
		case SeriesChartType.StackedBar:
		case SeriesChartType.StackedBar100:
		case SeriesChartType.StackedColumn:
		case SeriesChartType.StackedColumn100:
		case SeriesChartType.StackedArea:
		case SeriesChartType.StackedArea100:
		case SeriesChartType.Pie:
		case SeriesChartType.Doughnut:
		case SeriesChartType.Funnel:
		case SeriesChartType.Pyramid:
			pnlMarkersAvailable.Visible = false;
			pnlMarkersNotAvailable.Visible = true;
			return;
		}
		pnlMarkersAvailable.Visible = true;
		pnlMarkersNotAvailable.Visible = false;
		if (series.MarkerStyle == MarkerStyle.None)
		{
			chkVisible.Checked = false;
		}
		else
		{
			chkVisible.Checked = true;
			ddlStyle.SelectedValue = series.MarkerStyle.ToString();
		}
		txtSize.Text = series.MarkerSize.ToString(CultureInfo.InvariantCulture);
	}

	public void SaveUI(Series series)
	{
		Verify.ArgumentNotNull(series, "series", 0u, ULSCat.msoulscat_mosschart);
		if (pnlMarkersAvailable.Visible)
		{
			series.MarkerStyle = (chkVisible.Checked ? ((MarkerStyle)Enum.Parse(typeof(MarkerStyle), ddlStyle.SelectedValue)) : MarkerStyle.None);
			series.MarkerSize = Convert.ToInt32(txtSize.Text, CultureInfo.InvariantCulture);
		}
	}
}
