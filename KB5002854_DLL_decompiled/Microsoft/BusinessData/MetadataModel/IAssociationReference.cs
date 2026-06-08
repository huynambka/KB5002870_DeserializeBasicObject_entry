namespace Microsoft.BusinessData.MetadataModel;

public interface IAssociationReference
{
	IEntityReference Entity { get; }

	string Name { get; }
}
