using System;
using System.Collections;

namespace Microsoft.Office.Server.ApplicationRegistry.MetadataModel.DataAccess;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
internal interface IDefaultValueMaterializer
{
	uint CacheInvalidationStamp { get; }

	void InvalidateCachedRelationships();

	IDictionary GetDefaultValuesForTypeDescriptor(uint typeDescriptorId);
}
