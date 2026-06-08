using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Packaging
{
	// Token: 0x02001D86 RID: 7558
	[ClientCallableType(ServerTypeId = "A6A203A3-6F7D-4430-B8EB-830D1FDE4AE8", Name = "AppIconInfo")]
	public sealed class SPAppIcon
	{
		// Token: 0x17005A79 RID: 23161
		// (get) Token: 0x06012A8B RID: 76427 RVA: 0x007256E9 File Offset: 0x007238E9
		// (set) Token: 0x06012A8C RID: 76428 RVA: 0x007256F1 File Offset: 0x007238F1
		[ClientCallableProperty(SetProperty = false)]
		public byte[] Content { get; set; }

		// Token: 0x17005A7A RID: 23162
		// (get) Token: 0x06012A8D RID: 76429 RVA: 0x007256FA File Offset: 0x007238FA
		// (set) Token: 0x06012A8E RID: 76430 RVA: 0x00725702 File Offset: 0x00723902
		[ClientCallableProperty(SetProperty = false)]
		public string MimeType { get; set; }
	}
}
