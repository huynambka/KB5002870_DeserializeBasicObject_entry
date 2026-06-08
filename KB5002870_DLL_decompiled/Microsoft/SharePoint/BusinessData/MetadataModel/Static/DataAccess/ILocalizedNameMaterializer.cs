using Microsoft.BusinessData.MetadataModel.Collections;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Static.DataAccess;

internal interface ILocalizedNameMaterializer
{
	ILocalizedNameDictionary GetLocalizedNamesForObject(uint metadataObjectId);
}
