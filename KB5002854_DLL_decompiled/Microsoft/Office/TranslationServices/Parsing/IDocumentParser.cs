using System.Collections.Generic;
using System.Globalization;

namespace Microsoft.Office.TranslationServices.Parsing;

internal interface IDocumentParser
{
	IEnumerable<string> SupportedFileExtensions { get; }

	string DisplayName { get; }

	ParsedDocument ParseDocument(string inputFile);

	void ConstructDocument(string outputFile, ParsedDocument document, CultureInfo language);
}
