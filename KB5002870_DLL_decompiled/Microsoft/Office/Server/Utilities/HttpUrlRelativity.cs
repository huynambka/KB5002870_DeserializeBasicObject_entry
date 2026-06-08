using System;

namespace Microsoft.Office.Server.Utilities;

[Flags]
internal enum HttpUrlRelativity
{
	Absolute = 1,
	ServerRelative = 2,
	PageRelative = 4,
	AppRelative = 8,
	SiteRelative = 0x10,
	WebRelative = 0x20,
	UnknownTildeRelative = 0x40
}
