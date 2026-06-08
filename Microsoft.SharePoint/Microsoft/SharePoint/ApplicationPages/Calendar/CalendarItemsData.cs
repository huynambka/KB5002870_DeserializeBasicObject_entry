using System;

namespace Microsoft.SharePoint.ApplicationPages.Calendar
{
	// Token: 0x02000D73 RID: 3443
	public struct CalendarItemsData
	{
		// Token: 0x17002C9C RID: 11420
		// (get) Token: 0x0600947E RID: 38014 RVA: 0x003FB457 File Offset: 0x003F9657
		// (set) Token: 0x0600947F RID: 38015 RVA: 0x003FB45F File Offset: 0x003F965F
		public object[][] Data { get; set; }

		// Token: 0x17002C9D RID: 11421
		// (get) Token: 0x06009480 RID: 38016 RVA: 0x003FB468 File Offset: 0x003F9668
		// (set) Token: 0x06009481 RID: 38017 RVA: 0x003FB470 File Offset: 0x003F9670
		public string[] Strings { get; set; }
	}
}
