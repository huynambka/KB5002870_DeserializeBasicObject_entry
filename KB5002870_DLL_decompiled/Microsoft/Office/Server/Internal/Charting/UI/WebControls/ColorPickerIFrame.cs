using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using Microsoft.Office.Server.Internal.Charting.Utilities;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Internal.Charting.UI.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class ColorPickerIFrame : Page
{
	protected ColorList ColorList1;

	protected void Page_Init(object sender, EventArgs e)
	{
	}

	protected void Page_Load(object sender, EventArgs e)
	{
		if (!base.IsPostBack)
		{
			try
			{
				ColorList1.EditBoxColorId = base.Request["editBoxColor"];
				ColorList1.DivFrameColorId = base.Request["divFrameColor"];
				ColorList1.SelectedColor = base.Request["color"];
				ColorList1.ImageId = base.Request["image"];
				ColorList1.ResourcePath = Constant.Path.WebControlResourcesUrl;
				ColorList1.CssClass = base.Request["cssClass"];
			}
			catch
			{
			}
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		base.CreateChildControls();
		HtmlGenericControl htmlGenericControl = new HtmlGenericControl();
		htmlGenericControl.TagName = "script";
		htmlGenericControl.Attributes["type"] = "text/javascript";
		htmlGenericControl.Attributes["src"] = Constant.Path.WebControlResourcesUrl + "/PickersScript.js";
		Controls.Add(htmlGenericControl);
		HtmlLink htmlLink = new HtmlLink();
		htmlLink.Href = Constant.Path.CoreCssUrl;
		htmlLink.Attributes["rel"] = "stylesheet";
		htmlLink.Attributes["type"] = "text/css";
		base.Header.Controls.Add(htmlLink);
	}
}
