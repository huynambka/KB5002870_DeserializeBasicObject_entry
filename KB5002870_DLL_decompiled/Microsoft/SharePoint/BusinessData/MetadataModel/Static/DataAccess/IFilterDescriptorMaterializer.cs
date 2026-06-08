using Microsoft.SharePoint.BusinessData.MetadataModel.Collections;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Static.DataAccess;

internal interface IFilterDescriptorMaterializer : IMetadataObjectMaterializer, ICachedObjectMaterializer, ICachedRelationshipMaterializer, ICachedMaterializer
{
	uint[] GetFilterDescriptorIdsForMethod(uint methodId);

	FilterDescriptorCollection GetUserInputFilterDescriptorCollection(uint[] filterDescriptorIds);

	FilterDescriptorCollection GetSystemFilterDescriptorCollection(uint[] filterDescriptorIds);

	FilterDescriptorCollection GetAllFilterDescriptorCollection(uint[] filterDescriptorIds);
}
