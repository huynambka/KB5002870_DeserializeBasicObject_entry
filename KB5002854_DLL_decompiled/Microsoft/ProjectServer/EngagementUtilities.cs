using System;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.ProjectServer;

internal static class EngagementUtilities
{
	public static int GetRevCounterForContourType(this EngagementDataSet.EngagementsRow row, ResourceEngagements.Status contourType)
	{
		if (row == null)
		{
			throw new ArgumentNullException("row");
		}
		switch (contourType)
		{
		case ResourceEngagements.Status.Draft:
			return row.DRAFT_REV_COUNTER;
		case ResourceEngagements.Status.Proposed:
			return row.PROPOSED_REV_COUNTER;
		case ResourceEngagements.Status.Committed:
		case ResourceEngagements.Status.Rejected:
			return row.COMMITTED_REV_COUNTER;
		default:
			throw new ArgumentException("Unsupported Engagement contour type");
		}
	}

	internal static DateTime GetAdjustedFinishDate(DateTime start, DateTime finish)
	{
		if (finish.TimeOfDay.Ticks > 0)
		{
			return finish.Date.AddDays(1.0);
		}
		if (start == finish)
		{
			return finish.AddDays(1.0);
		}
		return finish;
	}
}
