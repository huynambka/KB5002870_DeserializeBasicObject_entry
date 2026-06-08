using System;
using System.Web.UI;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

public class GroupsNavControl : UserControl
{
	public string ContainerId { get; set; }

	public bool IsShownOnlyForSelf { get; set; }

	protected override void OnLoad(EventArgs e)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected O, but got Unknown
		base.OnLoad(e);
		if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.GroupsMDSOff) && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.GroupsNavInOneDrive))
		{
			ControlCollection controls = Controls;
			PageRenderMode val = new PageRenderMode();
			val.RenderModeType = (PageRenderModeType)0;
			controls.Add((Control)(object)val);
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		if (IsShownOnlyForSelf)
		{
			UserProfile pageProfile = ProfilePropertyLoader.GetPageProfile(Page);
			if (pageProfile == null || !pageProfile.IsSelf)
			{
				Visible = false;
				return;
			}
		}
		ScriptLink.RegisterOnDemand((Control)this, Page, "group.js", false);
		string text = "function RenderGroupsNav() {\r\n                EnsureScript(\r\n                    'group.js',\r\n                    typeof(SP.UI.Group),\r\n                    function() {\r\n                        {\r\n                            var groupsNav = new SP.UI.Group.GroupsNav('" + ContainerId + "');\r\n                            groupsNav.getGroups();\r\n                        }\r\n                    }\r\n                );}";
		string text2 = "\r\n                if (typeof(_spBodyOnLoadCalled) == 'undefined' || _spBodyOnLoadCalled)\r\n                {\r\n                    window.setTimeout(RenderGroupsNav, 0);\r\n                }\r\n                else\r\n                {\r\n                    _spBodyOnLoadFunctionNames.push('RenderGroupsNav');\r\n                }";
		SPPageContentManager.RegisterStartupScript((Control)this, typeof(GroupsNavControl), "GroupsNav", text + text2);
	}
}
