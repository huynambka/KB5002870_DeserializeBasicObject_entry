using System;
using Microsoft.Office.Project.Scheduling;

namespace Microsoft.Office.Project.Server.BusinessLayer;

[Serializable]
internal class NonWorkingTime
{
	private string name;

	private DayType start;

	private DayType finish;

	private RelTime timeOffPerDay;

	public string Name => name;

	public DayType Start => start;

	public DayType Finish => finish;

	public RelTime TimeOffPerDay => timeOffPerDay;

	public NonWorkingTime(string name, DateTime startDate, DateTime endDate, RelTime timeOffPerDay)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		this.name = name;
		ProjectErrorInformation val = null;
		start = DayType.FromDateTime(startDate, ref val);
		finish = DayType.FromDateTime(endDate, ref val);
		this.timeOffPerDay = timeOffPerDay;
	}
}
