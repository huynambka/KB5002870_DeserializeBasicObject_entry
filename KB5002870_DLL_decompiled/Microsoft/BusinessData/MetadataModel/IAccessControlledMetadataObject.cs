using Microsoft.BusinessData.Infrastructure;

namespace Microsoft.BusinessData.MetadataModel;

public interface IAccessControlledMetadataObject : IMetadataObject, IMetadataStruct
{
	IAccessControlList GetAccessControlList();
}
