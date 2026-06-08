using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public enum FilterOperator
{
	Equals,
	StartsWith,
	Contains,
	EndsWith,
	NotEquals,
	Less,
	LessEq,
	Greater,
	GreaterEq
}
