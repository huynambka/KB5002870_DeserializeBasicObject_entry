using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x02001654 RID: 5716
	[ClientCallableType(ServerTypeId = "{CDC51C4D-1C56-41E9-8E38-D75217A70B85}", ValueObject = true, Name = "CustomerKeyInfo", IsBeta = true)]
	[SubsetCallableType]
	public class SPCustomerKeyInfo
	{
		// Token: 0x170046E7 RID: 18151
		// (get) Token: 0x0600E857 RID: 59479 RVA: 0x005B1A3D File Offset: 0x005AFC3D
		// (set) Token: 0x0600E858 RID: 59480 RVA: 0x005B1A45 File Offset: 0x005AFC45
		[ClientCallable]
		public SPCustomerKeyVaultInfo PrimaryKeyVault { get; set; }

		// Token: 0x170046E8 RID: 18152
		// (get) Token: 0x0600E859 RID: 59481 RVA: 0x005B1A4E File Offset: 0x005AFC4E
		// (set) Token: 0x0600E85A RID: 59482 RVA: 0x005B1A56 File Offset: 0x005AFC56
		[ClientCallable]
		public SPCustomerKeyVaultInfo SecondaryKeyVault { get; set; }
	}
}
