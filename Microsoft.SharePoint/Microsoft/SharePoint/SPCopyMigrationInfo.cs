using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x0200165A RID: 5722
	[SubsetCallableType]
	[ClientCallableType(ServerTypeId = "{6B7EF931-D5BF-4213-BFB1-509278A9CABF}", ValueObject = true, Name = "CopyMigrationInfo")]
	public class SPCopyMigrationInfo
	{
		// Token: 0x170046F1 RID: 18161
		// (get) Token: 0x0600E86F RID: 59503 RVA: 0x005B1B07 File Offset: 0x005AFD07
		// (set) Token: 0x0600E870 RID: 59504 RVA: 0x005B1B0F File Offset: 0x005AFD0F
		[ClientCallable]
		public Uri JobQueueUri { get; set; }

		// Token: 0x170046F2 RID: 18162
		// (get) Token: 0x0600E871 RID: 59505 RVA: 0x005B1B18 File Offset: 0x005AFD18
		// (set) Token: 0x0600E872 RID: 59506 RVA: 0x005B1B20 File Offset: 0x005AFD20
		[ClientCallable]
		public Guid JobId { get; set; }

		// Token: 0x170046F3 RID: 18163
		// (get) Token: 0x0600E873 RID: 59507 RVA: 0x005B1B29 File Offset: 0x005AFD29
		// (set) Token: 0x0600E874 RID: 59508 RVA: 0x005B1B31 File Offset: 0x005AFD31
		[ClientCallable]
		public byte[] EncryptionKey { get; set; }
	}
}
