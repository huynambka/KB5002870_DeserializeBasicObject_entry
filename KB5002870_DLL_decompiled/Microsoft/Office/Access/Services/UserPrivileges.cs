using System;

namespace Microsoft.Office.Access.Services;

[Flags]
internal enum UserPrivileges
{
	None = 0,
	ReadMetadata = 1,
	ReadUserData = 2,
	Read = 3,
	Insert = 4,
	Update = 8,
	Delete = 0x10,
	Write = 0x1C,
	Author = 0x20
}
