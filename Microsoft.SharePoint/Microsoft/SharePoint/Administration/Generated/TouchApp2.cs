using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x020000C9 RID: 201
	internal class TouchApp2 : BaseSlapiEvent
	{
		// Token: 0x1700014C RID: 332
		// (get) Token: 0x060006A4 RID: 1700 RVA: 0x000862E8 File Offset: 0x000844E8
		// (set) Token: 0x060006A5 RID: 1701 RVA: 0x000862F0 File Offset: 0x000844F0
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string Tag { get; private set; }

		// Token: 0x1700014D RID: 333
		// (get) Token: 0x060006A6 RID: 1702 RVA: 0x000862F9 File Offset: 0x000844F9
		// (set) Token: 0x060006A7 RID: 1703 RVA: 0x00086301 File Offset: 0x00084501
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int Level { get; private set; }

		// Token: 0x1700014E RID: 334
		// (get) Token: 0x060006A8 RID: 1704 RVA: 0x0008630A File Offset: 0x0008450A
		// (set) Token: 0x060006A9 RID: 1705 RVA: 0x00086312 File Offset: 0x00084512
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.HashAndEncrypt)]
		public string Message { get; private set; }

		// Token: 0x1700014F RID: 335
		// (get) Token: 0x060006AA RID: 1706 RVA: 0x0008631B File Offset: 0x0008451B
		// (set) Token: 0x060006AB RID: 1707 RVA: 0x00086323 File Offset: 0x00084523
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string UserAgent { get; private set; }

		// Token: 0x17000150 RID: 336
		// (get) Token: 0x060006AC RID: 1708 RVA: 0x0008632C File Offset: 0x0008452C
		// (set) Token: 0x060006AD RID: 1709 RVA: 0x00086334 File Offset: 0x00084534
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string LastSeenCorrelationId { get; private set; }

		// Token: 0x060006AE RID: 1710 RVA: 0x00086340 File Offset: 0x00084540
		public TouchApp2(SPLogEventUsageEntry entry)
			: base(entry)
		{
			object obj;
			if (entry.CustomProperties.TryGetValue("Tag", out obj))
			{
				this.Tag = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("Level", out obj) && obj is int)
			{
				this.Level = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("Message", out obj))
			{
				this.Message = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("UserAgent", out obj))
			{
				this.UserAgent = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("LastSeenCorrelationId", out obj))
			{
				this.LastSeenCorrelationId = obj as string;
			}
		}
	}
}
