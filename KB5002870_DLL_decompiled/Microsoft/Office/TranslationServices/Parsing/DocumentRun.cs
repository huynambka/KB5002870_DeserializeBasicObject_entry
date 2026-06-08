using System.Globalization;

namespace Microsoft.Office.TranslationServices.Parsing;

internal struct DocumentRun
{
	public string Text;

	public int Style;

	public CultureInfo Language;
}
