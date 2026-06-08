using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x02000118 RID: 280
	internal class TaxonomyCacheStatisticsLog : BaseSlapiEvent
	{
		// Token: 0x17000475 RID: 1141
		// (get) Token: 0x06000D45 RID: 3397 RVA: 0x00091408 File Offset: 0x0008F608
		// (set) Token: 0x06000D46 RID: 3398 RVA: 0x00091410 File Offset: 0x0008F610
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string ItemType { get; private set; }

		// Token: 0x17000476 RID: 1142
		// (get) Token: 0x06000D47 RID: 3399 RVA: 0x00091419 File Offset: 0x0008F619
		// (set) Token: 0x06000D48 RID: 3400 RVA: 0x00091421 File Offset: 0x0008F621
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long TotalLookups { get; private set; }

		// Token: 0x17000477 RID: 1143
		// (get) Token: 0x06000D49 RID: 3401 RVA: 0x0009142A File Offset: 0x0008F62A
		// (set) Token: 0x06000D4A RID: 3402 RVA: 0x00091432 File Offset: 0x0008F632
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long CacheHits { get; private set; }

		// Token: 0x17000478 RID: 1144
		// (get) Token: 0x06000D4B RID: 3403 RVA: 0x0009143B File Offset: 0x0008F63B
		// (set) Token: 0x06000D4C RID: 3404 RVA: 0x00091443 File Offset: 0x0008F643
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long CacheMisses { get; private set; }

		// Token: 0x17000479 RID: 1145
		// (get) Token: 0x06000D4D RID: 3405 RVA: 0x0009144C File Offset: 0x0008F64C
		// (set) Token: 0x06000D4E RID: 3406 RVA: 0x00091454 File Offset: 0x0008F654
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long TotalLookupMilliseconds { get; private set; }

		// Token: 0x06000D4F RID: 3407 RVA: 0x00091460 File Offset: 0x0008F660
		public TaxonomyCacheStatisticsLog(SPLogEventUsageEntry entry)
			: base(entry)
		{
			object obj;
			if (entry.CustomProperties.TryGetValue("ItemType", out obj))
			{
				this.ItemType = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("TotalLookups", out obj) && obj is long)
			{
				this.TotalLookups = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("CacheHits", out obj) && obj is long)
			{
				this.CacheHits = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("CacheMisses", out obj) && obj is long)
			{
				this.CacheMisses = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("TotalLookupMilliseconds", out obj) && obj is long)
			{
				this.TotalLookupMilliseconds = (long)obj;
			}
		}
	}
}
