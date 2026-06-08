using System;

namespace Microsoft.SharePoint.Administration.Claims
{
	// Token: 0x02001BA3 RID: 7075
	internal enum TokenAccessRights
	{
		// Token: 0x0400B8E5 RID: 47333
		AssignPrimary = 1,
		// Token: 0x0400B8E6 RID: 47334
		Duplicate,
		// Token: 0x0400B8E7 RID: 47335
		Impersonate = 4,
		// Token: 0x0400B8E8 RID: 47336
		Query = 8,
		// Token: 0x0400B8E9 RID: 47337
		QuerySource = 16,
		// Token: 0x0400B8EA RID: 47338
		AdjustPrivileges = 32,
		// Token: 0x0400B8EB RID: 47339
		AdjustGroups = 64,
		// Token: 0x0400B8EC RID: 47340
		AdjustDefault = 128,
		// Token: 0x0400B8ED RID: 47341
		AdjustSessionId = 256,
		// Token: 0x0400B8EE RID: 47342
		Read = 131080,
		// Token: 0x0400B8EF RID: 47343
		Write = 131296,
		// Token: 0x0400B8F0 RID: 47344
		Execute = 131072,
		// Token: 0x0400B8F1 RID: 47345
		All = 983295,
		// Token: 0x0400B8F2 RID: 47346
		AllPlusSessionId = 983551,
		// Token: 0x0400B8F3 RID: 47347
		MaximumAllowed = 33554432,
		// Token: 0x0400B8F4 RID: 47348
		AccessSystemSecurity = 16777216
	}
}
