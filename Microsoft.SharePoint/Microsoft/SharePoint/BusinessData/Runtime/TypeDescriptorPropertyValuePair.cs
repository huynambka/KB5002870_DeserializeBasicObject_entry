using System;
using Microsoft.BusinessData.MetadataModel;

namespace Microsoft.SharePoint.BusinessData.Runtime
{
	// Token: 0x02003729 RID: 14121
	internal struct TypeDescriptorPropertyValuePair
	{
		// Token: 0x1700A663 RID: 42595
		// (get) Token: 0x06020AA7 RID: 133799 RVA: 0x00B5837C File Offset: 0x00B5657C
		// (set) Token: 0x06020AA8 RID: 133800 RVA: 0x00B58384 File Offset: 0x00B56584
		internal ITypeDescriptor TypeDescriptor { get; set; }

		// Token: 0x1700A664 RID: 42596
		// (get) Token: 0x06020AA9 RID: 133801 RVA: 0x00B5838D File Offset: 0x00B5658D
		// (set) Token: 0x06020AAA RID: 133802 RVA: 0x00B58395 File Offset: 0x00B56595
		internal object PropertyValue { get; set; }
	}
}
