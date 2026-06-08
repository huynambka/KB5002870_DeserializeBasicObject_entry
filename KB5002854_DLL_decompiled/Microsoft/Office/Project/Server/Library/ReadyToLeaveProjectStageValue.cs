using Microsoft.SharePoint.Client;

namespace Microsoft.Office.Project.Server.Library;

[ClientCallableType(ServerTypeId = "F2F8118B-8998-422F-831F-03381C6E5887")]
public enum ReadyToLeaveProjectStageValue
{
	Ready,
	RequiresFieldsAndDrivers,
	RequiresDrivers,
	RequiresFields
}
