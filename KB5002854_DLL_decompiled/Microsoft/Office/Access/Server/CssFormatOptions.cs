using System;

namespace Microsoft.Office.Access.Server;

[Flags]
public enum CssFormatOptions
{
	None = 0,
	OpeningBraceOnNewLine = 1,
	ClosingBraceOnNewLine = 2,
	SpaceAfterColon = 4,
	SpaceAfterComma = 8,
	Indentation = 0x10,
	OneDeclarationPerLine = 0x20,
	BlankLineBetweenRulesets = 0x40,
	NewLineAfterClosingBrace = 0x80,
	Verbose = 0xFF
}
