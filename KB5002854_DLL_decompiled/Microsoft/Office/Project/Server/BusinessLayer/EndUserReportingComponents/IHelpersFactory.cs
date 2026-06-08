using System.IO;

namespace Microsoft.Office.Project.Server.BusinessLayer.EndUserReportingComponents;

internal interface IHelpersFactory
{
	IRCResourceManager GetUniqueLocalizationProvider();

	IXLPackage GetXLPackageManager(string prototypeFileFullName, out Stream fileBytes);
}
