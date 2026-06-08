using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[NonVisualControl]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class AccessibilityControl : Control
{
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter writer)
	{
		SPWeb sPWeb = ((SPContext.Current != null) ? SPContext.Current.Web : null);
		if (sPWeb != null && sPWeb.Site.Features[new Guid("F6924D36-2FA8-4f0b-B16D-06B7250180FA")] != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.Accessibility))
		{
			ScriptLink.ScriptLinkInfo scriptLinkInfo = new ScriptLink.ScriptLinkInfo(null, "sp.accessibility.js", localizable: false, defer: false, loadAfterUI: false, null);
			string url = scriptLinkInfo.ToScriptUrl(Page);
			SPPageContentManager.RegisterClientScriptInclude(this, GetType(), ClientID + "accessibilityaontrolscript", url);
		}
	}
}
