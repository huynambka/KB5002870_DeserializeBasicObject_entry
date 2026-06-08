using System.Security.Permissions;
using System.Web.UI;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.Navigation;

[ParseChildren(ChildrenAsProperties = true, DefaultProperty = "Value")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[ToolboxData("<{0}:SwitchableProperty runat=\"server\" />")]
public class SwitchableProperty
{
	public string SiteMapProvider { get; set; }

	public string Name { get; set; }

	public string Value { get; set; }
}
