using Microsoft.BusinessData.Infrastructure;

namespace Microsoft.BusinessData.MetadataModel;

public interface IParameter : IMetadataObject, IMetadataStruct
{
	DirectionType Direction { get; }

	byte OrdinalNumber { get; }

	ITypeReflector TypeReflector { get; }

	IMethod GetMethod();

	ITypeDescriptor GetRootTypeDescriptor();

	object CreateDefaultInstance(IMethodInstance forMethodInstance);
}
