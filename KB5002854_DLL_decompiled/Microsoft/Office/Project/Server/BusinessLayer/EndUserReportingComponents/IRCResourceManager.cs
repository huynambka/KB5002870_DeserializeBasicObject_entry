using System.Globalization;

namespace Microsoft.Office.Project.Server.BusinessLayer.EndUserReportingComponents;

internal interface IRCResourceManager
{
	string GetColumnName(string colName, CultureInfo ci);

	string GetStringValue(string stringId, CultureInfo ci);

	string GetLocalizedFileName(string stringId, CultureInfo ci);

	string StripInvalidCharacters(string original);
}
