using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x0200010C RID: 268
	internal class PerfFileTransfer : BaseSlapiEvent
	{
		// Token: 0x170003E6 RID: 998
		// (get) Token: 0x06000C1B RID: 3099 RVA: 0x0008F5E4 File Offset: 0x0008D7E4
		// (set) Token: 0x06000C1C RID: 3100 RVA: 0x0008F5EC File Offset: 0x0008D7EC
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public bool IsUpload { get; private set; }

		// Token: 0x170003E7 RID: 999
		// (get) Token: 0x06000C1D RID: 3101 RVA: 0x0008F5F5 File Offset: 0x0008D7F5
		// (set) Token: 0x06000C1E RID: 3102 RVA: 0x0008F5FD File Offset: 0x0008D7FD
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long FileSize { get; private set; }

		// Token: 0x170003E8 RID: 1000
		// (get) Token: 0x06000C1F RID: 3103 RVA: 0x0008F606 File Offset: 0x0008D806
		// (set) Token: 0x06000C20 RID: 3104 RVA: 0x0008F60E File Offset: 0x0008D80E
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long PutFileOptions { get; private set; }

		// Token: 0x170003E9 RID: 1001
		// (get) Token: 0x06000C21 RID: 3105 RVA: 0x0008F617 File Offset: 0x0008D817
		// (set) Token: 0x06000C22 RID: 3106 RVA: 0x0008F61F File Offset: 0x0008D81F
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public bool CloneStreamNeeded { get; private set; }

		// Token: 0x170003EA RID: 1002
		// (get) Token: 0x06000C23 RID: 3107 RVA: 0x0008F628 File Offset: 0x0008D828
		// (set) Token: 0x06000C24 RID: 3108 RVA: 0x0008F630 File Offset: 0x0008D830
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public bool CloneUnknownStream { get; private set; }

		// Token: 0x06000C25 RID: 3109 RVA: 0x0008F63C File Offset: 0x0008D83C
		public PerfFileTransfer(SPLogEventUsageEntry entry)
			: base(entry)
		{
			object obj;
			if (entry.CustomProperties.TryGetValue("IsUpload", out obj) && obj is bool)
			{
				this.IsUpload = (bool)obj;
			}
			if (entry.CustomProperties.TryGetValue("FileSize", out obj) && obj is long)
			{
				this.FileSize = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("PutFileOptions", out obj) && obj is long)
			{
				this.PutFileOptions = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("CloneStreamNeeded", out obj) && obj is bool)
			{
				this.CloneStreamNeeded = (bool)obj;
			}
			if (entry.CustomProperties.TryGetValue("CloneUnknownStream", out obj) && obj is bool)
			{
				this.CloneUnknownStream = (bool)obj;
			}
		}
	}
}
