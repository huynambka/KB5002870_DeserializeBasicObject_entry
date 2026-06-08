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
public class Properties3D : UserControl, IHasLocalResources
{
	protected CheckBox chk3DEnabled;

	protected CheckBox chk3DClustered;

	protected CheckBox chk3DRightAngleAxes;

	protected TextBox txt3DRotationAroundXAxis;

	protected TextBox txt3DRotationAroundYAxis;

	protected TextBox txt3DPerspective;

	protected RadioButtonList rbl3DLight;

	protected TextBox txtWallThinkness;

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
			chk3DEnabled.Attributes.Add("onclick", "ShowHideClass(this.checked, 'row3dDetails');" + chartPreview.GetCallbackFunction("3DEnabled", chk3DEnabled, "checked"));
			chk3DClustered.Attributes.Add("onclick", chartPreview.GetCallbackFunction("3DClustered", chk3DClustered, "checked"));
			chk3DRightAngleAxes.Attributes.Add("onclick", chartPreview.GetCallbackFunction("3DRightAngleAxes", chk3DRightAngleAxes, "checked"));
			txt3DRotationAroundXAxis.Attributes.Add("onchange", chartPreview.GetCallbackFunction("3DRotationAroundXAxis", txt3DRotationAroundXAxis, "value"));
			txt3DRotationAroundYAxis.Attributes.Add("onchange", chartPreview.GetCallbackFunction("3DRotationAroundYAxis", txt3DRotationAroundYAxis, "value"));
			txt3DPerspective.Attributes.Add("onchange", chartPreview.GetCallbackFunction("3DPerspective", txt3DPerspective, "value"));
			txtWallThinkness.Attributes.Add("onchange", chartPreview.GetCallbackFunction("3DWallThickness", txtWallThinkness, "value"));
			rbl3DLight.Attributes.Add("onclick", chartPreview.GetCallbackFunction(string.Format(CultureInfo.InvariantCulture, "'3DLight::'+GetRadioButtonListValue('{0}')", new object[1] { rbl3DLight.ClientID.Replace('_', '$') })));
		}
	}

	private void BindLists()
	{
		ResourceHelper.BindListControlToEnumUsingGlobalResources(typeof(LightStyle), rbl3DLight, "Properties3D_ascx_rbl3DLight");
	}

	public void LoadUI(ChartArea chartArea)
	{
		Verify.ArgumentNotNull(chartArea, "chartArea", 0u, ULSCat.msoulscat_mosschart);
		chk3DEnabled.Checked = chartArea.Area3DStyle.Enable3D;
		chk3DClustered.Checked = chartArea.Area3DStyle.IsClustered;
		chk3DRightAngleAxes.Checked = chartArea.Area3DStyle.IsRightAngleAxes;
		txt3DRotationAroundXAxis.Text = chartArea.Area3DStyle.Inclination.ToString(CultureInfo.InvariantCulture);
		txt3DRotationAroundYAxis.Text = chartArea.Area3DStyle.Rotation.ToString(CultureInfo.InvariantCulture);
		txt3DPerspective.Text = chartArea.Area3DStyle.Perspective.ToString(CultureInfo.InvariantCulture);
		rbl3DLight.SelectedValue = chartArea.Area3DStyle.LightStyle.ToString();
		txtWallThinkness.Text = chartArea.Area3DStyle.WallWidth.ToString(CultureInfo.InvariantCulture);
	}

	public void SaveUI(ChartArea chartArea)
	{
		Verify.ArgumentNotNull(chartArea, "chartArea", 0u, ULSCat.msoulscat_mosschart);
		chartArea.Area3DStyle.Enable3D = chk3DEnabled.Checked;
		chartArea.Area3DStyle.IsClustered = chk3DClustered.Checked;
		chartArea.Area3DStyle.IsRightAngleAxes = chk3DRightAngleAxes.Checked;
		chartArea.Area3DStyle.Inclination = Convert.ToInt32(txt3DRotationAroundXAxis.Text, CultureInfo.InvariantCulture);
		chartArea.Area3DStyle.Rotation = Convert.ToInt32(txt3DRotationAroundYAxis.Text, CultureInfo.InvariantCulture);
		chartArea.Area3DStyle.Perspective = Convert.ToInt32(txt3DPerspective.Text, CultureInfo.InvariantCulture);
		chartArea.Area3DStyle.LightStyle = (LightStyle)Enum.Parse(typeof(LightStyle), rbl3DLight.SelectedValue, ignoreCase: true);
		chartArea.Area3DStyle.WallWidth = Convert.ToInt32(txtWallThinkness.Text, CultureInfo.InvariantCulture);
	}
}
