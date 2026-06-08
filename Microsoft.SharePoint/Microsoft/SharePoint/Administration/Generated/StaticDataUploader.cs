using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x020000C5 RID: 197
	internal class StaticDataUploader : BaseSlapiEvent
	{
		// Token: 0x1700013B RID: 315
		// (get) Token: 0x0600067E RID: 1662 RVA: 0x00085F10 File Offset: 0x00084110
		// (set) Token: 0x0600067F RID: 1663 RVA: 0x00085F18 File Offset: 0x00084118
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string DataType { get; private set; }

		// Token: 0x1700013C RID: 316
		// (get) Token: 0x06000680 RID: 1664 RVA: 0x00085F21 File Offset: 0x00084121
		// (set) Token: 0x06000681 RID: 1665 RVA: 0x00085F29 File Offset: 0x00084129
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public Guid ContentDBId { get; private set; }

		// Token: 0x1700013D RID: 317
		// (get) Token: 0x06000682 RID: 1666 RVA: 0x00085F32 File Offset: 0x00084132
		// (set) Token: 0x06000683 RID: 1667 RVA: 0x00085F3A File Offset: 0x0008413A
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public bool TimerJobRunningResult { get; private set; }

		// Token: 0x1700013E RID: 318
		// (get) Token: 0x06000684 RID: 1668 RVA: 0x00085F43 File Offset: 0x00084143
		// (set) Token: 0x06000685 RID: 1669 RVA: 0x00085F4B File Offset: 0x0008414B
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int RunningTimeInSec { get; private set; }

		// Token: 0x1700013F RID: 319
		// (get) Token: 0x06000686 RID: 1670 RVA: 0x00085F54 File Offset: 0x00084154
		// (set) Token: 0x06000687 RID: 1671 RVA: 0x00085F5C File Offset: 0x0008415C
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int RecordNumber { get; private set; }

		// Token: 0x17000140 RID: 320
		// (get) Token: 0x06000688 RID: 1672 RVA: 0x00085F65 File Offset: 0x00084165
		// (set) Token: 0x06000689 RID: 1673 RVA: 0x00085F6D File Offset: 0x0008416D
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string ErrorMessage { get; private set; }

		// Token: 0x0600068A RID: 1674 RVA: 0x00085F78 File Offset: 0x00084178
		public StaticDataUploader(SPLogEventUsageEntry entry)
			: base(entry)
		{
			object obj;
			if (entry.CustomProperties.TryGetValue("DataType", out obj))
			{
				this.DataType = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("ContentDBId", out obj) && obj is Guid)
			{
				this.ContentDBId = (Guid)obj;
			}
			if (entry.CustomProperties.TryGetValue("TimerJobRunningResult", out obj) && obj is bool)
			{
				this.TimerJobRunningResult = (bool)obj;
			}
			if (entry.CustomProperties.TryGetValue("RunningTimeInSec", out obj) && obj is int)
			{
				this.RunningTimeInSec = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("RecordNumber", out obj) && obj is int)
			{
				this.RecordNumber = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("ErrorMessage", out obj))
			{
				this.ErrorMessage = obj as string;
			}
		}
	}
}
