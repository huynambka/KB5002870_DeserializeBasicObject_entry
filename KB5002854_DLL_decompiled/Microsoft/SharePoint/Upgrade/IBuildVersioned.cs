using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Upgrade;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public interface IBuildVersioned
{
	Version BuildVersion { get; set; }

	Version TargetBuildVersion { get; }

	Version MinSupportedBuildVersion { get; }
}
