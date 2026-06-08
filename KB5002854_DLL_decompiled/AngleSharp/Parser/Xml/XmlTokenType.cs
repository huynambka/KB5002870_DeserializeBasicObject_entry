namespace AngleSharp.Parser.Xml;

internal enum XmlTokenType
{
	Doctype,
	Declaration,
	StartTag,
	EndTag,
	Comment,
	CData,
	Character,
	CharacterReference,
	ProcessingInstruction,
	EndOfFile
}
