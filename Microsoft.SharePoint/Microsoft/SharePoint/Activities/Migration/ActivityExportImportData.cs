using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Activities.Migration
{
	// Token: 0x02000228 RID: 552
	internal class ActivityExportImportData
	{
		// Token: 0x170006E1 RID: 1761
		// (get) Token: 0x06001D34 RID: 7476 RVA: 0x001C736C File Offset: 0x001C556C
		// (set) Token: 0x06001D35 RID: 7477 RVA: 0x001C7374 File Offset: 0x001C5574
		public long Id { get; set; }

		// Token: 0x170006E2 RID: 1762
		// (get) Token: 0x06001D36 RID: 7478 RVA: 0x001C737D File Offset: 0x001C557D
		// (set) Token: 0x06001D37 RID: 7479 RVA: 0x001C7385 File Offset: 0x001C5585
		public int? UIVersion { get; set; }

		// Token: 0x170006E3 RID: 1763
		// (get) Token: 0x06001D38 RID: 7480 RVA: 0x001C738E File Offset: 0x001C558E
		// (set) Token: 0x06001D39 RID: 7481 RVA: 0x001C7396 File Offset: 0x001C5596
		public byte? Level { get; set; }

		// Token: 0x170006E4 RID: 1764
		// (get) Token: 0x06001D3A RID: 7482 RVA: 0x001C739F File Offset: 0x001C559F
		// (set) Token: 0x06001D3B RID: 7483 RVA: 0x001C73A7 File Offset: 0x001C55A7
		public int UserId { get; set; }

		// Token: 0x170006E5 RID: 1765
		// (get) Token: 0x06001D3C RID: 7484 RVA: 0x001C73B0 File Offset: 0x001C55B0
		// (set) Token: 0x06001D3D RID: 7485 RVA: 0x001C73B8 File Offset: 0x001C55B8
		public long Type { get; set; }

		// Token: 0x170006E6 RID: 1766
		// (get) Token: 0x06001D3E RID: 7486 RVA: 0x001C73C1 File Offset: 0x001C55C1
		// (set) Token: 0x06001D3F RID: 7487 RVA: 0x001C73C9 File Offset: 0x001C55C9
		public int ObjectType { get; set; }

		// Token: 0x170006E7 RID: 1767
		// (get) Token: 0x06001D40 RID: 7488 RVA: 0x001C73D2 File Offset: 0x001C55D2
		// (set) Token: 0x06001D41 RID: 7489 RVA: 0x001C73DA File Offset: 0x001C55DA
		public DateTime Time { get; set; }

		// Token: 0x170006E8 RID: 1768
		// (get) Token: 0x06001D42 RID: 7490 RVA: 0x001C73E3 File Offset: 0x001C55E3
		// (set) Token: 0x06001D43 RID: 7491 RVA: 0x001C73EB File Offset: 0x001C55EB
		public string ActivityProperties { get; set; }

		// Token: 0x170006E9 RID: 1769
		// (get) Token: 0x06001D44 RID: 7492 RVA: 0x001C73F4 File Offset: 0x001C55F4
		// (set) Token: 0x06001D45 RID: 7493 RVA: 0x001C73FC File Offset: 0x001C55FC
		public int? Int0 { get; set; }

		// Token: 0x170006EA RID: 1770
		// (get) Token: 0x06001D46 RID: 7494 RVA: 0x001C7405 File Offset: 0x001C5605
		// (set) Token: 0x06001D47 RID: 7495 RVA: 0x001C740D File Offset: 0x001C560D
		public string Text0 { get; set; }

		// Token: 0x170006EB RID: 1771
		// (get) Token: 0x06001D48 RID: 7496 RVA: 0x001C7416 File Offset: 0x001C5616
		// (set) Token: 0x06001D49 RID: 7497 RVA: 0x001C741E File Offset: 0x001C561E
		public string ContentText0 { get; set; }

		// Token: 0x170006EC RID: 1772
		// (get) Token: 0x06001D4A RID: 7498 RVA: 0x001C7427 File Offset: 0x001C5627
		// (set) Token: 0x06001D4B RID: 7499 RVA: 0x001C742F File Offset: 0x001C562F
		public string ContentBin0 { get; set; }

		// Token: 0x170006ED RID: 1773
		// (get) Token: 0x06001D4C RID: 7500 RVA: 0x001C7438 File Offset: 0x001C5638
		// (set) Token: 0x06001D4D RID: 7501 RVA: 0x001C7440 File Offset: 0x001C5640
		public DateTime? Time1 { get; set; }

		// Token: 0x170006EE RID: 1774
		// (get) Token: 0x06001D4E RID: 7502 RVA: 0x001C7449 File Offset: 0x001C5649
		// (set) Token: 0x06001D4F RID: 7503 RVA: 0x001C7451 File Offset: 0x001C5651
		public string ClientContentId { get; set; }

		// Token: 0x170006EF RID: 1775
		// (get) Token: 0x06001D50 RID: 7504 RVA: 0x001C745A File Offset: 0x001C565A
		// (set) Token: 0x06001D51 RID: 7505 RVA: 0x001C7462 File Offset: 0x001C5662
		public int? AppId { get; set; }

		// Token: 0x170006F0 RID: 1776
		// (get) Token: 0x06001D52 RID: 7506 RVA: 0x001C746B File Offset: 0x001C566B
		// (set) Token: 0x06001D53 RID: 7507 RVA: 0x001C7473 File Offset: 0x001C5673
		public string People { get; set; }

		// Token: 0x170006F1 RID: 1777
		// (get) Token: 0x06001D54 RID: 7508 RVA: 0x001C747C File Offset: 0x001C567C
		// (set) Token: 0x06001D55 RID: 7509 RVA: 0x001C7484 File Offset: 0x001C5684
		public DateTime? ParentTime { get; set; }

		// Token: 0x170006F2 RID: 1778
		// (get) Token: 0x06001D56 RID: 7510 RVA: 0x001C748D File Offset: 0x001C568D
		// (set) Token: 0x06001D57 RID: 7511 RVA: 0x001C7495 File Offset: 0x001C5695
		public long? ParentId { get; set; }

		// Token: 0x170006F3 RID: 1779
		// (get) Token: 0x06001D58 RID: 7512 RVA: 0x001C749E File Offset: 0x001C569E
		// (set) Token: 0x06001D59 RID: 7513 RVA: 0x001C74A6 File Offset: 0x001C56A6
		public long? Size { get; set; }

		// Token: 0x170006F4 RID: 1780
		// (get) Token: 0x06001D5A RID: 7514 RVA: 0x001C74AF File Offset: 0x001C56AF
		// (set) Token: 0x06001D5B RID: 7515 RVA: 0x001C74B7 File Offset: 0x001C56B7
		public string NavigationId { get; set; }

		// Token: 0x170006F5 RID: 1781
		// (get) Token: 0x06001D5C RID: 7516 RVA: 0x001C74C0 File Offset: 0x001C56C0
		// (set) Token: 0x06001D5D RID: 7517 RVA: 0x001C74C8 File Offset: 0x001C56C8
		public string Url0 { get; set; }

		// Token: 0x170006F6 RID: 1782
		// (get) Token: 0x06001D5E RID: 7518 RVA: 0x001C74D1 File Offset: 0x001C56D1
		// (set) Token: 0x06001D5F RID: 7519 RVA: 0x001C74D9 File Offset: 0x001C56D9
		public int? CommentId { get; set; }

		// Token: 0x170006F7 RID: 1783
		// (get) Token: 0x06001D60 RID: 7520 RVA: 0x001C74E2 File Offset: 0x001C56E2
		internal SPActivityToken Token
		{
			get
			{
				return new SPActivityToken(this.Time, this.Id);
			}
		}

		// Token: 0x040013ED RID: 5101
		public List<ActivityPeopleExportImportData> Audience;
	}
}
