using System;

namespace Microsoft.Office.Server.Search;

[Flags]
internal enum StringRestrictions
{
	NoRestrictions = 0,
	MustNotBeNull = 1,
	MustNotBeEmpty = 2,
	MustNotBeTooLong = 4,
	MustAvoidRestrictedCharacters = 8,
	MustNotContainIllegalKeywordQueryCharacters = 0x10,
	MustNotBeWhitespace = 0x20,
	MustNotContainSpaces = 0x40,
	MustNotContainIllegalGuidCharacters = 0x80,
	MustNotContainControlCharacters = 0x100
}
