using System;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.MetadataModel.Collections;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Static.DataAccess
{
	// Token: 0x02003821 RID: 14369
	internal interface IEntityMaterializer : IMetadataObjectMaterializer, ICachedObjectMaterializer, ICachedRelationshipMaterializer, ICachedMaterializer
	{
		// Token: 0x06021277 RID: 135799
		uint[] GetEntityIdsForSystem(uint lobSystemId);

		// Token: 0x06021278 RID: 135800
		uint[] GetSourceEntityIdsForAssociation(uint associationId);

		// Token: 0x06021279 RID: 135801
		uint GetDestinationEntityIdForAssociation(uint associationId);

		// Token: 0x0602127A RID: 135802
		NamespacedEntityDictionaryDictionary GetNamedEntityDictionary(uint[] entityIds);

		// Token: 0x0602127B RID: 135803
		NamespacedEntityDictionaryDictionary GetNamespacedEntityDictionaryDictionary(string wildcardedNamespace, string wildcardedName);

		// Token: 0x0602127C RID: 135804
		Entity GetEntityByNameAndNamespace(string @namespace, string name);

		// Token: 0x0602127D RID: 135805
		IEntityReference GetDestinationReferenceForAssociation(uint associationId);

		// Token: 0x0602127E RID: 135806
		IEntityReferenceCollection GetSourceReferencesForAssociation(uint associationId);
	}
}
