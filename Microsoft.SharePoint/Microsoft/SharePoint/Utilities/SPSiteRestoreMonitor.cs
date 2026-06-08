using System;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020020FE RID: 8446
	internal sealed class SPSiteRestoreMonitor : ISPScopedPerformanceMonitor, IDisposable, ISPPerformanceMonitor
	{
		// Token: 0x17006381 RID: 25473
		// (get) Token: 0x06014BD4 RID: 84948 RVA: 0x007FFDB0 File Offset: 0x007FDFB0
		public string Name
		{
			get
			{
				return "Site Restore Monitor";
			}
		}

		// Token: 0x17006382 RID: 25474
		// (get) Token: 0x06014BD5 RID: 84949 RVA: 0x007FFDB7 File Offset: 0x007FDFB7
		public object Value
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17006383 RID: 25475
		// (get) Token: 0x06014BD6 RID: 84950 RVA: 0x007FFDBA File Offset: 0x007FDFBA
		public string Description
		{
			get
			{
				return "Record performance data related to site restore";
			}
		}

		// Token: 0x17006384 RID: 25476
		// (get) Token: 0x06014BD7 RID: 84951 RVA: 0x007FFDC1 File Offset: 0x007FDFC1
		public bool ValueIsExcessive
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06014BD9 RID: 84953 RVA: 0x007FFDCC File Offset: 0x007FDFCC
		void IDisposable.Dispose()
		{
		}

		// Token: 0x06014BDA RID: 84954 RVA: 0x007FFDCE File Offset: 0x007FDFCE
		public string RenderValueForWeb()
		{
			return "";
		}

		// Token: 0x17006385 RID: 25477
		// (get) Token: 0x06014BDB RID: 84955 RVA: 0x007FFDD5 File Offset: 0x007FDFD5
		// (set) Token: 0x06014BDC RID: 84956 RVA: 0x007FFDDD File Offset: 0x007FDFDD
		public long SiteRestoreTimeMs { get; set; }

		// Token: 0x17006386 RID: 25478
		// (get) Token: 0x06014BDD RID: 84957 RVA: 0x007FFDE6 File Offset: 0x007FDFE6
		// (set) Token: 0x06014BDE RID: 84958 RVA: 0x007FFDEE File Offset: 0x007FDFEE
		public long SiteRestoreSqlQueryCount { get; set; }

		// Token: 0x17006387 RID: 25479
		// (get) Token: 0x06014BDF RID: 84959 RVA: 0x007FFDF7 File Offset: 0x007FDFF7
		// (set) Token: 0x06014BE0 RID: 84960 RVA: 0x007FFDFF File Offset: 0x007FDFFF
		public long RowRestoreTimeMs { get; set; }

		// Token: 0x17006388 RID: 25480
		// (get) Token: 0x06014BE1 RID: 84961 RVA: 0x007FFE08 File Offset: 0x007FE008
		// (set) Token: 0x06014BE2 RID: 84962 RVA: 0x007FFE10 File Offset: 0x007FE010
		public long TotalRowCount { get; set; }

		// Token: 0x17006389 RID: 25481
		// (get) Token: 0x06014BE3 RID: 84963 RVA: 0x007FFE19 File Offset: 0x007FE019
		// (set) Token: 0x06014BE4 RID: 84964 RVA: 0x007FFE21 File Offset: 0x007FE021
		public int TotalTableCount { get; set; }

		// Token: 0x1700638A RID: 25482
		// (get) Token: 0x06014BE5 RID: 84965 RVA: 0x007FFE2A File Offset: 0x007FE02A
		// (set) Token: 0x06014BE6 RID: 84966 RVA: 0x007FFE32 File Offset: 0x007FE032
		public long StreamRestoreTimeMs { get; set; }

		// Token: 0x1700638B RID: 25483
		// (get) Token: 0x06014BE7 RID: 84967 RVA: 0x007FFE3B File Offset: 0x007FE03B
		// (set) Token: 0x06014BE8 RID: 84968 RVA: 0x007FFE43 File Offset: 0x007FE043
		public long TotalStreamCount { get; set; }
	}
}
