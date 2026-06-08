using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Backup;

namespace Microsoft.SharePoint
{
	// Token: 0x0200165F RID: 5727
	internal sealed class SPSiteCopyParameters
	{
		// Token: 0x17004706 RID: 18182
		// (get) Token: 0x0600E89F RID: 59551 RVA: 0x005B1CB1 File Offset: 0x005AFEB1
		// (set) Token: 0x0600E8A0 RID: 59552 RVA: 0x005B1CB9 File Offset: 0x005AFEB9
		public string NewSiteUrl { get; set; }

		// Token: 0x17004707 RID: 18183
		// (get) Token: 0x0600E8A1 RID: 59553 RVA: 0x005B1CC2 File Offset: 0x005AFEC2
		// (set) Token: 0x0600E8A2 RID: 59554 RVA: 0x005B1CCA File Offset: 0x005AFECA
		public bool HostHeaderAsSiteName { get; set; }

		// Token: 0x17004708 RID: 18184
		// (get) Token: 0x0600E8A3 RID: 59555 RVA: 0x005B1CD3 File Offset: 0x005AFED3
		// (set) Token: 0x0600E8A4 RID: 59556 RVA: 0x005B1CDB File Offset: 0x005AFEDB
		public SPContentDatabase TargetDb { get; set; }

		// Token: 0x17004709 RID: 18185
		// (get) Token: 0x0600E8A5 RID: 59557 RVA: 0x005B1CE4 File Offset: 0x005AFEE4
		// (set) Token: 0x0600E8A6 RID: 59558 RVA: 0x005B1CEC File Offset: 0x005AFEEC
		public SPDatabaseSnapshot Snapshot { get; set; }

		// Token: 0x1700470A RID: 18186
		// (get) Token: 0x0600E8A7 RID: 59559 RVA: 0x005B1CF5 File Offset: 0x005AFEF5
		// (set) Token: 0x0600E8A8 RID: 59560 RVA: 0x005B1CFD File Offset: 0x005AFEFD
		public Guid? NewSiteId { get; set; }

		// Token: 0x1700470B RID: 18187
		// (get) Token: 0x0600E8A9 RID: 59561 RVA: 0x005B1D06 File Offset: 0x005AFF06
		// (set) Token: 0x0600E8AA RID: 59562 RVA: 0x005B1D0E File Offset: 0x005AFF0E
		public bool IgnoreSnapshot { get; set; }

		// Token: 0x1700470C RID: 18188
		// (get) Token: 0x0600E8AB RID: 59563 RVA: 0x005B1D17 File Offset: 0x005AFF17
		// (set) Token: 0x0600E8AC RID: 59564 RVA: 0x005B1D1F File Offset: 0x005AFF1F
		public bool CopyingFromSiteMaster { get; set; }

		// Token: 0x1700470D RID: 18189
		// (get) Token: 0x0600E8AD RID: 59565 RVA: 0x005B1D28 File Offset: 0x005AFF28
		// (set) Token: 0x0600E8AE RID: 59566 RVA: 0x005B1D30 File Offset: 0x005AFF30
		public string DenyPermMaskGroupId { get; set; }

		// Token: 0x1700470E RID: 18190
		// (get) Token: 0x0600E8AF RID: 59567 RVA: 0x005B1D39 File Offset: 0x005AFF39
		// (set) Token: 0x0600E8B0 RID: 59568 RVA: 0x005B1D41 File Offset: 0x005AFF41
		public bool BatchTableCopy { get; set; }

		// Token: 0x1700470F RID: 18191
		// (get) Token: 0x0600E8B1 RID: 59569 RVA: 0x005B1D4A File Offset: 0x005AFF4A
		// (set) Token: 0x0600E8B2 RID: 59570 RVA: 0x005B1D52 File Offset: 0x005AFF52
		public HashSet<string> TablesToExcludeForCopy { get; set; }

		// Token: 0x17004710 RID: 18192
		// (get) Token: 0x0600E8B3 RID: 59571 RVA: 0x005B1D5B File Offset: 0x005AFF5B
		// (set) Token: 0x0600E8B4 RID: 59572 RVA: 0x005B1D63 File Offset: 0x005AFF63
		public bool DisableDelayActivateCTypesFeature { get; set; }

		// Token: 0x17004711 RID: 18193
		// (get) Token: 0x0600E8B5 RID: 59573 RVA: 0x005B1D6C File Offset: 0x005AFF6C
		// (set) Token: 0x0600E8B6 RID: 59574 RVA: 0x005B1D74 File Offset: 0x005AFF74
		internal bool PreserveValidationKey { get; set; }
	}
}
