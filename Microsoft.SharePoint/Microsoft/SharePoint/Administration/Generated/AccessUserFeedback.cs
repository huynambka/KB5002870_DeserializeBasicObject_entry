using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x0200011A RID: 282
	internal class AccessUserFeedback : BaseSlapiEvent
	{
		// Token: 0x1700047F RID: 1151
		// (get) Token: 0x06000D5B RID: 3419 RVA: 0x00091648 File Offset: 0x0008F848
		// (set) Token: 0x06000D5C RID: 3420 RVA: 0x00091650 File Offset: 0x0008F850
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string Tag { get; private set; }

		// Token: 0x17000480 RID: 1152
		// (get) Token: 0x06000D5D RID: 3421 RVA: 0x00091659 File Offset: 0x0008F859
		// (set) Token: 0x06000D5E RID: 3422 RVA: 0x00091661 File Offset: 0x0008F861
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string Feedback { get; private set; }

		// Token: 0x17000481 RID: 1153
		// (get) Token: 0x06000D5F RID: 3423 RVA: 0x0009166A File Offset: 0x0008F86A
		// (set) Token: 0x06000D60 RID: 3424 RVA: 0x00091672 File Offset: 0x0008F872
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string UserAgent { get; private set; }

		// Token: 0x17000482 RID: 1154
		// (get) Token: 0x06000D61 RID: 3425 RVA: 0x0009167B File Offset: 0x0008F87B
		// (set) Token: 0x06000D62 RID: 3426 RVA: 0x00091683 File Offset: 0x0008F883
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public DateTime ClientTime { get; private set; }

		// Token: 0x17000483 RID: 1155
		// (get) Token: 0x06000D63 RID: 3427 RVA: 0x0009168C File Offset: 0x0008F88C
		// (set) Token: 0x06000D64 RID: 3428 RVA: 0x00091694 File Offset: 0x0008F894
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int FeedbackType { get; private set; }

		// Token: 0x17000484 RID: 1156
		// (get) Token: 0x06000D65 RID: 3429 RVA: 0x0009169D File Offset: 0x0008F89D
		// (set) Token: 0x06000D66 RID: 3430 RVA: 0x000916A5 File Offset: 0x0008F8A5
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string SessionId { get; private set; }

		// Token: 0x17000485 RID: 1157
		// (get) Token: 0x06000D67 RID: 3431 RVA: 0x000916AE File Offset: 0x0008F8AE
		// (set) Token: 0x06000D68 RID: 3432 RVA: 0x000916B6 File Offset: 0x0008F8B6
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string Misc { get; private set; }

		// Token: 0x06000D69 RID: 3433 RVA: 0x000916C0 File Offset: 0x0008F8C0
		public AccessUserFeedback(SPLogEventUsageEntry entry)
			: base(entry)
		{
			object obj;
			if (entry.CustomProperties.TryGetValue("Tag", out obj))
			{
				this.Tag = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("Feedback", out obj))
			{
				this.Feedback = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("UserAgent", out obj))
			{
				this.UserAgent = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("ClientTime", out obj) && obj is DateTime)
			{
				this.ClientTime = (DateTime)obj;
			}
			if (entry.CustomProperties.TryGetValue("FeedbackType", out obj) && obj is int)
			{
				this.FeedbackType = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("SessionId", out obj))
			{
				this.SessionId = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("Misc", out obj))
			{
				this.Misc = obj as string;
			}
		}
	}
}
