namespace Microsoft.Office.RecordsManagement.RecordsRepository;

internal enum SupportedOperators
{
	IsEqual = 1,
	GreaterThan = 2,
	BeginsWith = 4,
	EndsWith = 8,
	Contains = 0x10,
	EqualsOrIsAChildOf = 0x20,
	IsEmpty = 0x40,
	ContainsAny = 0x80,
	ContainsAnyOrChildOf = 0x100
}
