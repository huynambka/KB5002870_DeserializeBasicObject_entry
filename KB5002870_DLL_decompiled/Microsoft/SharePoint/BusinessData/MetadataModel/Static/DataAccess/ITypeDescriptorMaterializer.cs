using Microsoft.SharePoint.BusinessData.MetadataModel.Collections;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Static.DataAccess;

internal interface ITypeDescriptorMaterializer : IMetadataObjectMaterializer, ICachedObjectMaterializer, ICachedRelationshipMaterializer, ICachedMaterializer
{
	uint GetRootTypeDescriptorId(uint parameterId);

	uint[] GetChildTypeDescriptorIds(uint typeDescriptorId);

	TypeDescriptorCollection GetTypeDescriptorCollection(uint[] typeDescriptorIds);

	uint[] GetTypeDescriptorIdsForFilterDescriptor(uint filterDescriptorId);
}
