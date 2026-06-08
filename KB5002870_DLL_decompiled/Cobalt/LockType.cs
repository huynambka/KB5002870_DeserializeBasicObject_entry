namespace Cobalt;

[AutoRandomEnum]
public enum LockType : uint
{
	[ExcludeFromRandom]
	None = 0u,
	SchemaLock = 1u,
	ExclusiveLock = 2u,
	[ExcludeFromRandom]
	Unknown = 99u
}
