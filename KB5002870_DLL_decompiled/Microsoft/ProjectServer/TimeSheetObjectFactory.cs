using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableObjectFactory(ServerTypeId = "CA651B43-F90B-41FC-B8B9-E8E7A5B78902")]
internal class TimeSheetObjectFactory : ClientCallableObjectFactory
{
	public override object GetObjectById(string objectId)
	{
		return TimeSheetPeriodCollection.Instance.GetById(objectId)?.TimeSheet;
	}
}
