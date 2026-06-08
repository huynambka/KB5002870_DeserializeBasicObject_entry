using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x020000F5 RID: 245
	internal class LargeFileUploadCallEvent : BaseSlapiEvent
	{
		// Token: 0x17000262 RID: 610
		// (get) Token: 0x060008FC RID: 2300 RVA: 0x0008A098 File Offset: 0x00088298
		// (set) Token: 0x060008FD RID: 2301 RVA: 0x0008A0A0 File Offset: 0x000882A0
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string Method { get; private set; }

		// Token: 0x17000263 RID: 611
		// (get) Token: 0x060008FE RID: 2302 RVA: 0x0008A0A9 File Offset: 0x000882A9
		// (set) Token: 0x060008FF RID: 2303 RVA: 0x0008A0B1 File Offset: 0x000882B1
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public Guid UploadId { get; private set; }

		// Token: 0x17000264 RID: 612
		// (get) Token: 0x06000900 RID: 2304 RVA: 0x0008A0BA File Offset: 0x000882BA
		// (set) Token: 0x06000901 RID: 2305 RVA: 0x0008A0C2 File Offset: 0x000882C2
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long FileOffset { get; private set; }

		// Token: 0x17000265 RID: 613
		// (get) Token: 0x06000902 RID: 2306 RVA: 0x0008A0CB File Offset: 0x000882CB
		// (set) Token: 0x06000903 RID: 2307 RVA: 0x0008A0D3 File Offset: 0x000882D3
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long Length { get; private set; }

		// Token: 0x06000904 RID: 2308 RVA: 0x0008A0DC File Offset: 0x000882DC
		public LargeFileUploadCallEvent(SPLogEventUsageEntry entry)
			: base(entry)
		{
			object obj;
			if (entry.CustomProperties.TryGetValue("Method", out obj))
			{
				this.Method = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("UploadId", out obj) && obj is Guid)
			{
				this.UploadId = (Guid)obj;
			}
			if (entry.CustomProperties.TryGetValue("FileOffset", out obj) && obj is long)
			{
				this.FileOffset = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("Length", out obj) && obj is long)
			{
				this.Length = (long)obj;
			}
		}
	}
}
