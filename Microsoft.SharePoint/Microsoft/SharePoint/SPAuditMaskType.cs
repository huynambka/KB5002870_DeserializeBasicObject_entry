using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x02001290 RID: 4752
	[ClientCallableType(Name = "AuditMaskType")]
	public enum SPAuditMaskType
	{
		// Token: 0x04006EE8 RID: 28392
		None,
		// Token: 0x04006EE9 RID: 28393
		CheckOut,
		// Token: 0x04006EEA RID: 28394
		CheckIn,
		// Token: 0x04006EEB RID: 28395
		View = 4,
		// Token: 0x04006EEC RID: 28396
		[ClientCallableMember(Name = "ObjectDelete")]
		Delete = 8,
		// Token: 0x04006EED RID: 28397
		Update = 16,
		// Token: 0x04006EEE RID: 28398
		ProfileChange = 32,
		// Token: 0x04006EEF RID: 28399
		ChildDelete = 64,
		// Token: 0x04006EF0 RID: 28400
		SchemaChange = 128,
		// Token: 0x04006EF1 RID: 28401
		SecurityChange = 256,
		// Token: 0x04006EF2 RID: 28402
		Undelete = 512,
		// Token: 0x04006EF3 RID: 28403
		Workflow = 1024,
		// Token: 0x04006EF4 RID: 28404
		Copy = 2048,
		// Token: 0x04006EF5 RID: 28405
		Move = 4096,
		// Token: 0x04006EF6 RID: 28406
		Search = 8192,
		// Token: 0x04006EF7 RID: 28407
		All = -1
	}
}
