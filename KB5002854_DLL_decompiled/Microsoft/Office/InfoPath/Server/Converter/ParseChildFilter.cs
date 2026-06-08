using System;

namespace Microsoft.Office.InfoPath.Server.Converter;

[Flags]
internal enum ParseChildFilter
{
	NoChildNodes = 1,
	HandleElements = 2,
	HandleAllText = 4,
	HandleAllWhitespace = 8,
	HandleComments = 0x10,
	HandleProcessingInstructions = 0x20,
	HandleElementsAndText = 6,
	HandleAll = 0x3E
}
