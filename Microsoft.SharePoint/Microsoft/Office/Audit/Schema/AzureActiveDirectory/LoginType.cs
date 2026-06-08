using System;

namespace Microsoft.Office.Audit.Schema.AzureActiveDirectory
{
	// Token: 0x020002DA RID: 730
	public enum LoginType
	{
		// Token: 0x0400182F RID: 6191
		Other = -1,
		// Token: 0x04001830 RID: 6192
		InitialAuth = 1,
		// Token: 0x04001831 RID: 6193
		CookieCopy,
		// Token: 0x04001832 RID: 6194
		SilentReAuth
	}
}
