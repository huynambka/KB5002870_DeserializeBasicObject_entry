using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x02001658 RID: 5720
	[ClientCallableType(ServerTypeId = "{F562770D-C45C-4080-9B5D-CDDEC7D1FC15}", ValueObject = true, Name = "ProvisionedMigrationContainersInfo")]
	[SubsetCallableType]
	public class SPProvisionedMigrationContainersInfo
	{
		// Token: 0x170046ED RID: 18157
		// (get) Token: 0x0600E865 RID: 59493 RVA: 0x005B1AB3 File Offset: 0x005AFCB3
		// (set) Token: 0x0600E866 RID: 59494 RVA: 0x005B1ABB File Offset: 0x005AFCBB
		[ClientCallable]
		public Uri DataContainerUri { get; set; }

		// Token: 0x170046EE RID: 18158
		// (get) Token: 0x0600E867 RID: 59495 RVA: 0x005B1AC4 File Offset: 0x005AFCC4
		// (set) Token: 0x0600E868 RID: 59496 RVA: 0x005B1ACC File Offset: 0x005AFCCC
		[ClientCallable]
		public Uri MetadataContainerUri { get; set; }

		// Token: 0x170046EF RID: 18159
		// (get) Token: 0x0600E869 RID: 59497 RVA: 0x005B1AD5 File Offset: 0x005AFCD5
		// (set) Token: 0x0600E86A RID: 59498 RVA: 0x005B1ADD File Offset: 0x005AFCDD
		[ClientCallable]
		public byte[] EncryptionKey { get; set; }
	}
}
