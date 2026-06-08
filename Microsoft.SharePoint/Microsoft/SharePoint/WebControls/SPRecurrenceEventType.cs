using System;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002328 RID: 9000
	internal enum SPRecurrenceEventType
	{
		// Token: 0x0400E254 RID: 57940
		Event_None = -1,
		// Token: 0x0400E255 RID: 57941
		Event_Single,
		// Token: 0x0400E256 RID: 57942
		Event_Recurring,
		// Token: 0x0400E257 RID: 57943
		Event_Excp_Modify,
		// Token: 0x0400E258 RID: 57944
		Event_Excp_Delete,
		// Token: 0x0400E259 RID: 57945
		Event_STSExcp_Modify,
		// Token: 0x0400E25A RID: 57946
		Event_STS_Occurrence
	}
}
