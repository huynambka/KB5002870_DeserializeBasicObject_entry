namespace Cobalt;

[AutoRandomEnum]
public enum Verbosity : uint
{
	Always = 0u,
	Critical = 1u,
	Error = 2u,
	Warning = 3u,
	Info = 4u,
	Normal = 4u,
	Verbose = 5u,
	VerboseEx = 6u,
	Max = 7u
}
