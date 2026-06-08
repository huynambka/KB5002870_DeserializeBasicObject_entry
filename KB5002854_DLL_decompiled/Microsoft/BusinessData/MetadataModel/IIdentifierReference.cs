namespace Microsoft.BusinessData.MetadataModel;

public interface IIdentifierReference
{
	IEntityReference Entity { get; }

	string Name { get; }
}
