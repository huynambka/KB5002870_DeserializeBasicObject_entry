using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableObjectFactory(ServerTypeId = "BF804757-2FC4-4958-BD61-14A772C5385F")]
internal class TimeSheetPeriodObjectFactory : ClientCallableObjectFactory
{
	public override object GetObjectById(string objectId)
	{
		return TimeSheetPeriodCollection.Instance.GetById(objectId);
	}
}
