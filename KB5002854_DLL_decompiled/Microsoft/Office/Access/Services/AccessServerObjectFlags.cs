using System;

namespace Microsoft.Office.Access.Services;

[Flags]
[NumericValues]
public enum AccessServerObjectFlags
{
	None = 0,
	SystemObject = 1
}
