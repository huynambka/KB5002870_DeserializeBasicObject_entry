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
	// Token: 0x02003653 RID: 13907
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	internal sealed class NamedAssociationGroupDictionary : ReadOnlyNamedMetadataObjectDictionary<IAssociationGroup>, INamedAssociationGroupDictionary, IReadOnlyNamedDictionary<IAssociationGroup>, Microsoft.BusinessData.Infrastructure.Collections.IReadOnlyDictionary<string, IAssociationGroup>, Microsoft.BusinessData.Infrastructure.Collections.IReadOnlyCollection<KeyValuePair<string, IAssociationGroup>>, IEnumerable<KeyValuePair<string, IAssociationGroup>>, IEnumerable
	{
		// Token: 0x06020478 RID: 132216 RVA: 0x00B2EEF7 File Offset: 0x00B2D0F7
		public NamedAssociationGroupDictionary()
			: base(5)
		{
		}

		// Token: 0x06020479 RID: 132217 RVA: 0x00B2EF00 File Offset: 0x00B2D100
		public NamedAssociationGroupDictionary(int size)
			: base(size)
		{
		}

		// Token: 0x1700A534 RID: 42292
		public override KeyValuePair<string, IAssociationGroup> this[int index]
		{
			get
			{
				return base[index];
			}
		}
	}
}
