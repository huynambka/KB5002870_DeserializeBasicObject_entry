using System;
using AngleSharp.Attributes;

namespace AngleSharp.Dom;

[DomName("NodeFilter")]
[Flags]
public enum FilterSettings : ulong
{
	[DomName("SHOW_ALL")]
	All = 0xFFFFFFFFuL,
	[DomName("SHOW_ELEMENT")]
	Element = 1uL,
	[DomHistorical]
	[DomName("SHOW_ATTRIBUTE")]
	Attribute = 2uL,
	[DomName("SHOW_TEXT")]
	Text = 4uL,
	[DomHistorical]
	[DomName("SHOW_CDATA_SECTION")]
	CharacterData = 8uL,
	[DomHistorical]
	[DomName("SHOW_ENTITY_REFERENCE")]
	EntityReference = 0x10uL,
	[DomHistorical]
	[DomName("SHOW_ENTITY")]
	Entity = 0x20uL,
	[DomName("SHOW_PROCESSING_INSTRUCTION")]
	ProcessingInstruction = 0x40uL,
	[DomName("SHOW_COMMENT")]
	Comment = 0x80uL,
	[DomName("SHOW_DOCUMENT")]
	Document = 0x100uL,
	[DomName("SHOW_DOCUMENT_TYPE")]
	DocumentType = 0x200uL,
	[DomName("SHOW_DOCUMENT_FRAGMENT")]
	DocumentFragment = 0x400uL,
	[DomHistorical]
	[DomName("SHOW_NOTATION")]
	Notation = 0x800uL
}
