using System;

namespace Microsoft.Vroom.Helpers;

[Flags]
internal enum PersonRole
{
	None = 0,
	ItemViewer = 1,
	Trending = 2,
	PersonalManager = 4,
	ManagerChain = 8
}
