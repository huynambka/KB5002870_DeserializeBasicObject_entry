using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x0200259C RID: 9628
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMobileNavigationMaskPanel : Panel
	{
		// Token: 0x0601789C RID: 96412 RVA: 0x008F6BB4 File Offset: 0x008F4DB4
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
}
