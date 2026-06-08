using System.Globalization;

namespace Microsoft.Office.Project.Server.Library;

public interface ITextConvCultureProvider
{
	CultureInfo LanguageCulture { get; }

	CultureInfo LocaleCulture { get; }
}
