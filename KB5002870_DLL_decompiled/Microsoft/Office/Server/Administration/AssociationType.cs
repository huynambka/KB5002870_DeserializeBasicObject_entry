using System;

namespace Microsoft.Office.Server.Administration;

[Flags]
internal enum AssociationType
{
	Explicit = 1,
	ImplicitDefault = 2,
	ImplicitChild = 4,
	Any = 0x7F
}
