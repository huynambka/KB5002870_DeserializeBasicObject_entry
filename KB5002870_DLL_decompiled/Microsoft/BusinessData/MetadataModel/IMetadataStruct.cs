namespace Microsoft.BusinessData.MetadataModel;

public interface IMetadataStruct
{
	long Id { get; }

	string Name { get; }

	bool IsCached { get; }
}
