using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Lifecycle;

namespace Microsoft.SharePoint.Packaging
{
	// Token: 0x02001D92 RID: 7570
	internal abstract class SPBackupUpgradeAppDeploymentGroup : SPAppDeploymentGroup
	{
		// Token: 0x06012B0B RID: 76555 RVA: 0x00727BDC File Offset: 0x00725DDC
		public SPBackupUpgradeAppDeploymentGroup()
		{
		}

		// Token: 0x06012B0C RID: 76556 RVA: 0x00727BE4 File Offset: 0x00725DE4
		internal SPBackupUpgradeAppDeploymentGroup(IEnumerable<SPAppPart> appParts, SPAppDeploymentGroupTaskData taskData)
			: base(appParts, taskData)
		{
		}

		// Token: 0x06012B0D RID: 76557
		public abstract TaskSuccess CreateBackup();

		// Token: 0x06012B0E RID: 76558
		public abstract TaskSuccess CreateBackupRollback();

		// Token: 0x06012B0F RID: 76559
		public abstract TaskSuccess RestoreFromBackupAndUpgradeAndRemove();

		// Token: 0x06012B10 RID: 76560
		public abstract TaskSuccess RestoreFromBackupAndUpgradeAndRemoveRollback();

		// Token: 0x06012B11 RID: 76561
		public abstract TaskSuccess UpgradeOriginal();

		// Token: 0x06012B12 RID: 76562
		public abstract TaskSuccess UpgradeOriginalRollback();
	}
}
