using System.Collections.Generic;
using Microsoft.SharePoint.Lifecycle;

namespace Microsoft.SharePoint.Packaging;

internal abstract class SPCopyUpgradeAppDeploymentGroup : SPAppDeploymentGroup
{
	internal SPCopyUpgradeAppDeploymentGroup(IEnumerable<SPAppPart> appParts, SPAppDeploymentGroupTaskData taskData)
		: base(appParts, taskData)
	{
	}

	public SPCopyUpgradeAppDeploymentGroup()
	{
	}

	public abstract TaskSuccess CreateCopy();

	public abstract TaskSuccess UpgradeCopy();

	public abstract TaskSuccess RollbackCreateOrUpgradeCopy();

	public abstract TaskSuccess Swap();

	public abstract TaskSuccess RollbackSwap();

	public abstract TaskSuccess DeprovisionOriginal();
}
