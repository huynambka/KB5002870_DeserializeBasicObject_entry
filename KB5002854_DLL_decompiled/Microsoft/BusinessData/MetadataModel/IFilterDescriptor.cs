using System;
using Microsoft.BusinessData.MetadataModel.Collections;

namespace Microsoft.BusinessData.MetadataModel;

public interface IFilterDescriptor : IMetadataObject, IMetadataStruct
{
	Type FilterType { get; }

	FilterType Type { get; }

	string FilterField { get; }

	IMethod GetMethod();

	ITypeDescriptorCollection GetTypeDescriptors();
}
