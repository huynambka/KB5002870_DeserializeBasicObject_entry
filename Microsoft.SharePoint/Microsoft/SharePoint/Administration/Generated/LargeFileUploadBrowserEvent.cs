using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x020000F6 RID: 246
	internal class LargeFileUploadBrowserEvent : BaseSlapiEvent
	{
		// Token: 0x17000266 RID: 614
		// (get) Token: 0x06000905 RID: 2309 RVA: 0x0008A188 File Offset: 0x00088388
		// (set) Token: 0x06000906 RID: 2310 RVA: 0x0008A190 File Offset: 0x00088390
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string MimeType { get; private set; }

		// Token: 0x17000267 RID: 615
		// (get) Token: 0x06000907 RID: 2311 RVA: 0x0008A199 File Offset: 0x00088399
		// (set) Token: 0x06000908 RID: 2312 RVA: 0x0008A1A1 File Offset: 0x000883A1
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long FileSize { get; private set; }

		// Token: 0x17000268 RID: 616
		// (get) Token: 0x06000909 RID: 2313 RVA: 0x0008A1AA File Offset: 0x000883AA
		// (set) Token: 0x0600090A RID: 2314 RVA: 0x0008A1B2 File Offset: 0x000883B2
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public Guid UploadId { get; private set; }

		// Token: 0x17000269 RID: 617
		// (get) Token: 0x0600090B RID: 2315 RVA: 0x0008A1BB File Offset: 0x000883BB
		// (set) Token: 0x0600090C RID: 2316 RVA: 0x0008A1C3 File Offset: 0x000883C3
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string Method { get; private set; }

		// Token: 0x1700026A RID: 618
		// (get) Token: 0x0600090D RID: 2317 RVA: 0x0008A1CC File Offset: 0x000883CC
		// (set) Token: 0x0600090E RID: 2318 RVA: 0x0008A1D4 File Offset: 0x000883D4
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int ChunkNumber { get; private set; }

		// Token: 0x1700026B RID: 619
		// (get) Token: 0x0600090F RID: 2319 RVA: 0x0008A1DD File Offset: 0x000883DD
		// (set) Token: 0x06000910 RID: 2320 RVA: 0x0008A1E5 File Offset: 0x000883E5
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int ChunkSize { get; private set; }

		// Token: 0x1700026C RID: 620
		// (get) Token: 0x06000911 RID: 2321 RVA: 0x0008A1EE File Offset: 0x000883EE
		// (set) Token: 0x06000912 RID: 2322 RVA: 0x0008A1F6 File Offset: 0x000883F6
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int HttpStatus { get; private set; }

		// Token: 0x1700026D RID: 621
		// (get) Token: 0x06000913 RID: 2323 RVA: 0x0008A1FF File Offset: 0x000883FF
		// (set) Token: 0x06000914 RID: 2324 RVA: 0x0008A207 File Offset: 0x00088407
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long UploadTime { get; private set; }

		// Token: 0x06000915 RID: 2325 RVA: 0x0008A210 File Offset: 0x00088410
		public LargeFileUploadBrowserEvent(SPLogEventUsageEntry entry)
			: base(entry)
		{
			object obj;
			if (entry.CustomProperties.TryGetValue("MimeType", out obj))
			{
				this.MimeType = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("FileSize", out obj) && obj is long)
			{
				this.FileSize = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("UploadId", out obj) && obj is Guid)
			{
				this.UploadId = (Guid)obj;
			}
			if (entry.CustomProperties.TryGetValue("Method", out obj))
			{
				this.Method = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("ChunkNumber", out obj) && obj is int)
			{
				this.ChunkNumber = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("ChunkSize", out obj) && obj is int)
			{
				this.ChunkSize = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("HttpStatus", out obj) && obj is int)
			{
				this.HttpStatus = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("UploadTime", out obj) && obj is long)
			{
				this.UploadTime = (long)obj;
			}
		}
	}
}
