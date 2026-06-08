using System;

namespace Microsoft.Office.Server.Microfeed;

[Flags]
public enum MicroBlogEntityType
{
	Document = 2,
	None = 0,
	Site = 8,
	Tag = 0x10,
	User = 1
}
