using System;

namespace Microsoft.Office.Access.Services.Database;

[Flags]
public enum ComparisonStyles
{
	CaseInsensitive = 1,
	AccentInsensitive = 2,
	KanaInsensitive = 0x10000,
	WidthInsensitive = 0x20000,
	Supplementary = 0,
	None = 0
}
