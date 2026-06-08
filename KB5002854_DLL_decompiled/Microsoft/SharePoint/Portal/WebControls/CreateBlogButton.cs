using System;
using System.Collections.Specialized;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("This control has been integrated into the Sharing Center Web Part.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class CreateBlogButton : SPLinkButton
{
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		if (!(((Control)(object)this).Page is IPersonalPage))
		{
			((Control)(object)this).Visible = false;
			return;
		}
		SPSite personalSite = ((IPersonalPage)((Control)(object)this).Page).PersonalSite;
		if (personalSite == null)
		{
			((Control)(object)this).Visible = false;
			return;
		}
		string value = ((StringDictionary)(object)personalSite.RootWeb.Properties)["urn:schemas-microsoft-com:sharepoint:portal:profile:BlogWebId"];
		_ = Guid.Empty;
		if (!string.IsNullOrEmpty(value))
		{
			((Control)(object)this).Visible = false;
		}
	}

	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		((SPLinkButton)this).Text = StringResourceManager.GetString((LocStringId)7228);
		((SPLinkButton)this).NavigateUrl = ResourceFilePath.GetResourceFileUrl(ResourceFileContext.LayoutsPageWithSubWeb, "MySite.aspx") + "?Blog=1";
		((SPLinkButton)this).OnPreRender(e);
	}
}
