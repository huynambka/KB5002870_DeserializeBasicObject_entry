using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;

namespace Microsoft.BusinessData.MetadataModel;

public interface IMethod : IMetadataObject, IMetadataStruct
{
	bool IsStatic { get; }

	string LobName { get; }

	IDataClass GetDataClass();

	INamedMethodInstanceDictionary GetMethodInstances();

	IParameterCollection GetParameters();

	IFilterDescriptorCollection GetFilterDescriptors();

	IFilterDescriptorCollection GetSystemFilterDescriptors();

	IFilterCollection GetFilters(IMethodInstance methodInstance);

	object[] CreateDefaultParameterInstances(IMethodInstance methodInstance);
}
