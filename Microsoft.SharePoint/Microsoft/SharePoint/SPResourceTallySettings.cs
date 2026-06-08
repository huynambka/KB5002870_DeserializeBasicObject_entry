using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint
{
	// Token: 0x02001DF9 RID: 7673
	internal class SPResourceTallySettings
	{
		// Token: 0x06012F0F RID: 77583 RVA: 0x0074921D File Offset: 0x0074741D
		internal SPResourceTallySettings(SPLongTickTimer timer, SPResourceKind resourceKind, SPResourceTallyDistributedCache distributedCache, int logLimit, int limit, SPResourceTallyType tallyType, Dictionary<string, SPResourceThrottlingThresholds> customThrottlingLimits = null)
		{
			this.Timer = timer;
			this.ResourceKind = resourceKind;
			this.DistributedCache = distributedCache;
			this.LogLimit = logLimit;
			this.Limit = limit;
			this.ResourceTallyType = tallyType;
			this.CustomThrottlingLimits = customThrottlingLimits;
		}

		// Token: 0x17005B58 RID: 23384
		// (get) Token: 0x06012F10 RID: 77584 RVA: 0x0074925A File Offset: 0x0074745A
		// (set) Token: 0x06012F11 RID: 77585 RVA: 0x00749262 File Offset: 0x00747462
		internal SPLongTickTimer Timer { get; private set; }

		// Token: 0x17005B59 RID: 23385
		// (get) Token: 0x06012F12 RID: 77586 RVA: 0x0074926B File Offset: 0x0074746B
		// (set) Token: 0x06012F13 RID: 77587 RVA: 0x00749273 File Offset: 0x00747473
		internal SPResourceKind ResourceKind { get; private set; }

		// Token: 0x17005B5A RID: 23386
		// (get) Token: 0x06012F14 RID: 77588 RVA: 0x0074927C File Offset: 0x0074747C
		// (set) Token: 0x06012F15 RID: 77589 RVA: 0x00749284 File Offset: 0x00747484
		internal SPResourceTallyDistributedCache DistributedCache { get; private set; }

		// Token: 0x17005B5B RID: 23387
		// (get) Token: 0x06012F16 RID: 77590 RVA: 0x0074928D File Offset: 0x0074748D
		// (set) Token: 0x06012F17 RID: 77591 RVA: 0x00749295 File Offset: 0x00747495
		internal int LogLimit { get; private set; }

		// Token: 0x17005B5C RID: 23388
		// (get) Token: 0x06012F18 RID: 77592 RVA: 0x0074929E File Offset: 0x0074749E
		// (set) Token: 0x06012F19 RID: 77593 RVA: 0x007492A6 File Offset: 0x007474A6
		internal int Limit { get; private set; }

		// Token: 0x17005B5D RID: 23389
		// (get) Token: 0x06012F1A RID: 77594 RVA: 0x007492AF File Offset: 0x007474AF
		// (set) Token: 0x06012F1B RID: 77595 RVA: 0x007492B7 File Offset: 0x007474B7
		internal SPResourceTallyType ResourceTallyType { get; private set; }

		// Token: 0x17005B5E RID: 23390
		// (get) Token: 0x06012F1C RID: 77596 RVA: 0x007492C0 File Offset: 0x007474C0
		// (set) Token: 0x06012F1D RID: 77597 RVA: 0x007492C8 File Offset: 0x007474C8
		internal Dictionary<string, SPResourceThrottlingThresholds> CustomThrottlingLimits { get; private set; }
	}
}
