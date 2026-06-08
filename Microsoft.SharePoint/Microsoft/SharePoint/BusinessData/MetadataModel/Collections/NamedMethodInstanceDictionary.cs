using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Collections
{
	// Token: 0x02003659 RID: 13913
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	internal sealed class NamedMethodInstanceDictionary : ReadOnlyNamedMetadataObjectDictionary<IMethodInstance>, INamedMethodInstanceDictionary, IReadOnlyNamedDictionary<IMethodInstance>, Microsoft.BusinessData.Infrastructure.Collections.IReadOnlyDictionary<string, IMethodInstance>, Microsoft.BusinessData.Infrastructure.Collections.IReadOnlyCollection<KeyValuePair<string, IMethodInstance>>, IEnumerable<KeyValuePair<string, IMethodInstance>>, IEnumerable
	{
		// Token: 0x0602048A RID: 132234 RVA: 0x00B2EF99 File Offset: 0x00B2D199
		public NamedMethodInstanceDictionary()
			: base(5)
		{
		}

		// Token: 0x0602048B RID: 132235 RVA: 0x00B2EFA2 File Offset: 0x00B2D1A2
		public NamedMethodInstanceDictionary(int size)
			: base(size)
		{
		}

		// Token: 0x1700A53A RID: 42298
		public override KeyValuePair<string, IMethodInstance> this[int index]
		{
			get
			{
				return base[index];
			}
		}
	}
}
