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
	// Token: 0x02003650 RID: 13904
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	internal sealed class NamedActionDictionary : ReadOnlyNamedMetadataObjectDictionary<IAction>, INamedActionDictionary, IReadOnlyNamedDictionary<IAction>, Microsoft.BusinessData.Infrastructure.Collections.IReadOnlyDictionary<string, IAction>, Microsoft.BusinessData.Infrastructure.Collections.IReadOnlyCollection<KeyValuePair<string, IAction>>, IEnumerable<KeyValuePair<string, IAction>>, IEnumerable
	{
		// Token: 0x0602046F RID: 132207 RVA: 0x00B2EEA6 File Offset: 0x00B2D0A6
		public NamedActionDictionary()
			: base(5)
		{
		}

		// Token: 0x06020470 RID: 132208 RVA: 0x00B2EEAF File Offset: 0x00B2D0AF
		public NamedActionDictionary(int size)
			: base(size)
		{
		}

		// Token: 0x1700A531 RID: 42289
		public override KeyValuePair<string, IAction> this[int index]
		{
			get
			{
				return base[index];
			}
		}
	}
}
