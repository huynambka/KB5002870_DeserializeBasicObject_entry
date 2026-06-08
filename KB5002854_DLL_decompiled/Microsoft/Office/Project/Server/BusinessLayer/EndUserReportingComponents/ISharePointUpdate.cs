using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace Microsoft.Office.Project.Server.BusinessLayer.EndUserReportingComponents;

internal interface ISharePointUpdate
{
	string UploadFile(ProjectServerReportCenter.DocLibrary targetDocLib, string subFolderName, string fileName, Stream fileContents, Dictionary<string, string> sharePointProperties, CultureInfo ci);

	void DeleteFile(ProjectServerReportCenter.DocLibrary targetDocLib, string subFolderName, string fileName, CultureInfo ci);
}
