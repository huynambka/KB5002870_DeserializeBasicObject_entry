namespace Microsoft.BusinessData.SystemSpecific;

public enum ThrottleType
{
	None,
	Items,
	Size,
	Connections,
	Timeout,
	MetadataSize,
	ModelSize,
	MaxNumberOfModels
}
