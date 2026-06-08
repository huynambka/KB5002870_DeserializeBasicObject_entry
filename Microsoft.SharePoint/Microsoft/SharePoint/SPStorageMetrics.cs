using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x02001693 RID: 5779
	[ClientCallableType(Name = "StorageMetrics", ServerTypeId = "{33C58B88-4AF3-4EF1-A310-6BA3EF255058}")]
	public class SPStorageMetrics
	{
		// Token: 0x0600EAD6 RID: 60118 RVA: 0x005BE396 File Offset: 0x005BC596
		internal SPStorageMetrics()
			: this(0L, DateTime.MinValue, 0L, 0L)
		{
		}

		// Token: 0x0600EAD7 RID: 60119 RVA: 0x005BE3A9 File Offset: 0x005BC5A9
		internal SPStorageMetrics(long totalSize, DateTime lastModified, long totalFileStreamSize, long totalFileCount)
		{
			this.TotalSize = totalSize;
			this.LastModified = lastModified;
			this.TotalFileStreamSize = totalFileStreamSize;
			this.TotalFileCount = totalFileCount;
		}

		// Token: 0x170047D8 RID: 18392
		// (get) Token: 0x0600EAD8 RID: 60120 RVA: 0x005BE3CE File Offset: 0x005BC5CE
		// (set) Token: 0x0600EAD9 RID: 60121 RVA: 0x005BE3D6 File Offset: 0x005BC5D6
		[ClientCallableProperty(SetProperty = false)]
		public long TotalSize { get; internal set; }

		// Token: 0x170047D9 RID: 18393
		// (get) Token: 0x0600EADA RID: 60122 RVA: 0x005BE3DF File Offset: 0x005BC5DF
		// (set) Token: 0x0600EADB RID: 60123 RVA: 0x005BE3E7 File Offset: 0x005BC5E7
		[ClientCallableProperty(SetProperty = false)]
		public DateTime LastModified { get; internal set; }

		// Token: 0x170047DA RID: 18394
		// (get) Token: 0x0600EADC RID: 60124 RVA: 0x005BE3F0 File Offset: 0x005BC5F0
		// (set) Token: 0x0600EADD RID: 60125 RVA: 0x005BE3F8 File Offset: 0x005BC5F8
		[ClientCallableProperty(SetProperty = false)]
		public long TotalFileStreamSize { get; internal set; }

		// Token: 0x170047DB RID: 18395
		// (get) Token: 0x0600EADE RID: 60126 RVA: 0x005BE401 File Offset: 0x005BC601
		// (set) Token: 0x0600EADF RID: 60127 RVA: 0x005BE409 File Offset: 0x005BC609
		[ClientCallableProperty(SetProperty = false)]
		public long TotalFileCount { get; internal set; }
	}
}
