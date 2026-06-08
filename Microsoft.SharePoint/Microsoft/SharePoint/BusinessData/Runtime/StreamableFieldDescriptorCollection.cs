using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.BusinessData.Infrastructure.Collections;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Runtime
{
	// Token: 0x02003724 RID: 14116
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal class StreamableFieldDescriptorCollection : ReadOnlyCollection<IStreamableFieldDescriptor>, IStreamableFieldDescriptorCollection, Microsoft.BusinessData.Infrastructure.Collections.IReadOnlyCollection<IStreamableFieldDescriptor>, IEnumerable<IStreamableFieldDescriptor>, IEnumerable
	{
		// Token: 0x06020A91 RID: 133777 RVA: 0x00B57D31 File Offset: 0x00B55F31
		public StreamableFieldDescriptorCollection()
		{
		}

		// Token: 0x06020A92 RID: 133778 RVA: 0x00B57D39 File Offset: 0x00B55F39
		public StreamableFieldDescriptorCollection(int size)
			: base(size)
		{
		}
	}
}
