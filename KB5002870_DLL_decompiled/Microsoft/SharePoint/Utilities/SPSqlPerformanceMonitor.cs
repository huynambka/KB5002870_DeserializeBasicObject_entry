using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Utilities;

internal abstract class SPSqlPerformanceMonitor : SPSystemPerformanceMonitor
{
	protected SPDatabase m_Database;

	protected float m_MinValue;

	protected float m_MaxValue = float.MaxValue;

	public float MinValue
	{
		get
		{
			return m_MinValue;
		}
		set
		{
			if (value > m_MaxValue)
			{
				throw new ArgumentException(SPResource.GetString("PerformonaceCounterMaxMinValueNotMatch"));
			}
			m_MinValue = value;
		}
	}

	public float MaxValue
	{
		get
		{
			return m_MaxValue;
		}
		set
		{
			if (value <= m_MinValue)
			{
				throw new ArgumentException(SPResource.GetString("PerformonaceCounterMaxMinValueNotMatch"));
			}
			m_MaxValue = value;
		}
	}

	public override string Computer => m_Database.Server.Address;

	public SPSqlPerformanceMonitor(SPDatabase database)
	{
		m_Database = database;
	}

	public SPSqlPerformanceMonitor(SPDatabase database, uint min, uint max)
	{
		m_Database = database;
		m_MinValue = min;
		m_MaxValue = max;
	}
}
