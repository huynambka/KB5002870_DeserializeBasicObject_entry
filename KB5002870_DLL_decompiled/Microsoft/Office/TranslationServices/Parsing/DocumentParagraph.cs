using System.Collections.Generic;

namespace Microsoft.Office.TranslationServices.Parsing;

internal struct DocumentParagraph
{
	public IList<DocumentRun> Runs;

	public IList<int> Annotations;
}
