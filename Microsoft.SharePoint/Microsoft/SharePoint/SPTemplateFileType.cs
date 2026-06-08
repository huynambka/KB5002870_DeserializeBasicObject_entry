using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x02001477 RID: 5239
	[ClientCallableType(Name = "TemplateFileType", ServerTypeId = "{a27c3f63-3162-44dd-915f-fcaf888e8a8b}")]
	[SubsetCallableType]
	public enum SPTemplateFileType
	{
		// Token: 0x0400864C RID: 34380
		Invalid = -1,
		// Token: 0x0400864D RID: 34381
		StandardPage,
		// Token: 0x0400864E RID: 34382
		WikiPage,
		// Token: 0x0400864F RID: 34383
		FormPage,
		// Token: 0x04008650 RID: 34384
		ClientSidePage
	}
}
