using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.DataVisualization.Charting;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Internal.Charting.Utilities;
using Microsoft.Office.Server.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Internal.Charting.UI.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class PropertiesSizeType : UserControl, IHasLocalResources
{
	protected TextBox txtHeight;

	protected TextBox txtWidth;

	protected CustomValidator valcustHeight;

	protected CustomValidator valcustWidth;

	protected ImageDropDownList ddlImageType;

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
			txtWidth.Attributes.Add("onchange", chartPreview.GetCallbackFunction("Width", txtWidth));
			txtHeight.Attributes.Add("onchange", chartPreview.GetCallbackFunction("Height", txtHeight));
		}
	}

	private void BindLists()
	{
		ResourceHelper.BindImageListControlToEnumUsingGlobalResources(typeof(ChartImageType), ddlImageType, "PropertiesSizeType_ascx_ddlImageType");
		ddlImageType.Items.Remove("Emf");
	}

	public void LoadUI(ChartWebPart chartWebPart)
	{
		Verify.ArgumentNotNull(chartWebPart, "chartWebPart", 0u, ULSCat.msoulscat_mosschart);
		txtWidth.Text = chartWebPart.Chart.Width.ToString();
		txtHeight.Text = chartWebPart.Chart.Height.ToString();
		ddlImageType.SelectedValues = chartWebPart.Chart.ImageType.ToString();
	}

	public void SaveUI(ChartWebPart chartWebPart)
	{
		Verify.ArgumentNotNull(chartWebPart, "chartWebPart", 0u, ULSCat.msoulscat_mosschart);
		try
		{
			chartWebPart.Chart.Width = Unit.Parse(txtWidth.Text, CultureInfo.InvariantCulture);
		}
		catch
		{
			valcustWidth.IsValid = false;
		}
		try
		{
			chartWebPart.Chart.Height = Unit.Parse(txtHeight.Text, CultureInfo.InvariantCulture);
		}
		catch
		{
			valcustWidth.IsValid = false;
		}
		chartWebPart.Chart.ImageType = (ChartImageType)Enum.Parse(typeof(ChartImageType), ddlImageType.SelectedValues);
	}
}
