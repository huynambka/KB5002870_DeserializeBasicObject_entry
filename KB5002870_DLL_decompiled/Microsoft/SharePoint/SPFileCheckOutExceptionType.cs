using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public enum SPFileCheckOutExceptionType
{
	BadCheckOutArguments,
	OnlineCheckOutExists,
	OfflineCheckOutExists,
	NoCheckOutExists
}
