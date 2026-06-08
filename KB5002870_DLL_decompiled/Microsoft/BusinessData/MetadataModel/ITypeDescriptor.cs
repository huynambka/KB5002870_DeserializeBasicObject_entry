using Microsoft.BusinessData.MetadataModel.Collections;

namespace Microsoft.BusinessData.MetadataModel;

public interface ITypeDescriptor : IMetadataObject, IMetadataStruct
{
	string TypeName { get; }

	string InterpretedTypeName { get; }

	bool IsCollection { get; }

	bool ContainsIdentifier { get; }

	bool ContainsFilterDescriptor { get; }

	bool IsIdentifierSet { get; }

	bool IsAssociationSet { get; }

	bool IsFilterDescriptorSet { get; }

	string LobName { get; }

	bool IsReadOnly { get; }

	bool IsSortInput { get; }

	bool ContainsReadOnly { get; }

	TypeDescriptorFlags Flags { get; }

	IParameter GetParameter();

	IIdentifier GetIdentifier();

	IAssociation GetAssociation();

	IFilterDescriptor GetFilterDescriptor();

	ITypeDescriptor GetParentTypeDescriptor();

	bool IsRoot();

	bool IsLeaf();

	ITypeDescriptorCollection GetChildTypeDescriptors();

	bool TryGetDefaultValue(IMethodInstance forMethodInstance, out object value);
}
