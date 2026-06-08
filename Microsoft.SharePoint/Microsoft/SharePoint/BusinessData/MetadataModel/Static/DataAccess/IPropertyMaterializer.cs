using System;
using Microsoft.SharePoint.BusinessData.MetadataModel.Collections;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Static.DataAccess
{
	// Token: 0x0200382F RID: 14383
	internal interface IPropertyMaterializer : ICachedRelationshipMaterializer, ICachedMaterializer
	{
		// Token: 0x060212BE RID: 135870
		NamedPropertyDictionary GetPropertiesForObject(uint metadataObjectId);
	}
}
