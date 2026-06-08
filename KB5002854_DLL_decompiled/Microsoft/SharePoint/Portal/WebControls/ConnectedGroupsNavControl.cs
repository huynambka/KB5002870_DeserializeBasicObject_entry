using System;
using System.Web.UI;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

public class ConnectedGroupsNavControl : Control
{
	protected override void OnLoad(EventArgs e)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected O, but got Unknown
		base.OnLoad(e);
		if (SPContext.Current == null || !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.GroupsAndSitesLinking))
		{
			Visible = false;
			return;
		}
		Controls.Add(new LiteralControl("<div id=\"connectedGroups\"></div>"));
		ScriptBlock val = new ScriptBlock();
		string text = "\r\n                ModuleLink.loadManifest('GroupLinking','groupLinking', function() {\r\n                    require(['odsp-next/roots/GroupLinking'], function(SiteLinkingControls) { \r\n                        SiteLinkingControls.instantiateConnectedGroupsNav();\r\n                    })\r\n                })";
		((Control)(object)val).Controls.Add(new LiteralControl(text));
		Controls.Add((Control)(object)val);
	}
}
