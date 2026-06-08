using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.SharePoint.Administration;

[Obsolete("Gradual Upgrade is not supported in the current version of SharePoint.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public interface IMigratable
{
	bool IsPaired { get; }

	bool CanMigrate { get; }

	SPUpgradeContext UpgradeContext { get; }

	void Migrate();

	void Migrate(bool includeChildren);
}
