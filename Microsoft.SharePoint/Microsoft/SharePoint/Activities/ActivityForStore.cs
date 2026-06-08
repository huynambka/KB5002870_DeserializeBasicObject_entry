using System;

namespace Microsoft.SharePoint.Activities
{
	// Token: 0x020001EE RID: 494
	internal abstract class ActivityForStore
	{
		// Token: 0x1700064E RID: 1614
		// (get) Token: 0x06001BCE RID: 7118 RVA: 0x001C3731 File Offset: 0x001C1931
		// (set) Token: 0x06001BCF RID: 7119 RVA: 0x001C3739 File Offset: 0x001C1939
		public Guid? DeliveryId { get; set; }

		// Token: 0x1700064F RID: 1615
		// (get) Token: 0x06001BD0 RID: 7120 RVA: 0x001C3742 File Offset: 0x001C1942
		// (set) Token: 0x06001BD1 RID: 7121 RVA: 0x001C374A File Offset: 0x001C194A
		public string SerializedProperties { get; set; }
	}
}
