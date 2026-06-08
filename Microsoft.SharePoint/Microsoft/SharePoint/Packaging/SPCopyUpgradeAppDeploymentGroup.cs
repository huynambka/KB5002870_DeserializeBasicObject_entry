using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Lifecycle;

namespace Microsoft.SharePoint.Packaging
{
	// Token: 0x02001D94 RID: 7572
	internal abstract class SPCopyUpgradeAppDeploymentGroup : SPAppDeploymentGroup
	{
		// Token: 0x06012B1B RID: 76571 RVA: 0x00727D6E File Offset: 0x00725F6E
		internal SPCopyUpgradeAppDeploymentGroup(IEnumerable<SPAppPart> appParts, SPAppDeploymentGroupTaskData taskData)
			: base(appParts, taskData)
		{
		}

		// Token: 0x06012B1C RID: 76572 RVA: 0x00727D78 File Offset: 0x00725F78
		public SPCopyUpgradeAppDeploymentGroup()
		{
		}

		// Token: 0x06012B1D RID: 76573
		public abstract TaskSuccess CreateCopy();

		// Token: 0x06012B1E RID: 76574
		public abstract TaskSuccess UpgradeCopy();

		// Token: 0x06012B1F RID: 76575
		public abstract TaskSuccess RollbackCreateOrUpgradeCopy();

		// Token: 0x06012B20 RID: 76576
		public abstract TaskSuccess Swap();

		// Token: 0x06012B21 RID: 76577
		public abstract TaskSuccess RollbackSwap();

		// Token: 0x06012B22 RID: 76578
		public abstract TaskSuccess DeprovisionOriginal();
	}
}
