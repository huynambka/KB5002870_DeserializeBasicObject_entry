using System;

namespace Microsoft.Office.Word.Server.Conversions;

[Flags]
public enum MarkupTypes
{
	Comments = 1,
	Ink = 2,
	Text = 4,
	Formatting = 8
}
