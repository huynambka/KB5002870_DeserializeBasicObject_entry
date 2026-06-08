using System;

namespace Microsoft.Office.Access.Server;

[Flags]
public enum AccessServerMessageButtons
{
	None = 0,
	OK = 1,
	Cancel = 2,
	Yes = 4,
	No = 8
}
