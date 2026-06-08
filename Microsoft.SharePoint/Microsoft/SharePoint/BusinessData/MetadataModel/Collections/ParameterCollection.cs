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
	// Token: 0x0200365D RID: 13917
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	internal sealed class ParameterCollection : ReadOnlyCollection<IParameter>, IParameterCollection, Microsoft.BusinessData.Infrastructure.Collections.IReadOnlyCollection<IParameter>, IEnumerable<IParameter>, IEnumerable
	{
		// Token: 0x0602049D RID: 132253 RVA: 0x00B2F1FC File Offset: 0x00B2D3FC
		public ParameterCollection()
			: base(5)
		{
		}

		// Token: 0x0602049E RID: 132254 RVA: 0x00B2F205 File Offset: 0x00B2D405
		public ParameterCollection(int capacity)
			: base(capacity)
		{
		}
	}
}
