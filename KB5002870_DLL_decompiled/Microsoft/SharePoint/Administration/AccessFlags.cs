using System;

namespace Microsoft.SharePoint.Administration;

[Flags]
internal enum AccessFlags
{
	MD_ACCESS_READ = 1,
	MD_ACCESS_EXECUTE = 4,
	MD_ACCESS_SCRIPT = 0x200
}
