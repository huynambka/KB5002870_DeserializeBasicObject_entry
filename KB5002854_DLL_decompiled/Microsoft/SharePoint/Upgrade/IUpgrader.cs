using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Upgrade;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public interface IUpgrader
{
	bool IsApplicable { get; }

	bool ContinueOnFailure { get; }

	bool CanUpgrade { get; }

	bool NeedsUpgrade { get; set; }

	void PreUpgrade();

	void Upgrade();

	void PostUpgrade();

	void FinalizeUpgrade();
}
