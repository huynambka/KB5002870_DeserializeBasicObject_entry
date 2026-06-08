using System;
using System.Globalization;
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
public class FontPickerIFrame : Page
{
	protected FontList FontList1;

	protected void Page_Load(object sender, EventArgs e)
	{
		if (!base.IsPostBack)
		{
			try
			{
				FontList1.ResourcePath = Constant.Path.WebControlResourcesUrl;
				FontList1.SelectedFontName = base.Request["fontName"];
				FontList1.SelectedFontSize = float.Parse(base.Request["fontSize"], CultureInfo.InvariantCulture);
				FontList1.SelectedFontColor = base.Request["fontColor"];
				FontList1.IsBold = bool.Parse(base.Request["bold"]);
				FontList1.IsItalic = bool.Parse(base.Request["italic"]);
				FontList1.IsUnderline = bool.Parse(base.Request["underline"]);
				FontList1.IsStrikeout = bool.Parse(base.Request["strikeout"]);
				FontList1.FontNameControlID = base.Request["fontNameControl"];
				FontList1.FontSizeControlID = base.Request["fontSizeControl"];
				FontList1.FontColorControlID = base.Request["fontColorControl"];
				FontList1.BoldControlID = base.Request["boldControl"];
				FontList1.ItalicControlID = base.Request["italicControl"];
				FontList1.UnderlineControlID = base.Request["underlineControl"];
				FontList1.StrikeoutControlID = base.Request["strikeoutControl"];
				FontList1.IFrameFontId = base.Request["iFrameFont"];
				FontList1.ImageId = base.Request["imageID"];
				FontList1.InputCssClass = base.Request["inputCssClass"];
				FontList1.LabelCssClass = base.Request["labelCssClass"];
				FontList1.ShowColor = bool.Parse(base.Request["showColor"]);
				FontList1.ApplyId = base.Request["apply"];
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
		HtmlLink htmlLink = new HtmlLink();
		htmlLink.Href = Constant.Path.CoreCssUrl;
		htmlLink.Attributes["rel"] = "stylesheet";
		htmlLink.Attributes["type"] = "text/css";
		base.Header.Controls.Add(htmlLink);
	}
}
