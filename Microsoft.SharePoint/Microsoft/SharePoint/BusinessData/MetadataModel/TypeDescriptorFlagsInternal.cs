using System;

namespace Microsoft.SharePoint.BusinessData.MetadataModel
{
	// Token: 0x02003640 RID: 13888
	[Flags]
	internal enum TypeDescriptorFlagsInternal : short
	{
		// Token: 0x0401A573 RID: 107891
		None = 0,
		// Token: 0x0401A574 RID: 107892
		ChildrenContainRules = 2048,
		// Token: 0x0401A575 RID: 107893
		ContainsReadOnly = 4096,
		// Token: 0x0401A576 RID: 107894
		ContainsFilterDescriptor = 8192,
		// Token: 0x0401A577 RID: 107895
		ContainsIdentifier = 16384
	}
}
