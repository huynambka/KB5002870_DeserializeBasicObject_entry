using System;
using Microsoft.SharePoint.BusinessData.MetadataModel.Collections;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Static.DataAccess
{
	// Token: 0x0200382A RID: 14378
	internal interface ILobSystemMaterializer : IMetadataObjectMaterializer, ICachedObjectMaterializer, ICachedRelationshipMaterializer, ICachedMaterializer
	{
		// Token: 0x060212B0 RID: 135856
		NamedLobSystemDictionary GetNamedLobSystemDictionary(uint[] lobSystemIds);

		// Token: 0x060212B1 RID: 135857
		NamedLobSystemDictionary GetNamedLobSystemDictionary(string wildcardedLobSystemName);
	}
}
