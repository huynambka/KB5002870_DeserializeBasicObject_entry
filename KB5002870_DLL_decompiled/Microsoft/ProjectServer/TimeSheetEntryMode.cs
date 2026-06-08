using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "79EE3F6D-50EB-4752-9166-89AEE30DAFC5")]
public enum TimeSheetEntryMode
{
	NotSpecified,
	Daily,
	Weekly
}
