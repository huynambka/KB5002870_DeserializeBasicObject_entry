using System.Globalization;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.PWA.CommonControls;

internal class StandaloneTextConvCultureProvider : ITextConvCultureProvider
{
	public CultureInfo LanguageCulture { get; private set; }

	public CultureInfo LocaleCulture { get; private set; }

	internal StandaloneTextConvCultureProvider(int languageLCID, int localeLCID)
	{
		LanguageCulture = CultureInfo.GetCultureInfo(languageLCID);
		LocaleCulture = CultureInfo.GetCultureInfo(localeLCID);
	}
}
