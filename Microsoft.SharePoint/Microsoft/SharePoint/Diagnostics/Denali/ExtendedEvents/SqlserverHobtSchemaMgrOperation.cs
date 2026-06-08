using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020027B9 RID: 10169
	internal enum SqlserverHobtSchemaMgrOperation
	{
		// Token: 0x0400FAD6 RID: 64214
		ADD,
		// Token: 0x0400FAD7 RID: 64215
		ALTER = 2,
		// Token: 0x0400FAD8 RID: 64216
		DROP = 1,
		// Token: 0x0400FAD9 RID: 64217
		LAST = 7,
		// Token: 0x0400FADA RID: 64218
		MARKFORREFRESH = 5,
		// Token: 0x0400FADB RID: 64219
		RECOVERY,
		// Token: 0x0400FADC RID: 64220
		SHARE = 3,
		// Token: 0x0400FADD RID: 64221
		UNSHARE
	}
}
