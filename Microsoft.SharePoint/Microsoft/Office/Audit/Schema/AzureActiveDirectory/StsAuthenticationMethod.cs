using System;

namespace Microsoft.Office.Audit.Schema.AzureActiveDirectory
{
	// Token: 0x020002DE RID: 734
	[Flags]
	public enum StsAuthenticationMethod
	{
		// Token: 0x0400185C RID: 6236
		None = 0,
		// Token: 0x0400185D RID: 6237
		Password = 1,
		// Token: 0x0400185E RID: 6238
		X509 = 2,
		// Token: 0x0400185F RID: 6239
		WindowsIntegrated = 4,
		// Token: 0x04001860 RID: 6240
		MultiFactor = 8,
		// Token: 0x04001861 RID: 6241
		WindowsIntegratedOrMultiFactor = 16,
		// Token: 0x04001862 RID: 6242
		Unspecified = 32,
		// Token: 0x04001863 RID: 6243
		ProtectedTransport = 64,
		// Token: 0x04001864 RID: 6244
		NgcMfa = 128
	}
}
