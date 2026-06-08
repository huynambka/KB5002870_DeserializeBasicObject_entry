using System;

namespace Microsoft.Office.Server.ActivityFeed;

[Flags]
internal enum WriteParameterType
{
	Always = 7,
	DeleteOnly = 4,
	InsertAndDelete = 5,
	InsertAndUpdate = 3,
	InsertOnly = 1,
	Never = 0,
	UpdateAndDelete = 6,
	UpdateOnly = 2
}
