using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPGridViewRowAttributeValue : Control
{
	public string Name
	{
		get
		{
			return ViewState["Name"] as string;
		}
		set
		{
			ViewState["Name"] = value;
		}
	}

	public string Value
	{
		get
		{
			return ViewState["Value"] as string;
		}
		set
		{
			ViewState["Value"] = value;
		}
	}
}
