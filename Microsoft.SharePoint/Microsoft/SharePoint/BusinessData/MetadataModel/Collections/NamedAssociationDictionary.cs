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
	// Token: 0x02003652 RID: 13906
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	internal sealed class NamedAssociationDictionary : ReadOnlyNamedMetadataObjectDictionary<IAssociation>, INamedAssociationDictionary, IReadOnlyNamedDictionary<IAssociation>, Microsoft.BusinessData.Infrastructure.Collections.IReadOnlyDictionary<string, IAssociation>, Microsoft.BusinessData.Infrastructure.Collections.IReadOnlyCollection<KeyValuePair<string, IAssociation>>, IEnumerable<KeyValuePair<string, IAssociation>>, IEnumerable
	{
		// Token: 0x06020475 RID: 132213 RVA: 0x00B2EEDC File Offset: 0x00B2D0DC
		public NamedAssociationDictionary()
			: base(5)
		{
		}

		// Token: 0x06020476 RID: 132214 RVA: 0x00B2EEE5 File Offset: 0x00B2D0E5
		public NamedAssociationDictionary(int size)
			: base(size)
		{
		}

		// Token: 0x1700A533 RID: 42291
		public override KeyValuePair<string, IAssociation> this[int index]
		{
			get
			{
				return base[index];
			}
		}
	}
}
