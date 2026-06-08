using System;

namespace Microsoft.SharePoint
{
	// Token: 0x02002711 RID: 10001
	internal class SPScaleOutDatabaseLogDatabaseInformation
	{
		// Token: 0x06018202 RID: 98818 RVA: 0x0091D818 File Offset: 0x0091BA18
		internal SPScaleOutDatabaseLogDatabaseInformation(DateTime majorActionStartTimeOnOther, Guid scaleOutDatabaseIdOnOther)
		{
			this.MajorActionStartTime = majorActionStartTimeOnOther;
			this.ScaleOutDatabaseId = scaleOutDatabaseIdOnOther;
		}

		// Token: 0x1700744B RID: 29771
		// (get) Token: 0x06018203 RID: 98819 RVA: 0x0091D82E File Offset: 0x0091BA2E
		// (set) Token: 0x06018204 RID: 98820 RVA: 0x0091D836 File Offset: 0x0091BA36
		public DateTime MajorActionStartTime { get; private set; }

		// Token: 0x1700744C RID: 29772
		// (get) Token: 0x06018205 RID: 98821 RVA: 0x0091D83F File Offset: 0x0091BA3F
		// (set) Token: 0x06018206 RID: 98822 RVA: 0x0091D847 File Offset: 0x0091BA47
		public Guid ScaleOutDatabaseId { get; private set; }
	}
}
