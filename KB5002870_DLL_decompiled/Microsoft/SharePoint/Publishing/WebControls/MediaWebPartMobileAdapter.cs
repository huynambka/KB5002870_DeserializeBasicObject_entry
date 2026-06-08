using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.MobileControls;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Publishing.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class MediaWebPartMobileAdapter : WebPartMobileAdapter
{
	public MediaWebPart Control
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return ((WebPartMobileAdapter)this).Control as MediaWebPart;
		}
	}

	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	protected override void CreateControlsForSummaryView()
	{
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Expected O, but got Unknown
		Image image = ((WebPartMobileAdapter)this).CreateWebPartIcon((WebPartIconLink)0);
		image.BreakAfter = false;
		((WebPartMobileAdapter)this).Controls.Add(image);
		((WebPartMobileAdapter)this).Controls.Add(((WebPartMobileAdapter)this).CreateWebPartLabel());
		if (!Control.Hidden && !string.IsNullOrEmpty(Control.MediaSource))
		{
			HtmlControl htmlControl = new HtmlGenericControl("video");
			htmlControl.Attributes["src"] = Control.MediaSource;
			if (!string.IsNullOrEmpty(Control.PreviewImageSource))
			{
				htmlControl.Attributes["poster"] = Control.PreviewImageSource;
			}
			htmlControl.Attributes["width"] = Control.Width.Value.ToString(CultureInfo.InvariantCulture);
			htmlControl.Attributes["height"] = Control.Height.Value.ToString(CultureInfo.InvariantCulture);
			htmlControl.Attributes["controls"] = string.Empty;
			if (Control.AutoPlay)
			{
				htmlControl.Attributes["autoplay"] = string.Empty;
			}
			if (Control.Loop)
			{
				htmlControl.Attributes["loop"] = string.Empty;
			}
			ControlCollection controls = htmlControl.Controls;
			SPMobileLink val = new SPMobileLink();
			((Link)(object)val).NavigateUrl = Control.MediaSource;
			((TextControl)(object)val).Text = Resources.GetString("PlayMediaLinkTip");
			controls.Add((Control)(object)val);
			((WebPartMobileAdapter)this).Controls.Add(htmlControl);
		}
	}
}
