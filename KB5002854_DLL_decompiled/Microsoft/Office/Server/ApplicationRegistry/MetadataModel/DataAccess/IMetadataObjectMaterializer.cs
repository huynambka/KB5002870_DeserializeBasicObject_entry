using System;

namespace Microsoft.Office.Server.ApplicationRegistry.MetadataModel.DataAccess;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
internal interface IMetadataObjectMaterializer
{
	uint CacheInvalidationStamp { get; }

	void InvalidateCache();

	void InvalidateCachedRelationships();

	void InvalidateCachedObjects();

	MetadataObject GetById(uint id);
}
