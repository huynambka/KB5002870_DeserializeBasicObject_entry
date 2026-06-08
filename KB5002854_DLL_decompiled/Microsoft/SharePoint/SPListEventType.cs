using System;

namespace Microsoft.SharePoint;

[Obsolete("Use V3 style events")]
public enum SPListEventType
{
	Invalid = -1,
	Insert,
	Update,
	Delete,
	Move,
	Copy,
	CheckIn,
	CheckOut,
	UncheckOut
}
