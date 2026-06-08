using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Mobile.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPMobileNavigationMaskPanel : Panel
{
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		base.Attributes.Add("class", "mb-mask-panel");
		base.Attributes.Add("id", "mb-mask-panel-id");
		base.Attributes.Add("style", "display:none");
		base.Attributes.Add("onclick", "AdvPanelClose('mb-cmd-panel-id'), AdvPanelClose('mb-nav-panel-id'), AdvPanelClose('mb-mask-panel-id')");
	}
}
