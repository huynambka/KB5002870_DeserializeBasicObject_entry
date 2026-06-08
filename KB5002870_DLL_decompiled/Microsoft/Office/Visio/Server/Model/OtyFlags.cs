using System;

namespace Microsoft.Office.Visio.Server.Model;

[Flags]
internal enum OtyFlags
{
	VisDecide = 0,
	Placeable = 1,
	Routable = 2,
	None = 4,
	GroupPnr = 8
}
