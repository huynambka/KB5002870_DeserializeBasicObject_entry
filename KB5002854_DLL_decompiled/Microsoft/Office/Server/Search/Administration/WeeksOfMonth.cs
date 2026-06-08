using System;

namespace Microsoft.Office.Server.Search.Administration;

[Flags]
public enum WeeksOfMonth
{
	First = 1,
	Second = 2,
	Third = 4,
	Fourth = 8,
	Last = 0x10,
	AllWeeks = 0x1F
}
