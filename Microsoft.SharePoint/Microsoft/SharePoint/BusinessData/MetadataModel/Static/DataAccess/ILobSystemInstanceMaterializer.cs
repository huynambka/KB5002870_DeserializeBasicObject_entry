using System;
using Microsoft.SharePoint.BusinessData.MetadataModel.Collections;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Static.DataAccess
{
	// Token: 0x02003829 RID: 14377
	internal interface ILobSystemInstanceMaterializer : IMetadataObjectMaterializer, ICachedObjectMaterializer, ICachedRelationshipMaterializer, ICachedMaterializer
	{
		// Token: 0x060212AD RID: 135853
		uint[] GetLobSystemInstanceIdsForSystem(uint systemId);

		// Token: 0x060212AE RID: 135854
		NamedLobSystemInstanceDictionary GetNamedLobSystemInstanceDictionary(uint[] lobSystemInstanceIds);

		// Token: 0x060212AF RID: 135855
		LobSystemInstance GetLobSystemInstanceByName(string name, uint[] lobSystemInstanceIds);
	}
}
