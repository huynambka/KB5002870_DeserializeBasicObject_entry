using System;

namespace Microsoft.Office.Server.Metabase;

[Flags]
internal enum AuthenticationMethods
{
	Undefined = 0,
	Anonymous = 1,
	Basic = 2,
	NTLM = 4,
	MD5 = 0x10,
	Passport = 0x40
}
