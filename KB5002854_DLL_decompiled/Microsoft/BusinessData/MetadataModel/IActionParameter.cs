namespace Microsoft.BusinessData.MetadataModel;

public interface IActionParameter : IMetadataObject, IMetadataStruct
{
	byte Index { get; }

	IAction GetAction();
}
