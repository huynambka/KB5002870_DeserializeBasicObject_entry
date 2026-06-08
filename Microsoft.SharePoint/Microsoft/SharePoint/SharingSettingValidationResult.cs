using System;

namespace Microsoft.SharePoint
{
	// Token: 0x02001EE2 RID: 7906
	internal class SharingSettingValidationResult
	{
		// Token: 0x17005EF6 RID: 24310
		// (get) Token: 0x060139BD RID: 80317 RVA: 0x00799007 File Offset: 0x00797207
		// (set) Token: 0x060139BE RID: 80318 RVA: 0x0079900F File Offset: 0x0079720F
		internal bool Succeed { get; set; }

		// Token: 0x17005EF7 RID: 24311
		// (get) Token: 0x060139BF RID: 80319 RVA: 0x00799018 File Offset: 0x00797218
		// (set) Token: 0x060139C0 RID: 80320 RVA: 0x00799020 File Offset: 0x00797220
		internal SharingSettingType FailureSetting { get; set; }

		// Token: 0x17005EF8 RID: 24312
		// (get) Token: 0x060139C1 RID: 80321 RVA: 0x00799029 File Offset: 0x00797229
		// (set) Token: 0x060139C2 RID: 80322 RVA: 0x00799031 File Offset: 0x00797231
		internal string FailureMessage { get; set; }

		// Token: 0x060139C3 RID: 80323 RVA: 0x0079903A File Offset: 0x0079723A
		public SharingSettingValidationResult()
		{
			this.Succeed = true;
			this.FailureSetting = SharingSettingType.None;
			this.FailureMessage = string.Empty;
		}
	}
}
