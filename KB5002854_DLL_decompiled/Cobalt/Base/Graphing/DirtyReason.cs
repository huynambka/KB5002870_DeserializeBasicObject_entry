using System;

namespace Cobalt.Base.Graphing;

[Flags]
public enum DirtyReason
{
	None = 0,
	ChildAdded = 1,
	ChildRemoved = 2,
	RefCountChanged = 4,
	NodeAdded = 8,
	NodeContent = 0x10,
	All = 0x1F
}
