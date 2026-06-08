using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x02001653 RID: 5715
	[ClientCallableType(ServerTypeId = "{19D15BC5-C167-4D4F-A469-A9D7DE4BDCC1}", ValueObject = true, Name = "CustomerKeyVaultInfo", IsBeta = true)]
	[SubsetCallableType]
	public class SPCustomerKeyVaultInfo
	{
		// Token: 0x170046E4 RID: 18148
		// (get) Token: 0x0600E850 RID: 59472 RVA: 0x005B1A02 File Offset: 0x005AFC02
		// (set) Token: 0x0600E851 RID: 59473 RVA: 0x005B1A0A File Offset: 0x005AFC0A
		[ClientCallable]
		public string VaultName { get; set; }

		// Token: 0x170046E5 RID: 18149
		// (get) Token: 0x0600E852 RID: 59474 RVA: 0x005B1A13 File Offset: 0x005AFC13
		// (set) Token: 0x0600E853 RID: 59475 RVA: 0x005B1A1B File Offset: 0x005AFC1B
		[ClientCallable]
		public string KeyName { get; set; }

		// Token: 0x170046E6 RID: 18150
		// (get) Token: 0x0600E854 RID: 59476 RVA: 0x005B1A24 File Offset: 0x005AFC24
		// (set) Token: 0x0600E855 RID: 59477 RVA: 0x005B1A2C File Offset: 0x005AFC2C
		[ClientCallable]
		public Guid KeyVersion { get; set; }
	}
}
