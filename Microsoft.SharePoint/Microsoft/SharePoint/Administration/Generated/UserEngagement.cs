using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x020000BE RID: 190
	internal class UserEngagement : BaseSlapiEvent
	{
		// Token: 0x17000108 RID: 264
		// (get) Token: 0x06000611 RID: 1553 RVA: 0x00085474 File Offset: 0x00083674
		// (set) Token: 0x06000612 RID: 1554 RVA: 0x0008547C File Offset: 0x0008367C
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string EngagementName { get; private set; }

		// Token: 0x17000109 RID: 265
		// (get) Token: 0x06000613 RID: 1555 RVA: 0x00085485 File Offset: 0x00083685
		// (set) Token: 0x06000614 RID: 1556 RVA: 0x0008548D File Offset: 0x0008368D
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string UserAgent { get; private set; }

		// Token: 0x1700010A RID: 266
		// (get) Token: 0x06000615 RID: 1557 RVA: 0x00085496 File Offset: 0x00083696
		// (set) Token: 0x06000616 RID: 1558 RVA: 0x0008549E File Offset: 0x0008369E
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.HashAndEncrypt)]
		public string Properties { get; private set; }

		// Token: 0x1700010B RID: 267
		// (get) Token: 0x06000617 RID: 1559 RVA: 0x000854A7 File Offset: 0x000836A7
		// (set) Token: 0x06000618 RID: 1560 RVA: 0x000854AF File Offset: 0x000836AF
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string UserKey { get; private set; }

		// Token: 0x1700010C RID: 268
		// (get) Token: 0x06000619 RID: 1561 RVA: 0x000854B8 File Offset: 0x000836B8
		// (set) Token: 0x0600061A RID: 1562 RVA: 0x000854C0 File Offset: 0x000836C0
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public Guid EngagementId { get; private set; }

		// Token: 0x1700010D RID: 269
		// (get) Token: 0x0600061B RID: 1563 RVA: 0x000854C9 File Offset: 0x000836C9
		// (set) Token: 0x0600061C RID: 1564 RVA: 0x000854D1 File Offset: 0x000836D1
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string LogType { get; private set; }

		// Token: 0x1700010E RID: 270
		// (get) Token: 0x0600061D RID: 1565 RVA: 0x000854DA File Offset: 0x000836DA
		// (set) Token: 0x0600061E RID: 1566 RVA: 0x000854E2 File Offset: 0x000836E2
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long Duration { get; private set; }

		// Token: 0x1700010F RID: 271
		// (get) Token: 0x0600061F RID: 1567 RVA: 0x000854EB File Offset: 0x000836EB
		// (set) Token: 0x06000620 RID: 1568 RVA: 0x000854F3 File Offset: 0x000836F3
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string Source { get; private set; }

		// Token: 0x17000110 RID: 272
		// (get) Token: 0x06000621 RID: 1569 RVA: 0x000854FC File Offset: 0x000836FC
		// (set) Token: 0x06000622 RID: 1570 RVA: 0x00085504 File Offset: 0x00083704
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string ClientLanguage { get; private set; }

		// Token: 0x17000111 RID: 273
		// (get) Token: 0x06000623 RID: 1571 RVA: 0x0008550D File Offset: 0x0008370D
		// (set) Token: 0x06000624 RID: 1572 RVA: 0x00085515 File Offset: 0x00083715
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string ServerLanguage { get; private set; }

		// Token: 0x17000112 RID: 274
		// (get) Token: 0x06000625 RID: 1573 RVA: 0x0008551E File Offset: 0x0008371E
		// (set) Token: 0x06000626 RID: 1574 RVA: 0x00085526 File Offset: 0x00083726
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string SiteId { get; private set; }

		// Token: 0x17000113 RID: 275
		// (get) Token: 0x06000627 RID: 1575 RVA: 0x0008552F File Offset: 0x0008372F
		// (set) Token: 0x06000628 RID: 1576 RVA: 0x00085537 File Offset: 0x00083737
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string WebId { get; private set; }

		// Token: 0x17000114 RID: 276
		// (get) Token: 0x06000629 RID: 1577 RVA: 0x00085540 File Offset: 0x00083740
		// (set) Token: 0x0600062A RID: 1578 RVA: 0x00085548 File Offset: 0x00083748
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string ListId { get; private set; }

		// Token: 0x17000115 RID: 277
		// (get) Token: 0x0600062B RID: 1579 RVA: 0x00085551 File Offset: 0x00083751
		// (set) Token: 0x0600062C RID: 1580 RVA: 0x00085559 File Offset: 0x00083759
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string GroupId { get; private set; }

		// Token: 0x0600062D RID: 1581 RVA: 0x00085564 File Offset: 0x00083764
		public UserEngagement(SPLogEventUsageEntry entry)
			: base(entry)
		{
			object obj;
			if (entry.CustomProperties.TryGetValue("EngagementName", out obj))
			{
				this.EngagementName = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("UserAgent", out obj))
			{
				this.UserAgent = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("Properties", out obj))
			{
				this.Properties = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("UserKey", out obj))
			{
				this.UserKey = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("EngagementId", out obj) && obj is Guid)
			{
				this.EngagementId = (Guid)obj;
			}
			if (entry.CustomProperties.TryGetValue("LogType", out obj))
			{
				this.LogType = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("Duration", out obj) && obj is long)
			{
				this.Duration = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("Source", out obj))
			{
				this.Source = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("ClientLanguage", out obj))
			{
				this.ClientLanguage = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("ServerLanguage", out obj))
			{
				this.ServerLanguage = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("SiteId", out obj))
			{
				this.SiteId = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("WebId", out obj))
			{
				this.WebId = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("ListId", out obj))
			{
				this.ListId = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("GroupId", out obj))
			{
				this.GroupId = obj as string;
			}
		}
	}
}
