using System;
using Microsoft.Office.Project.Server.Base;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableObjectFactory(ServerTypeId = "2FD7A3F8-4CE2-415B-9BE2-84171ABB47C1")]
internal class TimeSheetLineObjectFactory : ClientCallableObjectFactory
{
	public override object GetObjectById(string objectId)
	{
		DateTime start;
		TimeSheetLine timeSheetLineById = GetTimeSheetLineById(objectId, out start);
		if (!(start == default(DateTime)))
		{
			return null;
		}
		return timeSheetLineById;
	}

	internal static TimeSheetLine GetTimeSheetLineById(string objectId, out DateTime start)
	{
		TimeSheetLine result = null;
		start = default(DateTime);
		object[] array = PJClientCallable<UpdateTracker>.SplitIds(objectId);
		if (array != null && array.Length >= 2 && array[0] is Guid && array[1] is Guid)
		{
			Guid uid = (Guid)array[0];
			Guid uid2 = (Guid)array[1];
			TimeSheetPeriod byGuid = TimeSheetPeriodCollection.Instance.GetByGuid(uid);
			if (byGuid != null)
			{
				TimeSheet timeSheet = byGuid.TimeSheet;
				if (timeSheet != null)
				{
					result = timeSheet.Lines.GetByGuid(uid2);
				}
			}
			if (array.Length == 3 && array[2] is DateTime)
			{
				start = (DateTime)array[2];
			}
		}
		return result;
	}
}
