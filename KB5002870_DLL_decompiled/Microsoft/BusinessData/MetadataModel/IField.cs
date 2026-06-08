namespace Microsoft.BusinessData.MetadataModel;

public interface IField
{
	string Name { get; }

	bool ContainsLocalizedDisplayName { get; }

	string LocalizedDisplayName { get; }

	ITypeDescriptor TypeDescriptor { get; }

	string DefaultDisplayName { get; }
}
