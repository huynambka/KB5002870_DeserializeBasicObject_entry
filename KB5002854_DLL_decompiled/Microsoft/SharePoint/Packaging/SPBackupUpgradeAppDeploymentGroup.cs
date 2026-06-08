using System.Collections.Generic;
using Microsoft.SharePoint.Lifecycle;

namespace Microsoft.SharePoint.Packaging;

internal abstract class SPBackupUpgradeAppDeploymentGroup : SPAppDeploymentGroup
{
	public SPBackupUpgradeAppDeploymentGroup()
	{
	}

	internal SPBackupUpgradeAppDeploymentGroup(IEnumerable<SPAppPart> appParts, SPAppDeploymentGroupTaskData taskData)
		: base(appParts, taskData)
	{
	}

	public abstract TaskSuccess CreateBackup();

	public abstract TaskSuccess CreateBackupRollback();

	public abstract TaskSuccess RestoreFromBackupAndUpgradeAndRemove();

	public abstract TaskSuccess RestoreFromBackupAndUpgradeAndRemoveRollback();

	public abstract TaskSuccess UpgradeOriginal();

	public abstract TaskSuccess UpgradeOriginalRollback();
}
