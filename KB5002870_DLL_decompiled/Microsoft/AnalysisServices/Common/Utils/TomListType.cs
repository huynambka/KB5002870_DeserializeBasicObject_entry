using System;

namespace Microsoft.AnalysisServices.Common.Utils;

[Flags]
public enum TomListType
{
	tomUndefined = -9999999,
	tomListNone = 0,
	tomListBullet = 1,
	tomListNumberAsArabic = 2,
	tomListNumberAsLCLetter = 3,
	tomListNumberAsUCLetter = 4,
	tomListNumberAsLCRoman = 5,
	tomListNumberAsUCRoman = 6,
	tomListNumberAsSequence = 7,
	tomListTypeMask = 0xF,
	tomListParentheses = 0x10000,
	tomListPeriod = 0x20000,
	tomListPlain = 0x30000,
	tomListFormatMask = 0xF0000
}
