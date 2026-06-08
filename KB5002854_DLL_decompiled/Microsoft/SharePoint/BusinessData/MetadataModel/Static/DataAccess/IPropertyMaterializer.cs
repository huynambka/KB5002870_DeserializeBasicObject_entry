using Microsoft.SharePoint.BusinessData.MetadataModel.Collections;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Static.DataAccess;

internal interface IPropertyMaterializer : ICachedRelationshipMaterializer, ICachedMaterializer
{
	NamedPropertyDictionary GetPropertiesForObject(uint metadataObjectId);
}
