using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices;

[Guid("ACBA09AE-E666-49d1-879E-1C522E6735D3")]
public enum MeasureDataType
{
	BigInt = 20,
	Boolean = 11,
	Currency = 6,
	Date = 7,
	Double = 5,
	Integer = 3,
	Single = 4,
	SmallInt = 2,
	TinyInt = 16,
	UnsignedBigInt = 21,
	UnsignedInt = 19,
	UnsignedSmallInt = 18,
	UnsignedTinyInt = 17,
	WChar = 130,
	Inherited = 131
}
