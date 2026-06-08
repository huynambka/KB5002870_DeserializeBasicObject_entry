using System;

namespace Microsoft.Office.Server.ApplicationRegistry.MetadataModel.DataAccess;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
internal interface IPropertyMaterializer
{
	uint CacheInvalidationStamp { get; }

	void InvalidateCachedRelationships();

	NamedPropertyDictionary GetPropertiesForObject(uint metadataObjectId);
}
