using System.Collections.Generic;

namespace Microsoft.Office.TranslationServices.Parsing;

internal class ParsedDocument
{
	private IList<DocumentParagraph> _003Cbacking_store_003EParagraphs;

	public IList<DocumentParagraph> Paragraphs
	{
		get
		{
			return _003Cbacking_store_003EParagraphs;
		}
		set
		{
			_003Cbacking_store_003EParagraphs = value;
		}
	}
}
