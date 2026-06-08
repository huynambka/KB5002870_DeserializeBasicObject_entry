using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public interface IUpgradable
{
	bool CanUpgrade { get; }

	bool NeedsUpgrade { get; set; }

	SPUpgradeContext UpgradeContext { get; }

	void Upgrade();

	void Upgrade(bool includeChildren);

	void Invalidate();
}
