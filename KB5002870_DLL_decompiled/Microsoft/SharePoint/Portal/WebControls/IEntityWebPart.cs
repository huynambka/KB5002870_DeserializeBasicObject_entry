using System.Security.Permissions;
using System.Web;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public interface IEntityWebPart
{
	string EntityName { get; set; }

	string EntityNamespace { get; set; }

	long EntityId { get; set; }

	string LobSystemInstanceName { get; set; }

	bool ShouldDisplayToolBar { get; set; }

	bool ShouldDisplayAnimation { get; set; }

	string StyleSheet { get; }

	IEntity BdcEntity { get; }

	ILobSystemInstance LobSystemInstance { get; }
}
