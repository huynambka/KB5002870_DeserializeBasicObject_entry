using System;

namespace Microsoft.SharePoint.Administration.AppDeployment
{
	// Token: 0x020006D2 RID: 1746
	public class SPAppScaleProfile
	{
		// Token: 0x06004468 RID: 17512 RVA: 0x0021BC43 File Offset: 0x00219E43
		public SPAppScaleProfile(int remoteWebSiteInstanceCount, string maxDatabaseSize)
		{
			this.RemoteWebSiteInstanceCount = remoteWebSiteInstanceCount;
			this.MaxDatabaseSize = maxDatabaseSize;
		}

		// Token: 0x170012D0 RID: 4816
		// (get) Token: 0x06004469 RID: 17513 RVA: 0x0021BC59 File Offset: 0x00219E59
		// (set) Token: 0x0600446A RID: 17514 RVA: 0x0021BC61 File Offset: 0x00219E61
		public int RemoteWebSiteInstanceCount { get; private set; }

		// Token: 0x170012D1 RID: 4817
		// (get) Token: 0x0600446B RID: 17515 RVA: 0x0021BC6A File Offset: 0x00219E6A
		// (set) Token: 0x0600446C RID: 17516 RVA: 0x0021BC72 File Offset: 0x00219E72
		public string MaxDatabaseSize { get; private set; }
	}
}
