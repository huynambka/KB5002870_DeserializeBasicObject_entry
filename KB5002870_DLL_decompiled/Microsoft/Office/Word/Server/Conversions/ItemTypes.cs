using System;

namespace Microsoft.Office.Word.Server.Conversions;

[Flags]
public enum ItemTypes
{
	Succeeded = 1,
	InProgress = 2,
	NotStarted = 4,
	Failed = 8,
	Canceled = 0x10
}
