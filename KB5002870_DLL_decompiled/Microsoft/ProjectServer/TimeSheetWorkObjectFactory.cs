using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableObjectFactory(ServerTypeId = "4B5C443B-782E-4385-9001-4A851E39ADC4")]
internal class TimeSheetWorkObjectFactory : ClientCallableObjectFactory
{
	public override object GetObjectById(string objectId)
	{
		TimeSheetWork result = null;
		DateTime start;
		TimeSheetLine timeSheetLineById = TimeSheetLineObjectFactory.GetTimeSheetLineById(objectId, out start);
		if (timeSheetLineById != null && start != default(DateTime))
		{
			result = timeSheetLineById.Work.GetByStartDate(start);
		}
		return result;
	}
}
