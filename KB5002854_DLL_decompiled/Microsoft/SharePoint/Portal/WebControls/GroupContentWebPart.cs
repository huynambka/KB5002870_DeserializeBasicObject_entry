using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public sealed class GroupContentWebPart : WebPart
{
	private GroupContentControl renderer;

	[Personalizable(PersonalizationScope.Shared)]
	public string Behavior
	{
		get
		{
			return renderer.Behavior;
		}
		set
		{
			renderer.Behavior = value;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public GroupContentWebPart()
	{
		renderer = new GroupContentControl();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		Controls.Clear();
		Controls.Add(renderer);
	}
}
