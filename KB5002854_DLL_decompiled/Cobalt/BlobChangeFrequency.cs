namespace Cobalt;

[AutoRandomEnum]
public enum BlobChangeFrequency : uint
{
	Frequent,
	Infrequent,
	[ExcludeFromRandom]
	Unknown
}
