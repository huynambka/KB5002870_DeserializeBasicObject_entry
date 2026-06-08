using System;

namespace Microsoft.Office.Server.ApplicationRegistry.MetadataModel.DataAccess;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
internal interface IFilterDescriptorMaterializer : IMetadataObjectMaterializer
{
	uint[] GetFilterDescriptorIdsForMethod(uint methodId);

	FilterDescriptorCollection GetUserInputFilterDescriptorCollection(uint[] filterDescriptorIds);

	FilterDescriptorCollection GetSystemFilterDescriptorCollection(uint[] filterDescriptorIds);
}
