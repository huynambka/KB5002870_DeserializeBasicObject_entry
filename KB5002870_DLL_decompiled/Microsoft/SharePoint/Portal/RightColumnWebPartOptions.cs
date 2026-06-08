using System;

namespace Microsoft.SharePoint.Portal;

[Flags]
internal enum RightColumnWebPartOptions
{
	None = 0,
	Dashboard = 1,
	MyMembership = 2,
	AdminTools = 4,
	Members = 8,
	Join = 0x10,
	Links = 0x20
}
