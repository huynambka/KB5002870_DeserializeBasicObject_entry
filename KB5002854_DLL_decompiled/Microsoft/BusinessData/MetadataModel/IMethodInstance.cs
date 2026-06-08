using Microsoft.BusinessData.Runtime;

namespace Microsoft.BusinessData.MetadataModel;

public interface IMethodInstance : IAccessControlledMetadataObject, IMetadataObject, IMetadataStruct
{
	MethodInstanceType MethodInstanceType { get; }

	bool HasReturnTypeDescriptor { get; }

	bool IsDefault { get; }

	IMethod GetMethod();

	ITypeDescriptor GetReturnTypeDescriptor();

	IFilterCollection GetFilters();
}
