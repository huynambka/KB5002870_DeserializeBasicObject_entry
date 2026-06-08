using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.Infrastructure.Collections;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Collections
{
	// Token: 0x0200364A RID: 13898
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	internal sealed class FilterDescriptorCollection : ReadOnlyCollection<IFilterDescriptor>, IFilterDescriptorCollection, Microsoft.BusinessData.Infrastructure.Collections.IReadOnlyCollection<IFilterDescriptor>, IEnumerable<IFilterDescriptor>, IEnumerable
	{
		// Token: 0x06020452 RID: 132178 RVA: 0x00B2E988 File Offset: 0x00B2CB88
		public FilterDescriptorCollection()
			: base(5)
		{
		}

		// Token: 0x06020453 RID: 132179 RVA: 0x00B2E991 File Offset: 0x00B2CB91
		public FilterDescriptorCollection(int capacity)
			: base(capacity)
		{
		}
	}
}
