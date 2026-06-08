using System;
using System.Collections.Generic;
using System.Globalization;

namespace Microsoft.Office.TranslationServices.Parsing;

internal class WordParser : IDocumentParser
{
	public string DisplayName => ResourceHelper.GetString(LocStringId.WordParserName);

	public IEnumerable<string> SupportedFileExtensions
	{
		get
		{
			yield return "docx";
			yield return "doc";
			yield return "docm";
			yield return "dotx";
			yield return "dotm";
			yield return "dot";
			yield return "rtf";
		}
	}

	public ParsedDocument ParseDocument(string inputFile)
	{
		throw new NotImplementedException();
	}

	public void ConstructDocument(string outputFile, ParsedDocument document, CultureInfo language)
	{
		throw new NotImplementedException();
	}
}
