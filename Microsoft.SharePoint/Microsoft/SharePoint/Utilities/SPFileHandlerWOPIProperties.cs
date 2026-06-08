using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x0200216A RID: 8554
	[ClientCallableType(ServerTypeId = "D5F6D0C5-4056-4951-B565-F3E558D37289", Name = "FileHandlerWopiProperties", IsBeta = true)]
	public class SPFileHandlerWOPIProperties
	{
		// Token: 0x1700643B RID: 25659
		// (get) Token: 0x06014E4B RID: 85579 RVA: 0x0080CC10 File Offset: 0x0080AE10
		// (set) Token: 0x06014E4C RID: 85580 RVA: 0x0080CC18 File Offset: 0x0080AE18
		[ClientCallableProperty(SetProperty = false)]
		public string ResourceId { get; set; }

		// Token: 0x1700643C RID: 25660
		// (get) Token: 0x06014E4D RID: 85581 RVA: 0x0080CC21 File Offset: 0x0080AE21
		// (set) Token: 0x06014E4E RID: 85582 RVA: 0x0080CC29 File Offset: 0x0080AE29
		[ClientCallableProperty(SetProperty = false)]
		public string FileId { get; set; }

		// Token: 0x1700643D RID: 25661
		// (get) Token: 0x06014E4F RID: 85583 RVA: 0x0080CC32 File Offset: 0x0080AE32
		// (set) Token: 0x06014E50 RID: 85584 RVA: 0x0080CC3A File Offset: 0x0080AE3A
		[ClientCallableProperty(SetProperty = false)]
		public string FileGetUrl { get; set; }

		// Token: 0x1700643E RID: 25662
		// (get) Token: 0x06014E51 RID: 85585 RVA: 0x0080CC43 File Offset: 0x0080AE43
		// (set) Token: 0x06014E52 RID: 85586 RVA: 0x0080CC4B File Offset: 0x0080AE4B
		[ClientCallableProperty(SetProperty = false)]
		public string FilePutUrl { get; set; }
	}
}
