using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x02001655 RID: 5717
	[ClientCallableType(ServerTypeId = "{EE8F1D43-6049-424C-BCED-6145B6415C2B}", ValueObject = true, Name = "CustomerKeyStatusInfo", IsBeta = true)]
	[SubsetCallableType]
	public class SPCustomerKeyStatusInfo
	{
		// Token: 0x170046E9 RID: 18153
		// (get) Token: 0x0600E85C RID: 59484 RVA: 0x005B1A67 File Offset: 0x005AFC67
		// (set) Token: 0x0600E85D RID: 59485 RVA: 0x005B1A6F File Offset: 0x005AFC6F
		[ClientCallable]
		public Uri PrimaryKeyVaultUri { get; set; }

		// Token: 0x170046EA RID: 18154
		// (get) Token: 0x0600E85E RID: 59486 RVA: 0x005B1A78 File Offset: 0x005AFC78
		// (set) Token: 0x0600E85F RID: 59487 RVA: 0x005B1A80 File Offset: 0x005AFC80
		[ClientCallable]
		public Uri SecondaryKeyVaultUri { get; set; }

		// Token: 0x170046EB RID: 18155
		// (get) Token: 0x0600E860 RID: 59488 RVA: 0x005B1A89 File Offset: 0x005AFC89
		// (set) Token: 0x0600E861 RID: 59489 RVA: 0x005B1A91 File Offset: 0x005AFC91
		[ClientCallable]
		public SPCustomerKeyStatus Status { get; set; }

		// Token: 0x170046EC RID: 18156
		// (get) Token: 0x0600E862 RID: 59490 RVA: 0x005B1A9A File Offset: 0x005AFC9A
		// (set) Token: 0x0600E863 RID: 59491 RVA: 0x005B1AA2 File Offset: 0x005AFCA2
		[ClientCallable]
		public bool RecoveryEnabled { get; set; }
	}
}
