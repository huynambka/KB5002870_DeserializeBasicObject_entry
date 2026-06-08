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
	// Token: 0x02003655 RID: 13909
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	internal sealed class NamedEntityDictionary : ReadOnlyNamedMetadataObjectDictionary<IEntity>, INamedEntityDictionary, IReadOnlyNamedDictionary<IEntity>, Microsoft.BusinessData.Infrastructure.Collections.IReadOnlyDictionary<string, IEntity>, Microsoft.BusinessData.Infrastructure.Collections.IReadOnlyCollection<KeyValuePair<string, IEntity>>, IEnumerable<KeyValuePair<string, IEntity>>, IEnumerable
	{
		// Token: 0x0602047E RID: 132222 RVA: 0x00B2EF2D File Offset: 0x00B2D12D
		public NamedEntityDictionary()
			: base(5)
		{
		}

		// Token: 0x0602047F RID: 132223 RVA: 0x00B2EF36 File Offset: 0x00B2D136
		public NamedEntityDictionary(int size)
			: base(size)
		{
		}

		// Token: 0x1700A536 RID: 42294
		public override KeyValuePair<string, IEntity> this[int index]
		{
			get
			{
				return base[index];
			}
		}
	}
}
