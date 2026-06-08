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
	// Token: 0x02003651 RID: 13905
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	internal sealed class NamedActionParameterDictionary : ReadOnlyNamedMetadataObjectDictionary<IActionParameter>, INamedActionParameterDictionary, IReadOnlyNamedDictionary<IActionParameter>, Microsoft.BusinessData.Infrastructure.Collections.IReadOnlyDictionary<string, IActionParameter>, Microsoft.BusinessData.Infrastructure.Collections.IReadOnlyCollection<KeyValuePair<string, IActionParameter>>, IEnumerable<KeyValuePair<string, IActionParameter>>, IEnumerable
	{
		// Token: 0x06020472 RID: 132210 RVA: 0x00B2EEC1 File Offset: 0x00B2D0C1
		public NamedActionParameterDictionary()
			: base(5)
		{
		}

		// Token: 0x06020473 RID: 132211 RVA: 0x00B2EECA File Offset: 0x00B2D0CA
		public NamedActionParameterDictionary(int size)
			: base(size)
		{
		}

		// Token: 0x1700A532 RID: 42290
		public override KeyValuePair<string, IActionParameter> this[int index]
		{
			get
			{
				return base[index];
			}
		}
	}
}
