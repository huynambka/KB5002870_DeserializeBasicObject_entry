using Microsoft.SharePoint.BusinessData.MetadataModel.Collections;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Static.DataAccess;

internal interface ILobSystemMaterializer : IMetadataObjectMaterializer, ICachedObjectMaterializer, ICachedRelationshipMaterializer, ICachedMaterializer
{
	NamedLobSystemDictionary GetNamedLobSystemDictionary(uint[] lobSystemIds);

	NamedLobSystemDictionary GetNamedLobSystemDictionary(string wildcardedLobSystemName);
}
