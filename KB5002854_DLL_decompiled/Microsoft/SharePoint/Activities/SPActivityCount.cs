using System;

namespace Microsoft.SharePoint.Activities;

internal class SPActivityCount
{
	private long m_id = SPActivityAccessor.InvalidActivityId;

	private long m_rowNumber;

	private DateTime m_date = SPActivityAccessor.InvalidActivityTime;

	private long m_activityType;

	private int m_count;

	internal DateTime Date
	{
		get
		{
			return m_date;
		}
		set
		{
			m_date = value;
		}
	}

	internal int Count
	{
		get
		{
			return m_count;
		}
		set
		{
			m_count = value;
		}
	}

	internal long Id => m_id;

	internal long RowNumber => m_rowNumber;

	internal long ActivityType => m_activityType;

	internal SPActivityToken Token => new SPActivityToken(m_date, m_id);

	internal SPActivityCount(long rowNumber, long id, DateTime date, int count)
	{
		m_rowNumber = rowNumber;
		m_id = id;
		m_date = date;
		m_count = count;
	}

	internal SPActivityCount(long rowNumber, long id, DateTime date, long activityType, int count)
	{
		m_rowNumber = rowNumber;
		m_id = id;
		m_date = date;
		m_activityType = activityType;
		m_count = count;
	}

	internal SPActivityCount(DateTime date, int count)
	{
		m_date = date;
		m_count = count;
	}
}
