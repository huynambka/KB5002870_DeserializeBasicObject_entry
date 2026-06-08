using System;
using Microsoft.SharePoint.BusinessData.MetadataModel.Collections;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Static.DataAccess
{
	// Token: 0x02003812 RID: 14354
	internal interface IActionParameterMaterializer : IMetadataObjectMaterializer, ICachedObjectMaterializer, ICachedRelationshipMaterializer, ICachedMaterializer
	{
		// Token: 0x0602122E RID: 135726
		uint[] GetActionParameterIdsForAction(uint actionId);

		// Token: 0x0602122F RID: 135727
		NamedActionParameterDictionary GetNamedActionParameterDictionary(uint[] actionParameterIds);
	}
}
