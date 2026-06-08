using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.Infrastructure.Collections;
using Microsoft.SharePoint.BusinessData.MetadataModel.ClientOM;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Collections
{
	// Token: 0x0200364B RID: 13899
	[ClientCallableType(ServerTypeId = "0BF0D5B7-DF64-4520-A1E1-76BC7517EE24", Name = "EntityIdentifierCollection", CollectionChildItemType = typeof(Identifier))]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	internal sealed class IdentifierCollection : ReadOnlyCollection<IIdentifier>, IIdentifierCollection, Microsoft.BusinessData.Infrastructure.Collections.IReadOnlyCollection<IIdentifier>, IEnumerable<IIdentifier>, IEnumerable
	{
		// Token: 0x06020454 RID: 132180 RVA: 0x00B2E99A File Offset: 0x00B2CB9A
		public IdentifierCollection()
			: base(5)
		{
		}

		// Token: 0x06020455 RID: 132181 RVA: 0x00B2E9A3 File Offset: 0x00B2CBA3
		public IdentifierCollection(int capacity)
			: base(capacity)
		{
		}
	}
}
