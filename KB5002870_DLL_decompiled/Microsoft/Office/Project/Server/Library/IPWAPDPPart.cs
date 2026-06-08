using System;
using System.Security.Permissions;
using System.Web;

namespace Microsoft.Office.Project.Server.Library;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
public interface IPWAPDPPart
{
	bool Editable { get; set; }

	DataStoreEnum DataStore { get; set; }

	Guid PDPUid { get; set; }

	bool SaveEnabled { get; }

	bool HasRequiredFields { get; }
}
