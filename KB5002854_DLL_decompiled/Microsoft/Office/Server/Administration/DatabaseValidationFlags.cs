using System;

namespace Microsoft.Office.Server.Administration;

[Flags]
internal enum DatabaseValidationFlags
{
	None = 0,
	AllowUpgrade = 1
}
