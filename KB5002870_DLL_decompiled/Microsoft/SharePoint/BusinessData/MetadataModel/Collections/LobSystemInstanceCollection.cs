using System.Security.Permissions;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Infrastructure.Collections;
using Microsoft.SharePoint.BusinessData.MetadataModel.ClientOM;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Collections;

[ClientCallableType(ServerTypeId = "3688D19C-D248-48CD-A46E-5F6719073953", CollectionChildItemType = typeof(LobSystemInstance))]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
internal sealed class LobSystemInstanceCollection : ReadOnlyCollection<ILobSystemInstance>
{
	public LobSystemInstanceCollection()
		: base(5)
	{
	}

	public LobSystemInstanceCollection(int capacity)
		: base(capacity)
	{
	}
}
