using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x0200147D RID: 5245
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPFileRightsManagementSettings
	{
		// Token: 0x170040CB RID: 16587
		// (get) Token: 0x0600D455 RID: 54357 RVA: 0x00543834 File Offset: 0x00541A34
		// (set) Token: 0x0600D456 RID: 54358 RVA: 0x0054383C File Offset: 0x00541A3C
		public bool AllowPrint { get; set; }

		// Token: 0x170040CC RID: 16588
		// (get) Token: 0x0600D457 RID: 54359 RVA: 0x00543845 File Offset: 0x00541A45
		// (set) Token: 0x0600D458 RID: 54360 RVA: 0x0054384D File Offset: 0x00541A4D
		public bool AllowScript { get; set; }

		// Token: 0x170040CD RID: 16589
		// (get) Token: 0x0600D459 RID: 54361 RVA: 0x00543856 File Offset: 0x00541A56
		// (set) Token: 0x0600D45A RID: 54362 RVA: 0x0054385E File Offset: 0x00541A5E
		public bool AllowWriteCopy { get; set; }

		// Token: 0x170040CE RID: 16590
		// (get) Token: 0x0600D45B RID: 54363 RVA: 0x00543867 File Offset: 0x00541A67
		// (set) Token: 0x0600D45C RID: 54364 RVA: 0x0054386F File Offset: 0x00541A6F
		public int DocumentAccessExpireDays { get; set; }

		// Token: 0x170040CF RID: 16591
		// (get) Token: 0x0600D45D RID: 54365 RVA: 0x00543878 File Offset: 0x00541A78
		// (set) Token: 0x0600D45E RID: 54366 RVA: 0x00543880 File Offset: 0x00541A80
		public int LicenseCacheExpireDays { get; set; }

		// Token: 0x170040D0 RID: 16592
		// (get) Token: 0x0600D45F RID: 54367 RVA: 0x00543889 File Offset: 0x00541A89
		// (set) Token: 0x0600D460 RID: 54368 RVA: 0x00543891 File Offset: 0x00541A91
		public string GroupName { get; set; }

		// Token: 0x0600D461 RID: 54369 RVA: 0x0054389C File Offset: 0x00541A9C
		internal IrmProtectionParams ConvertToUnmanaged()
		{
			return new IrmProtectionParams
			{
				AllowPrint = (this.AllowPrint ? 1 : 0),
				AllowVba = (this.AllowScript ? 1 : 0),
				AllowWriteCopy = (this.AllowWriteCopy ? 1 : 0),
				SecondaryUserOrGroup = this.GroupName,
				OfflineDays = this.DocumentAccessExpireDays,
				LicenseCacheExpireDays = this.LicenseCacheExpireDays
			};
		}
	}
}
