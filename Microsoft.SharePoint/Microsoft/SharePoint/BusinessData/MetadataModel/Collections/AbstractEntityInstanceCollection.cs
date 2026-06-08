using System;
using System.Security.Permissions;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.BusinessData.Infrastructure.Collections;
using Microsoft.SharePoint.BusinessData.Runtime;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Collections
{
	// Token: 0x02003646 RID: 13894
	[ClientCallableType(ServerTypeId = "973B9891-3BEF-4117-9E6F-90BDD6746D03", Name = "EntityInstanceCollection", CollectionChildItemType = typeof(AbstractEntityInstance))]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	internal sealed class AbstractEntityInstanceCollection : ReadOnlyCollection<IEntityInstance>
	{
		// Token: 0x0602043C RID: 132156 RVA: 0x00B2E44E File Offset: 0x00B2C64E
		public AbstractEntityInstanceCollection()
			: base(5)
		{
		}

		// Token: 0x0602043D RID: 132157 RVA: 0x00B2E457 File Offset: 0x00B2C657
		public AbstractEntityInstanceCollection(int capacity)
			: base(capacity)
		{
		}
	}
}
