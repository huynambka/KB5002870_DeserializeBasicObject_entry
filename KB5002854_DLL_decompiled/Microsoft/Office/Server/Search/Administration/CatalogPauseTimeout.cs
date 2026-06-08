using System;
using System.Globalization;
using System.Net;
using System.Threading;

namespace Microsoft.Office.Server.Search.Administration;

internal sealed class CatalogPauseTimeout
{
	private DateTime m_start;

	private TimeSpan m_allowedTimeSpan;

	private int m_sleepCount;

	internal CatalogPauseTimeout(TimeSpan allowedTimeSpan)
	{
		m_allowedTimeSpan = allowedTimeSpan;
	}

	internal void Start()
	{
		m_start = DateTime.Now;
		m_sleepCount = 0;
	}

	internal void WaitAndThrowIfTimeout()
	{
		if (m_sleepCount < 6)
		{
			Thread.Sleep(5000);
			m_sleepCount++;
		}
		else if (m_sleepCount < 26)
		{
			Thread.Sleep(30000);
			m_sleepCount++;
		}
		else
		{
			Thread.Sleep(300000);
		}
		if (m_start < DateTime.Now && DateTime.Now.Subtract(m_start).CompareTo(m_allowedTimeSpan) > 0)
		{
			throw new WebException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.OperationTimeout), new object[1] { m_allowedTimeSpan.TotalSeconds }), WebExceptionStatus.Timeout);
		}
	}
}
