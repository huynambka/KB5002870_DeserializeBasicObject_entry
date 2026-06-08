using System;

namespace Microsoft.Office.Server.UserProfiles;

[Flags]
internal enum GetPersonalSiteOptions
{
	NoRootWebLoad = 1,
	None = 0
}
