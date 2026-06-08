using System;

namespace Microsoft.Office.Server.ApplicationRegistry.MetadataModel.DataAccess;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
internal interface ITypeDescriptorMaterializer : IMetadataObjectMaterializer
{
	uint GetRootTypeDescriptorId(uint parameterId);

	uint[] GetChildTypeDescriptorIds(uint typeDescriptorId);

	TypeDescriptorCollection GetTypeDescriptorCollection(uint[] typeDescriptorIds);

	uint[] GetTypeDescriptorIdsForFilterDescriptor(uint filterDescriptorId);
}
