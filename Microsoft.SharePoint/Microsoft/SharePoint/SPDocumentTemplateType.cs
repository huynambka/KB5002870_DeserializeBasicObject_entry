using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x020014D2 RID: 5330
	[ClientCallableType(Name = "DocumentTemplateType")]
	[SubsetCallableType]
	internal enum SPDocumentTemplateType
	{
		// Token: 0x0400884F RID: 34895
		Invalid,
		// Token: 0x04008850 RID: 34896
		Word,
		// Token: 0x04008851 RID: 34897
		Excel,
		// Token: 0x04008852 RID: 34898
		PowerPoint,
		// Token: 0x04008853 RID: 34899
		OneNote,
		// Token: 0x04008854 RID: 34900
		ExcelForm,
		// Token: 0x04008855 RID: 34901
		Visio = 8,
		// Token: 0x04008856 RID: 34902
		Max
	}
}
