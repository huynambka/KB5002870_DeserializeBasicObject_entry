using AngleSharp.Attributes;

namespace AngleSharp.Dom;

[DomName("Document")]
public enum NodeType : ushort
{
	[DomName("ELEMENT_NODE")]
	Element = 1,
	[DomHistorical]
	[DomName("ATTRIBUTE_NODE")]
	Attribute,
	[DomName("TEXT_NODE")]
	Text,
	[DomHistorical]
	[DomName("CDATA_SECTION_NODE")]
	CharacterData,
	[DomHistorical]
	[DomName("ENTITY_REFERENCE_NODE")]
	EntityReference,
	[DomHistorical]
	[DomName("ENTITY_NODE")]
	Entity,
	[DomHistorical]
	[DomName("PROCESSING_INSTRUCTION_NODE")]
	ProcessingInstruction,
	[DomName("COMMENT_NODE")]
	Comment,
	[DomName("DOCUMENT_NODE")]
	Document,
	[DomName("DOCUMENT_TYPE_NODE")]
	DocumentType,
	[DomName("DOCUMENT_FRAGMENT_NODE")]
	DocumentFragment,
	[DomHistorical]
	[DomName("NOTATION_NODE")]
	Notation
}
