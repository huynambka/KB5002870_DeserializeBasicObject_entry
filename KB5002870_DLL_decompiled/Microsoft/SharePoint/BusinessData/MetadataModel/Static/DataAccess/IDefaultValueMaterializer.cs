using System.Collections;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Static.DataAccess;

internal interface IDefaultValueMaterializer
{
	uint CacheInvalidationStamp { get; }

	void InvalidateCachedRelationships();

	IDictionary GetDefaultValuesForTypeDescriptor(uint typeDescriptorId);
}
