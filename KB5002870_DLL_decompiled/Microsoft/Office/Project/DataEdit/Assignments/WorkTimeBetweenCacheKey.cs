using System;

namespace Microsoft.Office.Project.DataEdit.Assignments;

internal class WorkTimeBetweenCacheKey
{
	public DateTime startTime { get; private set; }

	public DateTime endTime { get; private set; }

	public WorkTimeBetweenCacheKey(DateTime startTime, DateTime endTime)
	{
		this.startTime = startTime;
		this.endTime = endTime;
	}

	public override int GetHashCode()
	{
		int num = 17;
		num = num * 31 + startTime.GetHashCode();
		return num * 31 + endTime.GetHashCode();
	}

	public override bool Equals(object obj)
	{
		if (obj == null || GetType() != obj.GetType())
		{
			return false;
		}
		WorkTimeBetweenCacheKey workTimeBetweenCacheKey = (WorkTimeBetweenCacheKey)obj;
		if (workTimeBetweenCacheKey.startTime.Equals(startTime))
		{
			return workTimeBetweenCacheKey.endTime.Equals(endTime);
		}
		return false;
	}
}
