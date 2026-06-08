using System;
using System.IO;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x0200129D RID: 4765
	[ClientCallableType(Name = "AttachmentCreationInformation", ServerTypeId = "edf6309c-8142-4133-921e-4d6aec35550d", ValueObject = true)]
	internal class SPAttachmentCreationInformation
	{
		// Token: 0x1700387E RID: 14462
		// (get) Token: 0x0600BCD1 RID: 48337 RVA: 0x004C8785 File Offset: 0x004C6985
		// (set) Token: 0x0600BCD2 RID: 48338 RVA: 0x004C878D File Offset: 0x004C698D
		[ClientCallable]
		public string FileName { get; set; }

		// Token: 0x1700387F RID: 14463
		// (get) Token: 0x0600BCD3 RID: 48339 RVA: 0x004C8796 File Offset: 0x004C6996
		// (set) Token: 0x0600BCD4 RID: 48340 RVA: 0x004C879E File Offset: 0x004C699E
		[ClientCallable]
		public Stream ContentStream { get; set; }
	}
}
