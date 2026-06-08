namespace Microsoft.Office.InfoPath.Server.Serialization;

internal enum BinaryXmlTokens
{
	StartTokenizedElementWithPrefix = 1,
	StartTokenizedElementWithoutPrefix = 2,
	StartTokenizedElementWithLastPrefix = 3,
	EndTokenizedElementWithPrefix = 4,
	EndTokenizedElementWithoutPrefix = 5,
	EndTokenizedElementWithLastPrefix = 6,
	EndTokenizedElementWithLastPrefixAndLocalName = 7,
	EndTokenizedElementWithoutPrefixWithLastLocalName = 8,
	XmlReserved1 = 9,
	XmlReserved2 = 10,
	DefaultNamespaceDeclarationSingleQoute = 11,
	DefaultNamespaceDeclarationDoubleQoute = 12,
	XmlReserved3 = 13,
	TokenizedAttributeNoPrefix = 14,
	TokenizedAttributeWithPrefix = 15,
	TokenizedAttributeWithLastPrefix = 16,
	StartPi = 17,
	NamespaceDeclarationSingleQoute = 18,
	NamespaceDeclarationDoubleQoute = 19,
	LastToken = 31
}
