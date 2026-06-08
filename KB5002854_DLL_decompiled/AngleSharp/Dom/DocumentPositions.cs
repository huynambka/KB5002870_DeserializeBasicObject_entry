using System;
using AngleSharp.Attributes;

namespace AngleSharp.Dom;

[DomName("Document")]
[Flags]
public enum DocumentPositions : ushort
{
	Same = 0,
	[DomName("DOCUMENT_POSITION_DISCONNECTED")]
	Disconnected = 1,
	[DomName("DOCUMENT_POSITION_PRECEDING")]
	Preceding = 2,
	[DomName("DOCUMENT_POSITION_FOLLOWING")]
	Following = 4,
	[DomName("DOCUMENT_POSITION_CONTAINS")]
	Contains = 8,
	[DomName("DOCUMENT_POSITION_CONTAINED_BY")]
	ContainedBy = 0x10,
	[DomName("DOCUMENT_POSITION_IMPLEMENTATION_SPECIFIC")]
	ImplementationSpecific = 0x20
}
