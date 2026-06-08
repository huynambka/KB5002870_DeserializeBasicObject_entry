using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x02000101 RID: 257
	internal class InsertedSignals : BaseSlapiEvent
	{
		// Token: 0x17000304 RID: 772
		// (get) Token: 0x06000A4C RID: 2636 RVA: 0x0008C4BC File Offset: 0x0008A6BC
		// (set) Token: 0x06000A4D RID: 2637 RVA: 0x0008C4C4 File Offset: 0x0008A6C4
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string InsertionPoint { get; private set; }

		// Token: 0x17000305 RID: 773
		// (get) Token: 0x06000A4E RID: 2638 RVA: 0x0008C4CD File Offset: 0x0008A6CD
		// (set) Token: 0x06000A4F RID: 2639 RVA: 0x0008C4D5 File Offset: 0x0008A6D5
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int NumberOfSignals { get; private set; }

		// Token: 0x17000306 RID: 774
		// (get) Token: 0x06000A50 RID: 2640 RVA: 0x0008C4DE File Offset: 0x0008A6DE
		// (set) Token: 0x06000A51 RID: 2641 RVA: 0x0008C4E6 File Offset: 0x0008A6E6
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long NumberOfCharactersInBatch { get; private set; }

		// Token: 0x17000307 RID: 775
		// (get) Token: 0x06000A52 RID: 2642 RVA: 0x0008C4EF File Offset: 0x0008A6EF
		// (set) Token: 0x06000A53 RID: 2643 RVA: 0x0008C4F7 File Offset: 0x0008A6F7
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string Exception { get; private set; }

		// Token: 0x17000308 RID: 776
		// (get) Token: 0x06000A54 RID: 2644 RVA: 0x0008C500 File Offset: 0x0008A700
		// (set) Token: 0x06000A55 RID: 2645 RVA: 0x0008C508 File Offset: 0x0008A708
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int NumberOfWrittenSignals { get; private set; }

		// Token: 0x17000309 RID: 777
		// (get) Token: 0x06000A56 RID: 2646 RVA: 0x0008C511 File Offset: 0x0008A711
		// (set) Token: 0x06000A57 RID: 2647 RVA: 0x0008C519 File Offset: 0x0008A719
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public DateTime InsertionTime { get; private set; }

		// Token: 0x1700030A RID: 778
		// (get) Token: 0x06000A58 RID: 2648 RVA: 0x0008C522 File Offset: 0x0008A722
		// (set) Token: 0x06000A59 RID: 2649 RVA: 0x0008C52A File Offset: 0x0008A72A
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long DurationInMilliseconds { get; private set; }

		// Token: 0x1700030B RID: 779
		// (get) Token: 0x06000A5A RID: 2650 RVA: 0x0008C533 File Offset: 0x0008A733
		// (set) Token: 0x06000A5B RID: 2651 RVA: 0x0008C53B File Offset: 0x0008A73B
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public bool IsClientError { get; private set; }

		// Token: 0x1700030C RID: 780
		// (get) Token: 0x06000A5C RID: 2652 RVA: 0x0008C544 File Offset: 0x0008A744
		// (set) Token: 0x06000A5D RID: 2653 RVA: 0x0008C54C File Offset: 0x0008A74C
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string SignalsSource { get; private set; }

		// Token: 0x1700030D RID: 781
		// (get) Token: 0x06000A5E RID: 2654 RVA: 0x0008C555 File Offset: 0x0008A755
		// (set) Token: 0x06000A5F RID: 2655 RVA: 0x0008C55D File Offset: 0x0008A75D
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int NumberOfDifferentUsers { get; private set; }

		// Token: 0x06000A60 RID: 2656 RVA: 0x0008C568 File Offset: 0x0008A768
		public InsertedSignals(SPLogEventUsageEntry entry)
			: base(entry)
		{
			object obj;
			if (entry.CustomProperties.TryGetValue("InsertionPoint", out obj))
			{
				this.InsertionPoint = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("NumberOfSignals", out obj) && obj is int)
			{
				this.NumberOfSignals = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("NumberOfCharactersInBatch", out obj) && obj is long)
			{
				this.NumberOfCharactersInBatch = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("Exception", out obj))
			{
				this.Exception = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("NumberOfWrittenSignals", out obj) && obj is int)
			{
				this.NumberOfWrittenSignals = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("InsertionTime", out obj) && obj is DateTime)
			{
				this.InsertionTime = (DateTime)obj;
			}
			if (entry.CustomProperties.TryGetValue("DurationInMilliseconds", out obj) && obj is long)
			{
				this.DurationInMilliseconds = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("IsClientError", out obj) && obj is bool)
			{
				this.IsClientError = (bool)obj;
			}
			if (entry.CustomProperties.TryGetValue("SignalsSource", out obj))
			{
				this.SignalsSource = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("NumberOfDifferentUsers", out obj) && obj is int)
			{
				this.NumberOfDifferentUsers = (int)obj;
			}
		}
	}
}
