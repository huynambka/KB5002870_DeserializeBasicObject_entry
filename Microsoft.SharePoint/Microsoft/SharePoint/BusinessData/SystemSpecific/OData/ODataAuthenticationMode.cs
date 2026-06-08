using System;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.OData
{
	// Token: 0x02003770 RID: 14192
	public enum ODataAuthenticationMode
	{
		// Token: 0x0401AB38 RID: 109368
		PassThrough,
		// Token: 0x0401AB39 RID: 109369
		RevertToSelf,
		// Token: 0x0401AB3A RID: 109370
		Credentials,
		// Token: 0x0401AB3B RID: 109371
		WindowsCredentials,
		// Token: 0x0401AB3C RID: 109372
		DigestCredentials,
		// Token: 0x0401AB3D RID: 109373
		ClientCertificate,
		// Token: 0x0401AB3E RID: 109374
		Anonymous
	}
}
