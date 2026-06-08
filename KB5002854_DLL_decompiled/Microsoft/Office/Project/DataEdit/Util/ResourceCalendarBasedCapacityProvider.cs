using System;
using Microsoft.Office.Project.DataEdit.Calendars;
using Microsoft.Office.Project.DataEdit.Document;
using Microsoft.Office.Project.DataEdit.Resources;
using Microsoft.Office.Project.Scheduling;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.DataEdit.Util;

internal class ResourceCalendarBasedCapacityProvider : IResourceCapacityProvider
{
	private CalNode _calendar;

	private UnitMultiplier _unitMultiplier;

	internal ResourceCalendarBasedCapacityProvider(SvrDoc doc, Guid resUid)
	{
		RscNode rscNode = doc.GetRscCntr().FindRscNode(resUid);
		_calendar = doc.GetCalCntr().FindCalNode(rscNode.calGuid);
		_unitMultiplier = ReportingResourceSerializer.GetUnitMultiplier(rscNode.GetRscData());
	}

	public double GetCapacity(DateTime start, DateTime end)
	{
		long capacity = CalCntr.GetCapacity(_unitMultiplier, _calendar, start, end);
		return Convert.ToDouble(capacity);
	}
}
