using System;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002325 RID: 8997
	[Flags]
	public enum AuthenticationRestrictions
	{
		// Token: 0x0400E249 RID: 57929
		AllUsers = 65535,
		// Token: 0x0400E24A RID: 57930
		AuthenticatedUsersOnly = 1,
		// Token: 0x0400E24B RID: 57931
		AnonymousUsersOnly = 2
	}
}
