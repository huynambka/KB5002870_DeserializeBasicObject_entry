using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x020000E8 RID: 232
	internal class BcsUsage : BaseSlapiEvent
	{
		// Token: 0x17000226 RID: 550
		// (get) Token: 0x06000877 RID: 2167 RVA: 0x00089320 File Offset: 0x00087520
		// (set) Token: 0x06000878 RID: 2168 RVA: 0x00089328 File Offset: 0x00087528
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string BcsRequestName { get; private set; }

		// Token: 0x17000227 RID: 551
		// (get) Token: 0x06000879 RID: 2169 RVA: 0x00089331 File Offset: 0x00087531
		// (set) Token: 0x0600087A RID: 2170 RVA: 0x00089339 File Offset: 0x00087539
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string BcsSystem { get; private set; }

		// Token: 0x17000228 RID: 552
		// (get) Token: 0x0600087B RID: 2171 RVA: 0x00089342 File Offset: 0x00087542
		// (set) Token: 0x0600087C RID: 2172 RVA: 0x0008934A File Offset: 0x0008754A
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string BcsMethod { get; private set; }

		// Token: 0x17000229 RID: 553
		// (get) Token: 0x0600087D RID: 2173 RVA: 0x00089353 File Offset: 0x00087553
		// (set) Token: 0x0600087E RID: 2174 RVA: 0x0008935B File Offset: 0x0008755B
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string BcsLobsystemId { get; private set; }

		// Token: 0x1700022A RID: 554
		// (get) Token: 0x0600087F RID: 2175 RVA: 0x00089364 File Offset: 0x00087564
		// (set) Token: 0x06000880 RID: 2176 RVA: 0x0008936C File Offset: 0x0008756C
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string BcsEntityId { get; private set; }

		// Token: 0x1700022B RID: 555
		// (get) Token: 0x06000881 RID: 2177 RVA: 0x00089375 File Offset: 0x00087575
		// (set) Token: 0x06000882 RID: 2178 RVA: 0x0008937D File Offset: 0x0008757D
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int BcsEntityCount { get; private set; }

		// Token: 0x1700022C RID: 556
		// (get) Token: 0x06000883 RID: 2179 RVA: 0x00089386 File Offset: 0x00087586
		// (set) Token: 0x06000884 RID: 2180 RVA: 0x0008938E File Offset: 0x0008758E
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string BcsReservedFieldOne { get; private set; }

		// Token: 0x1700022D RID: 557
		// (get) Token: 0x06000885 RID: 2181 RVA: 0x00089397 File Offset: 0x00087597
		// (set) Token: 0x06000886 RID: 2182 RVA: 0x0008939F File Offset: 0x0008759F
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string BcsReservedFieldTwo { get; private set; }

		// Token: 0x06000887 RID: 2183 RVA: 0x000893A8 File Offset: 0x000875A8
		public BcsUsage(SPLogEventUsageEntry entry)
			: base(entry)
		{
			object obj;
			if (entry.CustomProperties.TryGetValue("BcsRequestName", out obj))
			{
				this.BcsRequestName = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("BcsSystem", out obj))
			{
				this.BcsSystem = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("BcsMethod", out obj))
			{
				this.BcsMethod = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("BcsLobsystemId", out obj))
			{
				this.BcsLobsystemId = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("BcsEntityId", out obj))
			{
				this.BcsEntityId = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("BcsEntityCount", out obj) && obj is int)
			{
				this.BcsEntityCount = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("BcsReservedFieldOne", out obj))
			{
				this.BcsReservedFieldOne = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("BcsReservedFieldTwo", out obj))
			{
				this.BcsReservedFieldTwo = obj as string;
			}
		}
	}
}
