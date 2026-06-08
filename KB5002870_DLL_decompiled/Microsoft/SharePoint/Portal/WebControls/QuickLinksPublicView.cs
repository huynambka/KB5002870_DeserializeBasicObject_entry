using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Serialization;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlRoot(Namespace = "urn:schemas-microsoft-com:sharepoint:portal:quicklinks")]
public class QuickLinksPublicView : QuickLinksMicroView
{
	protected override void OnInit(object sender, EventArgs e)
	{
		base.OnInit(sender, e);
		_TextForNoResults = StringResourceManager.GetString((LocStringId)1970);
	}

	protected override void OnPreRender(object sender, EventArgs e)
	{
		base.OnPreRender(sender, e);
		if ((!(((Control)(object)this).Page is IPersonalPage { Profile: not null, IsProfileError: false } personalPage) || !personalPage.Profile.IsSelf) && _Provider.Count == 0)
		{
			((WebPart)(object)this).Hidden = true;
		}
	}
}
