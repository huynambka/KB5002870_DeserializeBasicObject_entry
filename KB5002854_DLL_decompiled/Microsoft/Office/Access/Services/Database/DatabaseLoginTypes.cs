using System;

namespace Microsoft.Office.Access.Services.Database;

[Flags]
internal enum DatabaseLoginTypes
{
	None = 0,
	DboLogin = 1,
	CustomLogin = 2,
	ExternalReaderLogin = 4,
	ExternalWriterLogin = 8,
	DefaultLogins = 3,
	ExternalLogins = 0xC,
	AllLogins = 0xF
}
