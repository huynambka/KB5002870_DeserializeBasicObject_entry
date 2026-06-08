using System;
using System.Collections;
using System.Collections.Generic;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.BusinessData.Infrastructure.Collections;

namespace Microsoft.SharePoint.BusinessData.Runtime
{
	// Token: 0x02003708 RID: 14088
	internal class FilterCollection : ReadOnlyCollection<IFilter>, IFilterCollection, Microsoft.BusinessData.Infrastructure.Collections.IReadOnlyCollection<IFilter>, IEnumerable<IFilter>, IEnumerable
	{
		// Token: 0x0602099A RID: 133530 RVA: 0x00B525F3 File Offset: 0x00B507F3
		internal FilterCollection()
			: base(5)
		{
		}

		// Token: 0x0602099B RID: 133531 RVA: 0x00B525FC File Offset: 0x00B507FC
		internal FilterCollection(int capacity)
			: base(capacity)
		{
		}
	}
}
