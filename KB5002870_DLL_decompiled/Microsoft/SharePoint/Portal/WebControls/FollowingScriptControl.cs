using System;
using System.Web.UI;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

public class FollowingScriptControl : Control
{
	protected override void OnPreRender(EventArgs e)
	{
		ScriptLink.RegisterOnDemand(Page, "followingcommon.js", false);
		ScriptLink.RegisterOnDemand(Page, "SP.UI.MySiteCommon.js", false);
		try
		{
			if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SPDocsPostToYammer))
			{
				YammerSwitch.RegisterEnabledStateClientScript(Page);
			}
			SPSocialSwitch.RegisterEnabledStateClientScript(Page);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(3765962u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Unexpected, "FollowingScriptControl: Failure in YammerSwitch.RegisterEnabledStateClientScript or VariantConfiguration.IsExpFeatureToggleEnabled, possible missing flighting enum  Microsoft.SharePoint.Flighting.ExpFeatureId.SPDocsPostToYammer: {0}", ex.ToString());
		}
		base.OnPreRender(e);
	}
}
