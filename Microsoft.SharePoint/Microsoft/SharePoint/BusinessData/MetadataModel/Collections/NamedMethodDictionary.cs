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
	// Token: 0x02003658 RID: 13912
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	internal sealed class NamedMethodDictionary : ReadOnlyNamedMetadataObjectDictionary<IMethod>, INamedMethodDictionary, IReadOnlyNamedDictionary<IMethod>, Microsoft.BusinessData.Infrastructure.Collections.IReadOnlyDictionary<string, IMethod>, Microsoft.BusinessData.Infrastructure.Collections.IReadOnlyCollection<KeyValuePair<string, IMethod>>, IEnumerable<KeyValuePair<string, IMethod>>, IEnumerable
	{
		// Token: 0x06020487 RID: 132231 RVA: 0x00B2EF7E File Offset: 0x00B2D17E
		public NamedMethodDictionary()
			: base(5)
		{
		}

		// Token: 0x06020488 RID: 132232 RVA: 0x00B2EF87 File Offset: 0x00B2D187
		public NamedMethodDictionary(int size)
			: base(size)
		{
		}

		// Token: 0x1700A539 RID: 42297
		public override KeyValuePair<string, IMethod> this[int index]
		{
			get
			{
				return base[index];
			}
		}
	}
}
