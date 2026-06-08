namespace Microsoft.Office.RecordsManagement.RecordsRepository;

internal enum AvailableOperators
{
	EmptyMask = 0,
	IsEqual = 1,
	IsNotEqual = 2,
	GreaterThan = 4,
	LessThan = 8,
	GreaterThanOrEqual = 16,
	LessThanOrEqual = 32,
	BeginsWith = 64,
	NotBeginsWith = 128,
	EndsWith = 256,
	NotEndsWith = 512,
	Contains = 1024,
	NotContains = 2048,
	EqualsOrIsAChildOf = 4096,
	NotEqualsOrIsAChildOf = 8192,
	IsEmpty = 16384,
	IsNotEmpty = 32768,
	ContainsAny = 65536,
	ContainsAnyOrChildOf = 131072,
	ContainsAllOrChildOf = 262144,
	FullMask = int.MaxValue
}
