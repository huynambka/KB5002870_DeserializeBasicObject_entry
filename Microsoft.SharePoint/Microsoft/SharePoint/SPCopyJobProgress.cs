using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x0200165D RID: 5725
	[SubsetCallableType]
	[ClientCallableType(ServerTypeId = "{BC64B0DB-1450-44BE-9ADD-F15B09E8CFCA}", ValueObject = true, Name = "CopyJobProgress")]
	public class SPCopyJobProgress
	{
		// Token: 0x170046FC RID: 18172
		// (get) Token: 0x0600E889 RID: 59529 RVA: 0x005B1BF7 File Offset: 0x005AFDF7
		// (set) Token: 0x0600E88A RID: 59530 RVA: 0x005B1BFF File Offset: 0x005AFDFF
		[ClientCallable]
		public SPSite.SPMigrationJobState JobState { get; set; }

		// Token: 0x170046FD RID: 18173
		// (get) Token: 0x0600E88B RID: 59531 RVA: 0x005B1C08 File Offset: 0x005AFE08
		// (set) Token: 0x0600E88C RID: 59532 RVA: 0x005B1C10 File Offset: 0x005AFE10
		[ClientCallable]
		public List<string> Logs { get; set; }
	}
}
