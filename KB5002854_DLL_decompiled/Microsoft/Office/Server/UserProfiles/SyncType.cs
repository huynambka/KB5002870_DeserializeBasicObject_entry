using System;

namespace Microsoft.Office.Server.UserProfiles;

[Flags]
internal enum SyncType
{
	LanguageAndRegion = 2,
	WssGroupSync = 4,
	WssSync = 1
}
