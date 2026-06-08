using System;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000896 RID: 2198
	internal class SPExtensionMapCacheLogEntry
	{
		// Token: 0x1700190C RID: 6412
		// (get) Token: 0x060059C5 RID: 22981 RVA: 0x002B23E5 File Offset: 0x002B05E5
		// (set) Token: 0x060059C6 RID: 22982 RVA: 0x002B23ED File Offset: 0x002B05ED
		public DateTime TimeStamp { get; set; }

		// Token: 0x1700190D RID: 6413
		// (get) Token: 0x060059C7 RID: 22983 RVA: 0x002B23F6 File Offset: 0x002B05F6
		// (set) Token: 0x060059C8 RID: 22984 RVA: 0x002B23FE File Offset: 0x002B05FE
		public SPExtensionMapCacheActivity Activity { get; set; }

		// Token: 0x1700190E RID: 6414
		// (get) Token: 0x060059C9 RID: 22985 RVA: 0x002B2407 File Offset: 0x002B0607
		// (set) Token: 0x060059CA RID: 22986 RVA: 0x002B240F File Offset: 0x002B060F
		public string ProcessName { get; set; }

		// Token: 0x1700190F RID: 6415
		// (get) Token: 0x060059CB RID: 22987 RVA: 0x002B2418 File Offset: 0x002B0618
		// (set) Token: 0x060059CC RID: 22988 RVA: 0x002B2420 File Offset: 0x002B0620
		public int ProcessId { get; set; }

		// Token: 0x17001910 RID: 6416
		// (get) Token: 0x060059CD RID: 22989 RVA: 0x002B2429 File Offset: 0x002B0629
		// (set) Token: 0x060059CE RID: 22990 RVA: 0x002B2431 File Offset: 0x002B0631
		public int ThreadId { get; set; }

		// Token: 0x17001911 RID: 6417
		// (get) Token: 0x060059CF RID: 22991 RVA: 0x002B243A File Offset: 0x002B063A
		// (set) Token: 0x060059D0 RID: 22992 RVA: 0x002B2442 File Offset: 0x002B0642
		public Guid SiteSubscriptionId { get; set; }

		// Token: 0x17001912 RID: 6418
		// (get) Token: 0x060059D1 RID: 22993 RVA: 0x002B244B File Offset: 0x002B064B
		// (set) Token: 0x060059D2 RID: 22994 RVA: 0x002B2453 File Offset: 0x002B0653
		public string Data1 { get; set; }

		// Token: 0x17001913 RID: 6419
		// (get) Token: 0x060059D3 RID: 22995 RVA: 0x002B245C File Offset: 0x002B065C
		// (set) Token: 0x060059D4 RID: 22996 RVA: 0x002B2464 File Offset: 0x002B0664
		public string Data2 { get; set; }

		// Token: 0x060059D5 RID: 22997 RVA: 0x002B2478 File Offset: 0x002B0678
		public static SPExtensionMapCacheLogEntry Parse(string s)
		{
			SPExtensionMapCacheLogEntry spextensionMapCacheLogEntry = new SPExtensionMapCacheLogEntry();
			string[] array = s.Split(new char[] { '\t', '[', ']' }, StringSplitOptions.RemoveEmptyEntries);
			DateTime dateTime;
			DateTime.TryParse(array[0], out dateTime);
			spextensionMapCacheLogEntry.TimeStamp = dateTime;
			spextensionMapCacheLogEntry.ProcessName = array[1].Trim();
			spextensionMapCacheLogEntry.ProcessId = int.Parse(array[2]);
			spextensionMapCacheLogEntry.ThreadId = int.Parse(array[3]);
			SPExtensionMapCacheActivity spextensionMapCacheActivity;
			Enum.TryParse<SPExtensionMapCacheActivity>(array[4], out spextensionMapCacheActivity);
			spextensionMapCacheLogEntry.Activity = spextensionMapCacheActivity;
			Guid guid;
			Guid.TryParse(array[5], out guid);
			spextensionMapCacheLogEntry.SiteSubscriptionId = guid;
			if (array.Length > 6)
			{
				spextensionMapCacheLogEntry.Data1 = array[6];
			}
			if (array.Length > 7)
			{
				spextensionMapCacheLogEntry.Data2 = array[7];
			}
			return spextensionMapCacheLogEntry;
		}

		// Token: 0x060059D6 RID: 22998 RVA: 0x002B2524 File Offset: 0x002B0724
		public override string ToString()
		{
			return string.Format("[{0}][{1}][{2}][{3}][{4}][{5}][{6}][{7}]", new object[]
			{
				this.TimeStamp,
				this.ProcessName,
				this.ProcessId,
				this.ThreadId,
				this.Activity,
				this.SiteSubscriptionId,
				(this.Data1 == null) ? string.Empty : this.Data1,
				(this.Data2 == null) ? string.Empty : this.Data2
			});
		}
	}
}
