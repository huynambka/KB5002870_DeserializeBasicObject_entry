using System;
using Microsoft.SharePoint.BusinessData.MetadataModel.Collections;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Static.DataAccess
{
	// Token: 0x0200381C RID: 14364
	internal interface IDataClassMaterializer : IMetadataObjectMaterializer, ICachedObjectMaterializer, ICachedRelationshipMaterializer, ICachedMaterializer
	{
		// Token: 0x06021263 RID: 135779
		uint[] GetDataClassIdsForSystem(uint systemId);

		// Token: 0x06021264 RID: 135780
		NamespacedDataClassDictionaryDictionary GetNamedDataClassDictionary(uint[] dataClassIds);
	}
}
