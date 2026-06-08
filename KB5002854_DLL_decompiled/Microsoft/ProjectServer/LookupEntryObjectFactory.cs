using System;
using Microsoft.Office.Project.Server.Base;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableObjectFactory(ServerTypeId = "17A4F5C5-E35E-4FF8-B05C-D74F2E12ED8B")]
internal class LookupEntryObjectFactory : ClientCallableObjectFactory
{
	public override object GetObjectById(string objectId)
	{
		LookupEntry result = null;
		Guid[] array = PJClientCallable<UpdateTracker>.SplitIds<Guid>(objectId);
		if (array != null && array.Length == 2)
		{
			Guid uid = array[0];
			Guid uid2 = array[1];
			LookupTable byGuid = LookupTableCollection.Instance.GetByGuid(uid);
			result = byGuid.Entries.GetByGuid(uid2);
		}
		return result;
	}
}
