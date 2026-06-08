using System;

namespace Microsoft.Office.Server.UserProfiles;

[Flags]
public enum PersonalSiteCapabilities
{
	Education = 0x10,
	Guest = 0x20,
	MyTasksDashboard = 8,
	None = 0,
	Profile = 1,
	Social = 2,
	Storage = 4
}
