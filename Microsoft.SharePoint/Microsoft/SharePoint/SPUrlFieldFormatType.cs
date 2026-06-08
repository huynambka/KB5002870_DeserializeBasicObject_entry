using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x020013FC RID: 5116
	[ClientCallableType(Name = "UrlFieldFormatType", ServerTypeId = "{7A5CDEE8-6380-4dbd-93F6-1E2E625EC05B}")]
	[SubsetCallableType]
	public enum SPUrlFieldFormatType
	{
		// Token: 0x0400839D RID: 33693
		Hyperlink,
		// Token: 0x0400839E RID: 33694
		Image
	}
}
