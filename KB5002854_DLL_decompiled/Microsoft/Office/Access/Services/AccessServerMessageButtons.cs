using System;

namespace Microsoft.Office.Access.Services;

[Flags]
public enum AccessServerMessageButtons
{
	None = 0,
	OK = 1,
	Cancel = 2,
	Yes = 4,
	No = 8
}
