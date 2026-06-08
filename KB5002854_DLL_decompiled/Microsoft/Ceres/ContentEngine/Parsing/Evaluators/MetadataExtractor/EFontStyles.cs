using System;

namespace Microsoft.Ceres.ContentEngine.Parsing.Evaluators.MetadataExtractor;

[Flags]
internal enum EFontStyles
{
	None = 0,
	EStyleRegular = 1,
	EStyleBold = 2,
	EStyleItalic = 4
}
