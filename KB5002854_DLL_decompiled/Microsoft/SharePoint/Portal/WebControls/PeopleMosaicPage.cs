using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class PeopleMosaicPage : Page
{
	private enum PeopleMosaicDisplayMode
	{
		TaggedPeopleList
	}

	private const string MODE = "mode";

	private const string URL = "url";

	private PeopleMosaicDisplayMode DisplayMode;

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		ScriptLink.Register(Page, "core.js", SPUtility.ContextCompatibilityLevel < 15);
		ScriptLink.Register(Page, "portal.js", false);
		ScriptLink.RegisterScriptAfterUI(Page, "Silverlight.js", false, true);
		ScriptLink.RegisterScriptAfterUI(Page, "SP.js", false, true);
		ScriptLink.RegisterScriptAfterUI(Page, "SP.Core.js", false, true);
		ScriptLink.RegisterScriptAfterUI(Page, "SocialTag.js", false, true);
		ParseQueryStrings();
		base.OnLoad(e);
	}

	private void ParseQueryStrings()
	{
		int displayMode = SPRequestParameterUtility.TryGetValue<int>(Page.Request, "mode");
		DisplayMode = (PeopleMosaicDisplayMode)displayMode;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		base.CreateChildControls();
		if (DisplayMode == PeopleMosaicDisplayMode.TaggedPeopleList)
		{
			string value = SPRequestParameterUtility.GetValue<string>(Page.Request, "url");
			Guid value2 = SPRequestParameterUtility.GetValue<Guid?>(Page.Request, SocialTagUtility.TermIDQueryString).Value;
			base.Form.Controls.Add(new TaggedPeopleMosaicControl(new Uri(value), value2));
		}
	}
}
