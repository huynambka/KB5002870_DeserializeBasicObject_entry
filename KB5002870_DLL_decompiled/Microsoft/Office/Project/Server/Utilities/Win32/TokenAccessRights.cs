using System;

namespace Microsoft.Office.Project.Server.Utilities.Win32;

[Flags]
internal enum TokenAccessRights
{
	TOKEN_ASSIGN_PRIMARY = 1,
	TOKEN_DUPLICATE = 2,
	TOKEN_IMPERSONATE = 4,
	TOKEN_QUERY = 8,
	TOKEN_QUERY_SOURCE = 0x10,
	TOKEN_ADJUST_PRIVILEGES = 0x20,
	TOKEN_ADJUST_GROUPS = 0x40,
	TOKEN_ADJUST_DEFAULT = 0x80,
	TOKEN_ADJUST_SESSIONID = 0x100
}
