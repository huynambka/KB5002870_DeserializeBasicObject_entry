using System;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002154 RID: 8532
	internal class SystemDateTimeProvider : IDateTimeProvider
	{
		// Token: 0x1700641C RID: 25628
		// (get) Token: 0x06014DE2 RID: 85474 RVA: 0x0080A255 File Offset: 0x00808455
		public static SystemDateTimeProvider Instance
		{
			get
			{
				return SystemDateTimeProvider.instance;
			}
		}

		// Token: 0x1700641D RID: 25629
		// (get) Token: 0x06014DE3 RID: 85475 RVA: 0x0080A25C File Offset: 0x0080845C
		public DateTime UtcNow
		{
			get
			{
				return DateTime.UtcNow;
			}
		}

		// Token: 0x1700641E RID: 25630
		// (get) Token: 0x06014DE4 RID: 85476 RVA: 0x0080A263 File Offset: 0x00808463
		public DateTime Now
		{
			get
			{
				return DateTime.Now;
			}
		}

		// Token: 0x0400D952 RID: 55634
		private static SystemDateTimeProvider instance = new SystemDateTimeProvider();
	}
}
