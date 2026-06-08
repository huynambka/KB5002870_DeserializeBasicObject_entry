using System.Security.Permissions;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.BusinessData.Infrastructure.Collections;
using Microsoft.SharePoint.BusinessData.Runtime;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Collections;

[ClientCallableType(ServerTypeId = "973B9891-3BEF-4117-9E6F-90BDD6746D03", Name = "EntityInstanceCollection", CollectionChildItemType = typeof(AbstractEntityInstance))]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
internal sealed class AbstractEntityInstanceCollection : ReadOnlyCollection<IEntityInstance>
{
	public AbstractEntityInstanceCollection()
		: base(5)
	{
	}

	public AbstractEntityInstanceCollection(int capacity)
		: base(capacity)
	{
	}
}
