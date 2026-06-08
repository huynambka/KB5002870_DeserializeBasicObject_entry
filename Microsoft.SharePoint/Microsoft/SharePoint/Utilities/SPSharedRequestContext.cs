using System;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002163 RID: 8547
	internal class SPSharedRequestContext
	{
		// Token: 0x0400D9AB RID: 55723
		public string TidClaim;

		// Token: 0x0400D9AC RID: 55724
		public string PermClaim;

		// Token: 0x0400D9AD RID: 55725
		public string AppCtxClaim;

		// Token: 0x0400D9AE RID: 55726
		public string ClientAppTokenVersionClaim;

		// Token: 0x0400D9AF RID: 55727
		public string ClientAppDisplayNameClaim;

		// Token: 0x0400D9B0 RID: 55728
		public string AppDisplayNameClaim;

		// Token: 0x0400D9B1 RID: 55729
		public string AssertingAppId;

		// Token: 0x0400D9B2 RID: 55730
		public bool IsPreAuthWopiRequest;

		// Token: 0x0400D9B3 RID: 55731
		public bool IsAppPlusUserWopiRequest;

		// Token: 0x0400D9B4 RID: 55732
		public bool IsAppOnlyWopiRequest;

		// Token: 0x0400D9B5 RID: 55733
		public bool IsProofTokenScenario;
	}
}
