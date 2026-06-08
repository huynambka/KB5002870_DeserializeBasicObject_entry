using System;

namespace Microsoft.Office.Access.Server.Macro;

[Flags]
internal enum AfterEvents
{
	None = 0,
	AfterInsert = 1,
	AfterUpdate = 2,
	AfterDelete = 4
}
