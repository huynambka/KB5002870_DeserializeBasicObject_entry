using Microsoft.SharePoint.Client;

namespace Microsoft.Office.Project.Server.Library;

[ClientCallableType(ServerTypeId = "DCC0234F-9384-4CE8-8D6D-B082ACAA99F7")]
public enum TimeSheetLineClass
{
	StandardLine,
	SickTimeLine,
	VacationLine,
	AdministrativeLine
}
