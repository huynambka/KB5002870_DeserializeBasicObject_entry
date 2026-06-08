using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020021FD RID: 8701
	[NonVisualControl]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class AccessibilityControl : Control
	{
		// Token: 0x06015583 RID: 87427 RVA: 0x00836F90 File Offset: 0x00835190
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter writer)
		{
			SPWeb spweb = ((SPContext.Current != null) ? SPContext.Current.Web : null);
			if (spweb == null)
			{
				return;
			}
			if (spweb.Site.Features[new Guid("F6924D36-2FA8-4f0b-B16D-06B7250180FA")] != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.Accessibility))
			{
				ScriptLink.ScriptLinkInfo scriptLinkInfo = new ScriptLink.ScriptLinkInfo(null, "sp.accessibility.js", false, false, false, null, false, false, null, false, null);
				string text = scriptLinkInfo.ToScriptUrl(this.Page);
				SPPageContentManager.RegisterClientScriptInclude(this, base.GetType(), this.ClientID + "accessibilityaontrolscript", text);
			}
		}
	}
}
