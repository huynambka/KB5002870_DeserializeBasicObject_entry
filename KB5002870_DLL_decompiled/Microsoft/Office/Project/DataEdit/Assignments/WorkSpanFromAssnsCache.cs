using System;
using Microsoft.Office.Project.DataEdit.Util;

namespace Microsoft.Office.Project.DataEdit.Assignments;

internal class WorkSpanFromAssnsCache
{
	public DateTime dtStart;

	public DateTime dtStartCache;

	public DateTime dtFinish;

	public DateTime dtStop;

	public DateTime dtResume;

	public int nIntervalLengthMinutes;

	public int workStop;

	public int workResume;

	public int[] workTime;

	public WorkSpanFromAssnsCache(DateTime dtStart, DateTime dtFinish, DateTime dtStop, DateTime dtResume, TimeSpan interval, int workStop, int workResume, int[] workTime)
	{
		this.dtStart = dtStart;
		dtStartCache = CommonFunc.GetIntervalStart(dtStart, (int)interval.TotalMinutes);
		this.dtFinish = dtFinish;
		this.dtStop = dtStop;
		this.dtResume = dtResume;
		nIntervalLengthMinutes = (int)interval.TotalMinutes;
		this.workStop = workStop;
		this.workResume = workResume;
		this.workTime = workTime;
	}
}
