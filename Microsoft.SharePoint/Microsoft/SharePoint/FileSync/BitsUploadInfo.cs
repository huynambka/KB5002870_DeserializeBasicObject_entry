using System;
using System.IO;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x0200348B RID: 13451
	internal class BitsUploadInfo
	{
		// Token: 0x1700A1CB RID: 41419
		// (get) Token: 0x0601F608 RID: 128520 RVA: 0x00AC788C File Offset: 0x00AC5A8C
		// (set) Token: 0x0601F609 RID: 128521 RVA: 0x00AC7894 File Offset: 0x00AC5A94
		internal BitsOperation BitsOperation { get; set; }

		// Token: 0x1700A1CC RID: 41420
		// (get) Token: 0x0601F60A RID: 128522 RVA: 0x00AC789D File Offset: 0x00AC5A9D
		// (set) Token: 0x0601F60B RID: 128523 RVA: 0x00AC78A5 File Offset: 0x00AC5AA5
		internal string SyncScope { get; set; }

		// Token: 0x1700A1CD RID: 41421
		// (get) Token: 0x0601F60C RID: 128524 RVA: 0x00AC78AE File Offset: 0x00AC5AAE
		// (set) Token: 0x0601F60D RID: 128525 RVA: 0x00AC78B6 File Offset: 0x00AC5AB6
		internal Guid BitsSessionId { get; set; }

		// Token: 0x1700A1CE RID: 41422
		// (get) Token: 0x0601F60E RID: 128526 RVA: 0x00AC78BF File Offset: 0x00AC5ABF
		// (set) Token: 0x0601F60F RID: 128527 RVA: 0x00AC78C7 File Offset: 0x00AC5AC7
		internal string BitsSupportedProtocol { get; set; }

		// Token: 0x1700A1CF RID: 41423
		// (get) Token: 0x0601F610 RID: 128528 RVA: 0x00AC78D0 File Offset: 0x00AC5AD0
		// (set) Token: 0x0601F611 RID: 128529 RVA: 0x00AC78D8 File Offset: 0x00AC5AD8
		internal bool IsNewFile { get; set; }

		// Token: 0x1700A1D0 RID: 41424
		// (get) Token: 0x0601F612 RID: 128530 RVA: 0x00AC78E1 File Offset: 0x00AC5AE1
		// (set) Token: 0x0601F613 RID: 128531 RVA: 0x00AC78E9 File Offset: 0x00AC5AE9
		internal string ParentFolderId { get; set; }

		// Token: 0x1700A1D1 RID: 41425
		// (get) Token: 0x0601F614 RID: 128532 RVA: 0x00AC78F2 File Offset: 0x00AC5AF2
		// (set) Token: 0x0601F615 RID: 128533 RVA: 0x00AC78FA File Offset: 0x00AC5AFA
		internal string FileId { get; set; }

		// Token: 0x1700A1D2 RID: 41426
		// (get) Token: 0x0601F616 RID: 128534 RVA: 0x00AC7903 File Offset: 0x00AC5B03
		// (set) Token: 0x0601F617 RID: 128535 RVA: 0x00AC790B File Offset: 0x00AC5B0B
		internal SPResourcePath Filename { get; set; }

		// Token: 0x1700A1D3 RID: 41427
		// (get) Token: 0x0601F618 RID: 128536 RVA: 0x00AC7914 File Offset: 0x00AC5B14
		// (set) Token: 0x0601F619 RID: 128537 RVA: 0x00AC791C File Offset: 0x00AC5B1C
		internal string FileETag { get; set; }

		// Token: 0x1700A1D4 RID: 41428
		// (get) Token: 0x0601F61A RID: 128538 RVA: 0x00AC7925 File Offset: 0x00AC5B25
		// (set) Token: 0x0601F61B RID: 128539 RVA: 0x00AC792D File Offset: 0x00AC5B2D
		internal long TotalBytes { get; set; }

		// Token: 0x1700A1D5 RID: 41429
		// (get) Token: 0x0601F61C RID: 128540 RVA: 0x00AC7936 File Offset: 0x00AC5B36
		// (set) Token: 0x0601F61D RID: 128541 RVA: 0x00AC793E File Offset: 0x00AC5B3E
		internal long StartingByte { get; set; }

		// Token: 0x1700A1D6 RID: 41430
		// (get) Token: 0x0601F61E RID: 128542 RVA: 0x00AC7947 File Offset: 0x00AC5B47
		// (set) Token: 0x0601F61F RID: 128543 RVA: 0x00AC794F File Offset: 0x00AC5B4F
		internal long EndingByte { get; set; }

		// Token: 0x1700A1D7 RID: 41431
		// (get) Token: 0x0601F620 RID: 128544 RVA: 0x00AC7958 File Offset: 0x00AC5B58
		// (set) Token: 0x0601F621 RID: 128545 RVA: 0x00AC7960 File Offset: 0x00AC5B60
		internal Stream BitsFileStream { get; set; }

		// Token: 0x1700A1D8 RID: 41432
		// (get) Token: 0x0601F622 RID: 128546 RVA: 0x00AC7969 File Offset: 0x00AC5B69
		// (set) Token: 0x0601F623 RID: 128547 RVA: 0x00AC7971 File Offset: 0x00AC5B71
		internal SyncRequestContext SyncRequestContext { get; set; }

		// Token: 0x1700A1D9 RID: 41433
		// (get) Token: 0x0601F624 RID: 128548 RVA: 0x00AC797A File Offset: 0x00AC5B7A
		// (set) Token: 0x0601F625 RID: 128549 RVA: 0x00AC7982 File Offset: 0x00AC5B82
		internal long? FileSize { get; set; }

		// Token: 0x1700A1DA RID: 41434
		// (get) Token: 0x0601F626 RID: 128550 RVA: 0x00AC798B File Offset: 0x00AC5B8B
		// (set) Token: 0x0601F627 RID: 128551 RVA: 0x00AC7993 File Offset: 0x00AC5B93
		internal bool IsDiffGram { get; set; }

		// Token: 0x1700A1DB RID: 41435
		// (get) Token: 0x0601F628 RID: 128552 RVA: 0x00AC799C File Offset: 0x00AC5B9C
		// (set) Token: 0x0601F629 RID: 128553 RVA: 0x00AC79A4 File Offset: 0x00AC5BA4
		internal long ContentLength { get; set; }
	}
}
