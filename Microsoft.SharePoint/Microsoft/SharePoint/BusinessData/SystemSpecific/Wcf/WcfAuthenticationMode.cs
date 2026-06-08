using System;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.Wcf
{
	// Token: 0x020037AF RID: 14255
	public enum WcfAuthenticationMode
	{
		// Token: 0x0401AC20 RID: 109600
		PassThrough,
		// Token: 0x0401AC21 RID: 109601
		RevertToSelf = 2,
		// Token: 0x0401AC22 RID: 109602
		Credentials,
		// Token: 0x0401AC23 RID: 109603
		WindowsCredentials,
		// Token: 0x0401AC24 RID: 109604
		DigestCredentials
	}
}
