using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.PWA.WebParts;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public interface ICommandObject
{
	string Text { get; set; }

	string IconSrc { get; set; }

	string CommandId { get; }

	bool Enabled { get; set; }

	string ExecuteCommand { get; set; }

	string ClientId { get; }

	string ClientWrapperClass { get; }
}
