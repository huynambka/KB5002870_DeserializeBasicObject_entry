using System;

namespace Microsoft.SharePoint.AppManagement
{
	// Token: 0x020038A1 RID: 14497
	internal class ApprovedAppInfo
	{
		// Token: 0x1700A8D3 RID: 43219
		// (get) Token: 0x0602197A RID: 137594 RVA: 0x00BB9A97 File Offset: 0x00BB7C97
		// (set) Token: 0x0602197B RID: 137595 RVA: 0x00BB9A9F File Offset: 0x00BB7C9F
		public Guid Id { get; set; }

		// Token: 0x1700A8D4 RID: 43220
		// (get) Token: 0x0602197C RID: 137596 RVA: 0x00BB9AA8 File Offset: 0x00BB7CA8
		// (set) Token: 0x0602197D RID: 137597 RVA: 0x00BB9AB0 File Offset: 0x00BB7CB0
		public Guid ProductId { get; set; }

		// Token: 0x1700A8D5 RID: 43221
		// (get) Token: 0x0602197E RID: 137598 RVA: 0x00BB9AB9 File Offset: 0x00BB7CB9
		// (set) Token: 0x0602197F RID: 137599 RVA: 0x00BB9AC1 File Offset: 0x00BB7CC1
		public string AssetId { get; set; }

		// Token: 0x1700A8D6 RID: 43222
		// (get) Token: 0x06021980 RID: 137600 RVA: 0x00BB9ACA File Offset: 0x00BB7CCA
		// (set) Token: 0x06021981 RID: 137601 RVA: 0x00BB9AD2 File Offset: 0x00BB7CD2
		public string Title { get; set; }

		// Token: 0x1700A8D7 RID: 43223
		// (get) Token: 0x06021982 RID: 137602 RVA: 0x00BB9ADB File Offset: 0x00BB7CDB
		// (set) Token: 0x06021983 RID: 137603 RVA: 0x00BB9AE3 File Offset: 0x00BB7CE3
		public string Justification { get; set; }

		// Token: 0x1700A8D8 RID: 43224
		// (get) Token: 0x06021984 RID: 137604 RVA: 0x00BB9AEC File Offset: 0x00BB7CEC
		// (set) Token: 0x06021985 RID: 137605 RVA: 0x00BB9AF4 File Offset: 0x00BB7CF4
		public string PermissionXml { get; set; }
	}
}
