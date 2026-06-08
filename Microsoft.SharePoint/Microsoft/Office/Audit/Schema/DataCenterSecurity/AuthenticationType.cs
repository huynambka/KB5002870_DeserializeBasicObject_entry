using System;

namespace Microsoft.Office.Audit.Schema.DataCenterSecurity
{
	// Token: 0x020002F3 RID: 755
	public enum AuthenticationType
	{
		// Token: 0x040018C3 RID: 6339
		Other = -1,
		// Token: 0x040018C4 RID: 6340
		LiveIdBasic,
		// Token: 0x040018C5 RID: 6341
		Negotiate,
		// Token: 0x040018C6 RID: 6342
		Certificate,
		// Token: 0x040018C7 RID: 6343
		OAuth,
		// Token: 0x040018C8 RID: 6344
		Kerberos,
		// Token: 0x040018C9 RID: 6345
		RemotePowerShellDelegated,
		// Token: 0x040018CA RID: 6346
		Bearer
	}
}
