using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;

namespace Microsoft.SharePoint.BusinessData.MetadataModel;

internal interface IMethodInternal : IMethod, IMetadataObject, IMetadataStruct
{
	object[] CreateDefaultParameterInstancesInternal(IMethodInstance forMethodInstance, IParameterCollection nonReturnParameters);

	IParameterCollection GetNonReturnParameters();

	IFilterDescriptorCollection GetAllFilterDescriptors();
}
