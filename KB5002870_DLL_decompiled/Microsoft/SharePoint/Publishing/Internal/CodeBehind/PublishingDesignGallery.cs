using System;
using System.Security.Permissions;
using System.Web.UI;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.CodeBehind;

[MdsCompliant(IsCompliant = true)]
[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class PublishingDesignGallery : UserControl
{
	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (PublishingThemingUtilities.ContextWebIsInheritingTheme)
		{
			PublishingThemingUtilities.AddThemeInheritanceWarningStatusBarToPage(this);
			string text = "var g_desgal_hideCurrentItem = true;";
			SPPageContentManager.RegisterStartupScript((Control)this, typeof(PublishingDesignGallery), "ThemeInheritanceHideCurrentItem", text);
		}
	}
}
