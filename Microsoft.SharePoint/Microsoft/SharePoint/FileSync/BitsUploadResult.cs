using System;
using Cobalt.PerformanceTracing;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x0200348C RID: 13452
	internal class BitsUploadResult
	{
		// Token: 0x1700A1DC RID: 41436
		// (get) Token: 0x0601F62B RID: 128555 RVA: 0x00AC79B5 File Offset: 0x00AC5BB5
		// (set) Token: 0x0601F62C RID: 128556 RVA: 0x00AC79BD File Offset: 0x00AC5BBD
		internal BitsOperation BitsOperation { get; set; }

		// Token: 0x1700A1DD RID: 41437
		// (get) Token: 0x0601F62D RID: 128557 RVA: 0x00AC79C6 File Offset: 0x00AC5BC6
		// (set) Token: 0x0601F62E RID: 128558 RVA: 0x00AC79CE File Offset: 0x00AC5BCE
		internal bool IsNewFile { get; set; }

		// Token: 0x1700A1DE RID: 41438
		// (get) Token: 0x0601F62F RID: 128559 RVA: 0x00AC79D7 File Offset: 0x00AC5BD7
		// (set) Token: 0x0601F630 RID: 128560 RVA: 0x00AC79DF File Offset: 0x00AC5BDF
		internal Guid BitsSessionId { get; set; }

		// Token: 0x1700A1DF RID: 41439
		// (get) Token: 0x0601F631 RID: 128561 RVA: 0x00AC79E8 File Offset: 0x00AC5BE8
		// (set) Token: 0x0601F632 RID: 128562 RVA: 0x00AC79F0 File Offset: 0x00AC5BF0
		internal string BitsSupportedProtocol { get; set; }

		// Token: 0x1700A1E0 RID: 41440
		// (get) Token: 0x0601F633 RID: 128563 RVA: 0x00AC79F9 File Offset: 0x00AC5BF9
		// (set) Token: 0x0601F634 RID: 128564 RVA: 0x00AC7A01 File Offset: 0x00AC5C01
		internal string ResourceId { get; set; }

		// Token: 0x1700A1E1 RID: 41441
		// (get) Token: 0x0601F635 RID: 128565 RVA: 0x00AC7A0A File Offset: 0x00AC5C0A
		// (set) Token: 0x0601F636 RID: 128566 RVA: 0x00AC7A12 File Offset: 0x00AC5C12
		internal string ETag { get; set; }

		// Token: 0x1700A1E2 RID: 41442
		// (get) Token: 0x0601F637 RID: 128567 RVA: 0x00AC7A1B File Offset: 0x00AC5C1B
		// (set) Token: 0x0601F638 RID: 128568 RVA: 0x00AC7A23 File Offset: 0x00AC5C23
		internal long BytesSaved { get; set; }

		// Token: 0x1700A1E3 RID: 41443
		// (get) Token: 0x0601F639 RID: 128569 RVA: 0x00AC7A2C File Offset: 0x00AC5C2C
		// (set) Token: 0x0601F63A RID: 128570 RVA: 0x00AC7A34 File Offset: 0x00AC5C34
		internal WriteStatus WriteStatus { get; set; }

		// Token: 0x1700A1E4 RID: 41444
		// (get) Token: 0x0601F63B RID: 128571 RVA: 0x00AC7A3D File Offset: 0x00AC5C3D
		// (set) Token: 0x0601F63C RID: 128572 RVA: 0x00AC7A45 File Offset: 0x00AC5C45
		internal SPBITSSession.UploadStatus UploadStatus { get; set; }

		// Token: 0x1700A1E5 RID: 41445
		// (get) Token: 0x0601F63D RID: 128573 RVA: 0x00AC7A4E File Offset: 0x00AC5C4E
		// (set) Token: 0x0601F63E RID: 128574 RVA: 0x00AC7A56 File Offset: 0x00AC5C56
		internal PerformanceTrace PerformanceTrace { get; set; }

		// Token: 0x0601F63F RID: 128575 RVA: 0x00AC7A5F File Offset: 0x00AC5C5F
		public BitsUploadResult()
		{
		}

		// Token: 0x0601F640 RID: 128576 RVA: 0x00AC7A68 File Offset: 0x00AC5C68
		public BitsUploadResult(BitsUploadInfo uploadInfo)
		{
			this.WriteStatus = WriteStatus.Unknown;
			this.UploadStatus = null;
			if (uploadInfo != null)
			{
				this.BitsOperation = uploadInfo.BitsOperation;
				this.BitsSessionId = uploadInfo.BitsSessionId;
				this.IsNewFile = uploadInfo.IsNewFile;
				this.BitsSupportedProtocol = uploadInfo.BitsSupportedProtocol;
				this.ResourceId = uploadInfo.FileId;
				this.ETag = uploadInfo.FileETag;
			}
		}
	}
}
