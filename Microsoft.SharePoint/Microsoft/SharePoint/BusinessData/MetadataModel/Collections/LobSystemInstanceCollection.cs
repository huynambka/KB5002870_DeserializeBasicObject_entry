using System;
using System.Security.Permissions;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Infrastructure.Collections;
using Microsoft.SharePoint.BusinessData.MetadataModel.ClientOM;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Collections
{
	// Token: 0x0200364C RID: 13900
	[ClientCallableType(ServerTypeId = "3688D19C-D248-48CD-A46E-5F6719073953", CollectionChildItemType = typeof(Microsoft.SharePoint.BusinessData.MetadataModel.ClientOM.LobSystemInstance))]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	internal sealed class LobSystemInstanceCollection : ReadOnlyCollection<ILobSystemInstance>
	{
		// Token: 0x06020456 RID: 132182 RVA: 0x00B2E9AC File Offset: 0x00B2CBAC
		public LobSystemInstanceCollection()
			: base(5)
		{
		}

		// Token: 0x06020457 RID: 132183 RVA: 0x00B2E9B5 File Offset: 0x00B2CBB5
		public LobSystemInstanceCollection(int capacity)
			: base(capacity)
		{
		}
	}
}
