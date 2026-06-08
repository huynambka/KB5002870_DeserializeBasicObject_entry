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

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Collections;

[ClientCallableType(ServerTypeId = "0BF0D5B7-DF64-4520-A1E1-76BC7517EE24", Name = "EntityIdentifierCollection", CollectionChildItemType = typeof(Identifier))]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
internal sealed class IdentifierCollection : ReadOnlyCollection<IIdentifier>, IIdentifierCollection, IReadOnlyCollection<IIdentifier>, IEnumerable<IIdentifier>, IEnumerable
{
	public IdentifierCollection()
		: base(5)
	{
	}

	public IdentifierCollection(int capacity)
		: base(capacity)
	{
	}
}
